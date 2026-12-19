<#
Build the solution in Release with embedded PDB symbols, then package ZIP files.
The CustomPlantClass developer pack contains only its build files at the root.
The template developer pack contains aaa-Template and the root .props files.
Run with: .\release.ps1
#>
param(
    [string]$Configuration = "Release",
    [string]$OutputDirectory = (Join-Path $PSScriptRoot "Build\Release")
)

$ErrorActionPreference = "Stop"

$solutionPath = Join-Path $PSScriptRoot "mods.slnx"
$buildDirectory = Join-Path $PSScriptRoot "Build"
$script:ReleaseDiagnostics = New-Object "System.Collections.Generic.List[string]"
$archiveResults = New-Object "System.Collections.Generic.List[object]"
$releaseStopwatch = [Diagnostics.Stopwatch]::StartNew()
$stagingRoot = $null
$script:SevenZipPath = $null

function Write-ReleaseLog {
    param(
        [Parameter(Mandatory = $true)]
        [string]$Message,
        [ValidateSet("INFO", "BUILD", "PACK", "SUCCESS", "WARNING", "ERROR")]
        [string]$Level = "INFO"
    )

    $color = switch ($Level) {
        "INFO" { "Cyan" }
        "BUILD" { "Blue" }
        "PACK" { "Magenta" }
        "SUCCESS" { "Green" }
        "WARNING" { "Yellow" }
        "ERROR" { "Red" }
    }

    $timestamp = Get-Date -Format "HH:mm:ss"
    Write-Host "[$timestamp] [$Level] $Message" -ForegroundColor $color
}

function New-ReleaseArchive {
    param(
        [string]$SourceDirectory,
        [string]$ArchiveName,
        [string]$DestinationDirectory,
        [switch]$FilesAtRoot,
        [switch]$IncludeAllEntries
    )

    $temporaryArchivePath = Join-Path $DestinationDirectory "$ArchiveName.tmp.zip"
    $archivePath = Join-Path $DestinationDirectory "$ArchiveName.zip"
    $compressionStopwatch = [Diagnostics.Stopwatch]::StartNew()
    $sevenZipOutput = @()
    try {
        Write-ReleaseLog -Level PACK -Message "Packing $ArchiveName.zip"
        $archiveArguments = @(
            "a"
            "-tzip"
            "-mx=9"
            "-mmt=on"
            "-y"
            "-bd"
            $temporaryArchivePath
        )

        Push-Location $SourceDirectory
        try {
            if ($FilesAtRoot) {
                $archiveFiles = @(
                    Get-ChildItem -LiteralPath $SourceDirectory -File |
                        ForEach-Object { $_.Name }
                )
                if ($archiveFiles.Count -eq 0) {
                    throw "No files were found to archive in $SourceDirectory."
                }
                $archiveArguments += $archiveFiles
            }
            elseif ($IncludeAllEntries) {
                $archiveEntries = @(
                    Get-ChildItem -LiteralPath $SourceDirectory -Force |
                        ForEach-Object { $_.Name }
                )
                if ($archiveEntries.Count -eq 0) {
                    throw "No entries were found to archive in $SourceDirectory."
                }
                $archiveArguments += $archiveEntries
            }
            else {
                $archiveArguments += "BepInEx"
            }

            $sevenZipOutput = @(& $script:SevenZipPath @archiveArguments 2>&1)
            $sevenZipExitCode = $LASTEXITCODE
        }
        finally {
            Pop-Location
        }

        foreach ($line in $sevenZipOutput) {
            $text = [string]$line
            if ($text -match "(?i)\bwarning\b") {
                $script:ReleaseDiagnostics.Add($text)
                Write-ReleaseLog -Level WARNING -Message "7-Zip: $text"
            }
            elseif ($text -match "(?i)\berror\b") {
                $script:ReleaseDiagnostics.Add($text)
                Write-ReleaseLog -Level ERROR -Message "7-Zip: $text"
            }
            elseif (-not [string]::IsNullOrWhiteSpace($text)) {
                Write-ReleaseLog -Level INFO -Message "7-Zip: $text"
            }
        }
        if ($sevenZipExitCode -ne 0) {
            throw "7-Zip failed to create $ArchiveName.zip (exit code $sevenZipExitCode)."
        }
        if (-not (Test-Path -LiteralPath $temporaryArchivePath -PathType Leaf)) {
            throw "7-Zip reported success but did not create $temporaryArchivePath."
        }

        $compressionStopwatch.Stop()
        Move-Item -LiteralPath $temporaryArchivePath -Destination $archivePath -Force
        $archiveFile = Get-Item -LiteralPath $archivePath
        Write-ReleaseLog -Level SUCCESS -Message (
            "Created {0} ({1:N0} bytes) in {2:N2}s" -f
            $archiveFile.Name, $archiveFile.Length, $compressionStopwatch.Elapsed.TotalSeconds
        )
        return [pscustomobject]@{
            Name            = $archiveFile.Name
            FullName        = $archiveFile.FullName
            SizeBytes       = $archiveFile.Length
            CompressionTime = $compressionStopwatch.Elapsed
        }
    }
    finally {
        if ($compressionStopwatch.IsRunning) {
            $compressionStopwatch.Stop()
        }
        if (Test-Path -LiteralPath $temporaryArchivePath) {
            Remove-Item -LiteralPath $temporaryArchivePath -Force
        }
    }
}

function Find-SevenZip {
    $localSevenZip = Join-Path $PSScriptRoot "7z.exe"
    if (Test-Path -LiteralPath $localSevenZip -PathType Leaf) {
        return $localSevenZip
    }

    $pathCommand = Get-Command "7z.exe" -ErrorAction SilentlyContinue
    if ($pathCommand) {
        return $pathCommand.Source
    }

    foreach ($candidate in @(
        (Join-Path $env:ProgramFiles "7-Zip\7z.exe"),
        (Join-Path ${env:ProgramFiles(x86)} "7-Zip\7z.exe")
    )) {
        if ($candidate -and (Test-Path -LiteralPath $candidate -PathType Leaf)) {
            return $candidate
        }
    }

    return $null
}

function Get-ProjectTargetFramework {
    param(
        [Parameter(Mandatory = $true)]
        [string]$ProjectPath
    )

    $evaluationOutput = @(
        & dotnet msbuild $ProjectPath -getProperty:TargetFramework -nologo 2>&1
    )
    $evaluationExitCode = $LASTEXITCODE
    if ($evaluationExitCode -ne 0) {
        throw "Could not evaluate the target framework for $ProjectPath (exit code $evaluationExitCode): $($evaluationOutput -join ' ')"
    }

    $targetFramework = @(
        $evaluationOutput |
            ForEach-Object { ([string]$_).Trim() } |
            Where-Object { -not [string]::IsNullOrWhiteSpace($_) }
    ) | Select-Object -Last 1
    if (-not $targetFramework) {
        throw "MSBuild returned no target framework for $ProjectPath."
    }

    return [string]$targetFramework
}

try {
    if (-not (Test-Path -LiteralPath $solutionPath)) {
        throw "Solution file not found: $solutionPath"
    }

    $script:SevenZipPath = Find-SevenZip
    if (-not $script:SevenZipPath) {
        throw "7z.exe was not found. Place 7z.exe next to release.ps1, add it to PATH, or install it in the standard 7-Zip directory."
    }

    Write-ReleaseLog -Level INFO -Message "Using 7-Zip: $script:SevenZipPath"

    [xml]$solution = Get-Content -LiteralPath $solutionPath -Raw
    $solutionProjects = @(
        $solution.SelectNodes("//Project") |
            ForEach-Object { $_.GetAttribute("Path") } |
            Where-Object { $_ }
    )
    $frameworkProjects = @(
        $solutionProjects | Where-Object { $_ -match "(?i)CustomPlantClass" }
    )
    $projects = @(
        $solutionProjects |
            Where-Object { $_ -notmatch "(?i)CustomPlantClass|Splash screen remover|UltiFireThree" }
    )

    if ($projects.Count -eq 0) {
        throw "No eligible projects were found in $solutionPath."
    }
    if ($frameworkProjects.Count -eq 0) {
        throw "No CustomPlantClass projects were found in $solutionPath."
    }
    Write-ReleaseLog -Level INFO -Message (
        "Selected {0} mod projects; excluding CustomPlantClass projects, Splash screen remover, and UltiFireThree." -f
        $projects.Count
    )

    New-Item -ItemType Directory -Path $OutputDirectory -Force | Out-Null
    $stagingRoot = Join-Path ([IO.Path]::GetTempPath()) "PVZRH-release-$PID"
    New-Item -ItemType Directory -Path $stagingRoot -Force | Out-Null

    $buildStopwatch = [Diagnostics.Stopwatch]::StartNew()
    Write-ReleaseLog -Level BUILD -Message "Building $solutionPath in $Configuration configuration with embedded symbols."
    & dotnet build $solutionPath --configuration $Configuration -p:DebugType=embedded 2>&1 |
        ForEach-Object {
            $text = [string]$_
        if ($text -match "(?i)\bwarning\s+[A-Z]+\d+\b") {
                $script:ReleaseDiagnostics.Add($text)
                Write-ReleaseLog -Level WARNING -Message $text
            }
        elseif ($text -match "(?i)\berror\s+[A-Z]+\d+\b") {
                $script:ReleaseDiagnostics.Add($text)
                Write-ReleaseLog -Level ERROR -Message $text
            }
            else {
                Write-Host "  $text" -ForegroundColor DarkGray
            }
        }
    $buildExitCode = $LASTEXITCODE
    $buildStopwatch.Stop()
    if ($buildExitCode -ne 0) {
        throw "Solution build failed (exit code $buildExitCode)."
    }
    Write-ReleaseLog -Level SUCCESS -Message (
        "Solution build completed successfully in {0:N2}s." -f $buildStopwatch.Elapsed.TotalSeconds
    )

    $firstFrameworkProjectPath = Join-Path $PSScriptRoot $frameworkProjects[0]
    $frameworkTarget = Get-ProjectTargetFramework -ProjectPath $firstFrameworkProjectPath
    $frameworkOutputDirectory = Join-Path $buildDirectory $frameworkTarget
    $frameworkFiles = @(
        Get-ChildItem -LiteralPath $frameworkOutputDirectory -File |
            Where-Object { $_.Name -like "CustomPlantClass*" -and $_.Extension -ne ".pdb" }
    )
    if ($frameworkFiles.Count -eq 0) {
        throw "No CustomPlantClass files were found in $frameworkOutputDirectory."
    }
    $releaseFrameworkFiles = @(
        $frameworkFiles | Where-Object { $_.Extension -ne ".xml" }
    )
    if ($releaseFrameworkFiles.Count -eq 0) {
        throw "No non-XML CustomPlantClass files were found in $frameworkOutputDirectory."
    }

    $nugetPackageRoot = if ($env:NUGET_PACKAGES) {
        $env:NUGET_PACKAGES
    }
    else {
        Join-Path $env:USERPROFILE ".nuget\packages"
    }
    $compilerPackageDirectories = @(
        (Join-Path $nugetPackageRoot "microsoft.codeanalysis.csharp\4.8.0\lib\net6.0"),
        (Join-Path $nugetPackageRoot "microsoft.codeanalysis.common\4.8.0\lib\net6.0")
    )
    $compilerFiles = @(
        (Join-Path $compilerPackageDirectories[0] "Microsoft.CodeAnalysis.CSharp.dll"),
        (Join-Path $compilerPackageDirectories[1] "Microsoft.CodeAnalysis.dll"),
        (Join-Path $nugetPackageRoot "system.collections.immutable\7.0.0\lib\net6.0\System.Collections.Immutable.dll"),
        (Join-Path $nugetPackageRoot "system.reflection.metadata\7.0.0\lib\net6.0\System.Reflection.Metadata.dll"),
        (Join-Path $nugetPackageRoot "system.runtime.compilerservices.unsafe\6.0.0\lib\net6.0\System.Runtime.CompilerServices.Unsafe.dll")
    )
    $missingCompilerFiles = @(
        $compilerFiles | Where-Object { -not (Test-Path -LiteralPath $_ -PathType Leaf) }
    )
    if ($missingCompilerFiles.Count -gt 0) {
        throw "Required Microsoft.CodeAnalysis runtime files are missing from the NuGet cache: $($missingCompilerFiles -join ', '). Restore the solution packages and retry."
    }
    $compilerLocaleFiles = @{}
    foreach ($culture in @("zh-Hans", "zh-Hant")) {
        $cultureFiles = @(
            foreach ($packageDirectory in $compilerPackageDirectories) {
                $cultureDirectory = Join-Path $packageDirectory $culture
                if (Test-Path -LiteralPath $cultureDirectory -PathType Container) {
                    Get-ChildItem -LiteralPath $cultureDirectory -File -Filter "*.resources.dll"
                }
            }
        )
        if ($cultureFiles.Count -eq 0) {
            throw "No Microsoft.CodeAnalysis locale resources were found for $culture."
        }
        $compilerLocaleFiles[$culture] = $cultureFiles
    }
    Write-ReleaseLog -Level INFO -Message (
        "Prepared {0} compiler dependencies and locale resources for {1}." -f
        $compilerFiles.Count, ($compilerLocaleFiles.Keys -join ", ")
    )

    $developerPackDirectory = Join-Path $stagingRoot "CustomPlantClass-DeveloperPack"
    New-Item -ItemType Directory -Path $developerPackDirectory -Force | Out-Null
    Copy-Item -LiteralPath $frameworkFiles.FullName -Destination $developerPackDirectory

    $allModsDirectory = Join-Path $stagingRoot "AllMods"
    $allModsPluginsDirectory = Join-Path $allModsDirectory "BepInEx\plugins"
    $allModsAssembliesDirectory = Join-Path $allModsPluginsDirectory "Mods"
    $allModsCustomPlantClassDirectory = Join-Path $allModsPluginsDirectory "CustomPlantClass"
    $allModsCompilerDirectory = Join-Path $allModsPluginsDirectory "Compiler"
    New-Item -ItemType Directory -Path (Join-Path $allModsDirectory "BepInEx\core") -Force | Out-Null
    New-Item -ItemType Directory -Path $allModsAssembliesDirectory -Force | Out-Null
    New-Item -ItemType Directory -Path $allModsCustomPlantClassDirectory -Force | Out-Null
    New-Item -ItemType Directory -Path $allModsCompilerDirectory -Force | Out-Null
    Copy-Item -LiteralPath $releaseFrameworkFiles.FullName -Destination $allModsCustomPlantClassDirectory
    Copy-Item -LiteralPath $compilerFiles -Destination $allModsCompilerDirectory
    foreach ($culture in $compilerLocaleFiles.Keys) {
        $cultureDirectory = Join-Path $allModsCompilerDirectory $culture
        New-Item -ItemType Directory -Path $cultureDirectory -Force | Out-Null
        Copy-Item -LiteralPath $compilerLocaleFiles[$culture].FullName -Destination $cultureDirectory
    }
    $allModsFileNames = @{}

    $modIndex = 0
    foreach ($relativeProjectPath in $projects) {
        $modIndex++
        $projectPath = Join-Path $PSScriptRoot $relativeProjectPath
        if (-not (Test-Path -LiteralPath $projectPath)) {
            throw "Project listed in the solution was not found: $projectPath"
        }

        [xml]$project = Get-Content -LiteralPath $projectPath -Raw
        $assemblyNameNode = $project.SelectSingleNode("/Project/PropertyGroup/AssemblyName")

        $assemblyName = if ($assemblyNameNode -and $assemblyNameNode.InnerText.Trim()) {
            $assemblyNameNode.InnerText.Trim()
        }
        else {
            [IO.Path]::GetFileNameWithoutExtension($projectPath)
        }

        $framework = Get-ProjectTargetFramework -ProjectPath $projectPath

        $assemblyPath = Join-Path (Join-Path $buildDirectory $framework) "$assemblyName.dll"
        if (-not (Test-Path -LiteralPath $assemblyPath)) {
            throw "Expected build output was not found: $assemblyPath"
        }

        $modName = [IO.Path]::GetFileNameWithoutExtension($projectPath)
        Write-ReleaseLog -Level INFO -Message (
            "Staging mod {0}/{1}: {2} ({3})" -f $modIndex, $projects.Count, $modName, $assemblyName
        )
        $stagingDirectory = Join-Path $stagingRoot $modName
        $pluginsDirectory = Join-Path $stagingDirectory "BepInEx\plugins"
        $modsDirectory = Join-Path $pluginsDirectory "Mods"
        $customPlantClassDirectory = Join-Path $pluginsDirectory "CustomPlantClass"
        $compilerDirectory = Join-Path $pluginsDirectory "Compiler"
        $coreDirectory = Join-Path $stagingDirectory "BepInEx\core"
        New-Item -ItemType Directory -Path $modsDirectory -Force | Out-Null
        New-Item -ItemType Directory -Path $customPlantClassDirectory -Force | Out-Null
        New-Item -ItemType Directory -Path $compilerDirectory -Force | Out-Null
        New-Item -ItemType Directory -Path $coreDirectory -Force | Out-Null
        Copy-Item -LiteralPath $assemblyPath -Destination $modsDirectory
        Copy-Item -LiteralPath $compilerFiles -Destination $compilerDirectory
        foreach ($culture in $compilerLocaleFiles.Keys) {
            $cultureDirectory = Join-Path $compilerDirectory $culture
            New-Item -ItemType Directory -Path $cultureDirectory -Force | Out-Null
            Copy-Item -LiteralPath $compilerLocaleFiles[$culture].FullName -Destination $cultureDirectory
        }

        $fileName = [IO.Path]::GetFileName($assemblyPath)
        if ($allModsFileNames.ContainsKey($fileName)) {
            throw "Duplicate mod output name '$fileName' prevents creating the AllMods archive."
        }
        $allModsFileNames[$fileName] = $true
        Copy-Item -LiteralPath $assemblyPath -Destination $allModsAssembliesDirectory
        Copy-Item -LiteralPath $releaseFrameworkFiles.FullName -Destination $customPlantClassDirectory
        $archiveResult = New-ReleaseArchive -SourceDirectory $stagingDirectory `
            -ArchiveName $modName -DestinationDirectory $OutputDirectory
        $archiveResults.Add($archiveResult)

        Remove-Item -LiteralPath $stagingDirectory -Recurse -Force
    }

    Write-ReleaseLog -Level INFO -Message "Packing the CustomPlantClass developer pack."
    $developerArchiveResult = New-ReleaseArchive -SourceDirectory $developerPackDirectory `
        -ArchiveName "CustomPlantClass-DeveloperPack" -DestinationDirectory $OutputDirectory -FilesAtRoot
    $archiveResults.Add($developerArchiveResult)

    $templateDirectory = Join-Path $PSScriptRoot "aaa-Template"
    if (-not (Test-Path -LiteralPath $templateDirectory -PathType Container)) {
        throw "Template directory was not found: $templateDirectory"
    }
    $rootPropsFiles = @(
        Get-ChildItem -LiteralPath $PSScriptRoot -File -Filter "*.props"
    )
    if ($rootPropsFiles.Count -eq 0) {
        throw "No root .props files were found in $PSScriptRoot."
    }
    $templatePackDirectory = Join-Path $stagingRoot "Template-DeveloperPack"
    New-Item -ItemType Directory -Path $templatePackDirectory -Force | Out-Null
    Copy-Item -LiteralPath $templateDirectory -Destination $templatePackDirectory -Recurse
    Copy-Item -LiteralPath $rootPropsFiles.FullName -Destination $templatePackDirectory
    Write-ReleaseLog -Level INFO -Message "Packing the aaa-Template developer pack."
    $templateArchiveResult = New-ReleaseArchive -SourceDirectory $templatePackDirectory `
        -ArchiveName "Template-DeveloperPack" -DestinationDirectory $OutputDirectory -IncludeAllEntries
    $archiveResults.Add($templateArchiveResult)

    Write-ReleaseLog -Level INFO -Message "Packing the combined archive with all selected mods."
    $allModsArchiveResult = New-ReleaseArchive -SourceDirectory $allModsDirectory `
        -ArchiveName "AllMods" -DestinationDirectory $OutputDirectory
    $archiveResults.Add($allModsArchiveResult)
    Write-ReleaseLog -Level SUCCESS -Message (
        "All release archives created in $([IO.Path]::GetFullPath($OutputDirectory))."
    )
}
catch {
    $message = $_.Exception.Message
    $script:ReleaseDiagnostics.Add("ERROR: $message")
    Write-ReleaseLog -Level ERROR -Message $message
}
finally {
    if ($stagingRoot -and (Test-Path -LiteralPath $stagingRoot)) {
        try {
            Remove-Item -LiteralPath $stagingRoot -Recurse -Force
        }
        catch {
            $message = "Failed to clean staging directory: $($_.Exception.Message)"
            $script:ReleaseDiagnostics.Add("ERROR: $message")
            Write-ReleaseLog -Level ERROR -Message $message
        }
    }

    $releaseStopwatch.Stop()
    Write-Host "`nWarnings and errors:" -ForegroundColor Cyan
    if ($script:ReleaseDiagnostics.Count -eq 0) {
        Write-ReleaseLog -Level SUCCESS -Message "None."
    }
    else {
        foreach ($diagnostic in $script:ReleaseDiagnostics) {
            if ($diagnostic -like "ERROR:*") {
                Write-ReleaseLog -Level ERROR -Message $diagnostic
            }
            else {
                Write-ReleaseLog -Level WARNING -Message $diagnostic
            }
        }
    }

    Write-Host "`nRelease summary:" -ForegroundColor Cyan
    if ($archiveResults.Count -eq 0) {
        Write-ReleaseLog -Level WARNING -Message "No ZIP files were created."
    }
    else {
        Write-Host ("{0,-42} {1,14} {2,16}" -f "File", "Size", "Compression time") `
            -ForegroundColor Cyan
        foreach ($archive in $archiveResults) {
            $size = if ($archive.SizeBytes -ge 1GB) {
                "{0:N2} GB" -f ($archive.SizeBytes / 1GB)
            }
            elseif ($archive.SizeBytes -ge 1MB) {
                "{0:N2} MB" -f ($archive.SizeBytes / 1MB)
            }
            elseif ($archive.SizeBytes -ge 1KB) {
                "{0:N2} KB" -f ($archive.SizeBytes / 1KB)
            }
            else {
                "$($archive.SizeBytes) B"
            }
            Write-Host (
                "{0,-42} {1,14} {2,13:N2} s" -f
                $archive.Name, $size, $archive.CompressionTime.TotalSeconds
            ) -ForegroundColor Green
        }
    }

    Write-ReleaseLog -Level INFO -Message (
        "Total elapsed time: {0:N2}s" -f $releaseStopwatch.Elapsed.TotalSeconds
    )
    Write-Host "`nPress any key to exit..." -ForegroundColor DarkCyan
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
}

if (@($script:ReleaseDiagnostics | Where-Object { $_ -like "ERROR:*" }).Count -gt 0) {
    exit 1
}
