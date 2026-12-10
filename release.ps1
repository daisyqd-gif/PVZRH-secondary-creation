<#
Build the solution in Release with embedded PDB symbols, then package ZIP files.
The developer pack contains only CustomPlantClass build files at its root.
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

function New-ReleaseArchive {
    param(
        [string]$SourceDirectory,
        [string]$ArchiveName,
        [string]$DestinationDirectory,
        [switch]$FilesAtRoot
    )

    $temporaryArchivePath = Join-Path $DestinationDirectory "$ArchiveName.tmp.zip"
    $archivePath = Join-Path $DestinationDirectory "$ArchiveName.zip"
    $compressionStopwatch = [Diagnostics.Stopwatch]::StartNew()
    $sevenZipOutput = @()
    try {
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
            if ($text -match "(?i)\bwarning\b|\berror\b") {
                $script:ReleaseDiagnostics.Add($text)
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

try {
    if (-not (Test-Path -LiteralPath $solutionPath)) {
        throw "Solution file not found: $solutionPath"
    }

    $script:SevenZipPath = Find-SevenZip
    if (-not $script:SevenZipPath) {
        throw "7z.exe was not found. Place 7z.exe next to release.ps1, add it to PATH, or install it in the standard 7-Zip directory."
    }
    Write-Host "Using 7-Zip: $script:SevenZipPath"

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

    New-Item -ItemType Directory -Path $OutputDirectory -Force | Out-Null
    $stagingRoot = Join-Path ([IO.Path]::GetTempPath()) "PVZRH-release-$PID"
    New-Item -ItemType Directory -Path $stagingRoot -Force | Out-Null

    Write-Host "Building solution in $Configuration configuration..."
    $buildOutput = @(
        & dotnet build $solutionPath --configuration $Configuration -p:DebugType=embedded 2>&1
    )
    $buildExitCode = $LASTEXITCODE
    foreach ($line in $buildOutput) {
        $text = [string]$line
        if ($text -match "(?i)\bwarning\b|\berror\b") {
            $script:ReleaseDiagnostics.Add($text)
        }
    }
    if ($buildExitCode -ne 0) {
        throw "Solution build failed (exit code $buildExitCode)."
    }

    $firstFrameworkProjectPath = Join-Path $PSScriptRoot $frameworkProjects[0]
    [xml]$firstFrameworkProject = Get-Content -LiteralPath $firstFrameworkProjectPath -Raw
    $firstFrameworkNode = $firstFrameworkProject.SelectSingleNode("/Project/PropertyGroup/TargetFramework")
    if (-not $firstFrameworkNode -or -not $firstFrameworkNode.InnerText.Trim()) {
        throw "Could not determine the target framework for $firstFrameworkProjectPath."
    }
    $frameworkOutputDirectory = Join-Path $buildDirectory $firstFrameworkNode.InnerText.Trim()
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

    $developerPackDirectory = Join-Path $stagingRoot "CustomPlantClass-DeveloperPack"
    New-Item -ItemType Directory -Path $developerPackDirectory -Force | Out-Null
    Copy-Item -LiteralPath $frameworkFiles.FullName -Destination $developerPackDirectory

    $allModsDirectory = Join-Path $stagingRoot "AllMods"
    $allModsPluginsDirectory = Join-Path $allModsDirectory "BepInEx\plugins"
    $allModsAssembliesDirectory = Join-Path $allModsPluginsDirectory "Mods"
    $allModsCustomPlantClassDirectory = Join-Path $allModsPluginsDirectory "CustomPlantClass"
    New-Item -ItemType Directory -Path (Join-Path $allModsDirectory "BepInEx\core") -Force | Out-Null
    New-Item -ItemType Directory -Path $allModsAssembliesDirectory -Force | Out-Null
    New-Item -ItemType Directory -Path $allModsCustomPlantClassDirectory -Force | Out-Null
    Copy-Item -LiteralPath $releaseFrameworkFiles.FullName -Destination $allModsCustomPlantClassDirectory
    $allModsFileNames = @{}

    foreach ($relativeProjectPath in $projects) {
        $projectPath = Join-Path $PSScriptRoot $relativeProjectPath
        if (-not (Test-Path -LiteralPath $projectPath)) {
            throw "Project listed in the solution was not found: $projectPath"
        }

        [xml]$project = Get-Content -LiteralPath $projectPath -Raw
        $assemblyNameNode = $project.SelectSingleNode("/Project/PropertyGroup/AssemblyName")
        $frameworkNode = $project.SelectSingleNode("/Project/PropertyGroup/TargetFramework")

        $assemblyName = if ($assemblyNameNode -and $assemblyNameNode.InnerText.Trim()) {
            $assemblyNameNode.InnerText.Trim()
        }
        else {
            [IO.Path]::GetFileNameWithoutExtension($projectPath)
        }

        if (-not $frameworkNode -or -not $frameworkNode.InnerText.Trim()) {
            throw "Could not determine the target framework for $projectPath."
        }
        $framework = $frameworkNode.InnerText.Trim()

        $assemblyPath = Join-Path (Join-Path $buildDirectory $framework) "$assemblyName.dll"
        if (-not (Test-Path -LiteralPath $assemblyPath)) {
            throw "Expected build output was not found: $assemblyPath"
        }

        $modName = [IO.Path]::GetFileNameWithoutExtension($projectPath)
        $stagingDirectory = Join-Path $stagingRoot $modName
        $pluginsDirectory = Join-Path $stagingDirectory "BepInEx\plugins"
        $modsDirectory = Join-Path $pluginsDirectory "Mods"
        $customPlantClassDirectory = Join-Path $pluginsDirectory "CustomPlantClass"
        $coreDirectory = Join-Path $stagingDirectory "BepInEx\core"
        New-Item -ItemType Directory -Path $modsDirectory -Force | Out-Null
        New-Item -ItemType Directory -Path $customPlantClassDirectory -Force | Out-Null
        New-Item -ItemType Directory -Path $coreDirectory -Force | Out-Null
        Copy-Item -LiteralPath $assemblyPath -Destination $modsDirectory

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
        Write-Host "Created $($archiveResult.FullName)"
    }

    $developerArchiveResult = New-ReleaseArchive -SourceDirectory $developerPackDirectory `
        -ArchiveName "CustomPlantClass-DeveloperPack" -DestinationDirectory $OutputDirectory -FilesAtRoot
    $archiveResults.Add($developerArchiveResult)
    Write-Host "Created $($developerArchiveResult.FullName)"

    $allModsArchiveResult = New-ReleaseArchive -SourceDirectory $allModsDirectory `
        -ArchiveName "AllMods" -DestinationDirectory $OutputDirectory
    $archiveResults.Add($allModsArchiveResult)
    Write-Host "Created $($allModsArchiveResult.FullName)"
}
catch {
    $script:ReleaseDiagnostics.Add("ERROR: $($_.Exception.Message)")
}
finally {
    if ($stagingRoot -and (Test-Path -LiteralPath $stagingRoot)) {
        try {
            Remove-Item -LiteralPath $stagingRoot -Recurse -Force
        }
        catch {
            $script:ReleaseDiagnostics.Add("ERROR: Failed to clean staging directory: $($_.Exception.Message)")
        }
    }

    $releaseStopwatch.Stop()
    Write-Host "`nWarnings and errors:"
    if ($script:ReleaseDiagnostics.Count -eq 0) {
        Write-Host "  None."
    }
    else {
        foreach ($diagnostic in $script:ReleaseDiagnostics) {
            Write-Host "  $diagnostic"
        }
    }

    Write-Host "`nRelease summary:"
    if ($archiveResults.Count -eq 0) {
        Write-Host "  No ZIP files were created."
    }
    else {
        "{0,-42} {1,14} {2,16}" -f "File", "Size", "Compression time" | Write-Host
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
            "{0,-42} {1,14} {2,13:N2} s" -f $archive.Name, $size, $archive.CompressionTime.TotalSeconds |
                Write-Host
        }
    }

    Write-Host ("  Total elapsed time: {0:N2} s" -f $releaseStopwatch.Elapsed.TotalSeconds)
    Write-Host "`nPress any key to exit..."
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
}

if (@($script:ReleaseDiagnostics | Where-Object { $_ -like "ERROR:*" }).Count -gt 0) {
    exit 1
}
