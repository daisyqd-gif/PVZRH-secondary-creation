namespace CustomPlantClass.Main
{
    /// <summary>
    /// Tools for formatting strings
    /// </summary>
    public static class StringFormatter
    {        /// <summary>
        /// Formats the strong-ultimate upgrade text for an unlocked plant
        /// and its variant, including their parent plant recipes.
        /// </summary>
        public static string FormatSPUpgradeBuff(
            string unlockedPlantName,
            string baseUltimateName,
            string parentPlant2Name,
            string unlockedVariantPlantName,
            string baseVariantUltimateName
        )
        {
            return "<color=#800080>【SP进化】</color>：\n" +
                $"<nobr>解锁<color=red>{unlockedPlantName}</color>\n" +
                $"{baseUltimateName} + {parentPlant2Name}</nobr>\n" +
                $"<nobr>解锁<color=red>{unlockedVariantPlantName}</color>\n" +
                $"{baseVariantUltimateName} + {parentPlant2Name}</nobr>\n" +
                "继承原转换配方";
        }
        /// <summary>
        /// Formats proprietary buff text for a weak or strong ultimate. Can also be used for synergy buffs
        /// </summary>
        /// <param name="buffName">the name of the buff</param>
        /// <param name="basePlantAndEffect">Item1: the name of the base plant, Item2: the effect of the buff on the base plant</param>
        /// <param name="variantPlantAndEffect">Item1: the name of the variant plant, Item2: the effect of the buff on the variant plant</param>
        /// <param name="isUnlockVariant">Set to true if this buff unlocks the variant</param>
        /// <param name="allowSPInheridence">Set to true if the buff can be partially or fully inherited by sp forms</param>
        /// <returns></returns>
        public static string FormatPlantBuff(
            string buffName,
            (string,string) basePlantAndEffect,
            (string,string) variantPlantAndEffect = default,
            bool isUnlockVariant = false,
            bool allowSPInheridence = false
        )
        {
            return $"{buffName}：\n"+
                    (isUnlockVariant && variantPlantAndEffect != default && !string.IsNullOrWhiteSpace(variantPlantAndEffect.Item1)
                    ? $"<nobr>·解锁<color=red>{variantPlantAndEffect.Item1}</color></nobr>\n" : "")+
                    $"◆<color=red>{basePlantAndEffect.Item1}</color>：{basePlantAndEffect.Item2}\n"+
                    (variantPlantAndEffect != default && !string.IsNullOrWhiteSpace(variantPlantAndEffect.Item1)
                    ? $"◆<color=red>{variantPlantAndEffect.Item1}</color>：{variantPlantAndEffect.Item2}\n" : "")+
                    (allowSPInheridence ? "◆进阶形态共享以上效果" : "");
        }
        /// <summary>
        /// Formats upgradable proprietary buff text for a weak or strong ultimate.
        /// </summary>
        /// <param name="buffName">the name of the buff</param>
        /// <param name="basePlantAndEffect">Item1: the name of the base plant, Item2: the effect of the buff on the base plant</param>
        /// <param name="variantPlantAndEffect">Item1: the name of the variant plant, Item2: the effect of the buff on the variant plant</param>
        /// <param name="upgradeEffect">Base plant upgrade effect</param>
        /// <param name="variantUpgradeEffect">Variant upgrade effect</param>
        /// <param name="isUnlockVariant">Set to true if this buff unlocks the variant</param>
        /// <param name="allowSPInheridence">Set to true if the buff can be partially or fully inherited by sp forms</param>
        /// <returns></returns>
        public static string FormatUpgradablePlantBuff(
            string buffName,
            (string,string) basePlantAndEffect,
            string upgradeEffect,
            (string,string) variantPlantAndEffect = default,
            string variantUpgradeEffect = "",
            bool isUnlockVariant = false,
            bool allowSPInheridence = false
        )
        {
            return $"{buffName}：\n"+
                    (isUnlockVariant && variantPlantAndEffect != default && !string.IsNullOrWhiteSpace(variantPlantAndEffect.Item1)
                    ? $"<nobr>·解锁<color=red>{variantPlantAndEffect.Item1}</color></nobr>\n" : "")+
                    $"◆<color=red>{basePlantAndEffect.Item1}</color>：{basePlantAndEffect.Item2}\n"+
                    $"<color=#FF7400>升级</color>：{upgradeEffect}"+
                    (variantPlantAndEffect != default && !string.IsNullOrWhiteSpace(variantPlantAndEffect.Item1)
                    ? $"◆<color=red>{variantPlantAndEffect.Item1}</color>：{variantPlantAndEffect.Item2}\n"+
                    $"<color=#FF7400>升级</color>：{variantUpgradeEffect}" : "")+
                    (allowSPInheridence ? "◆进阶形态共享以上效果" : "");
        }
        /// <summary>
        /// Formats open buff text for a weak or strong ultimate.
        /// </summary>
        /// <param name="buffName">the name of the buff</param>
        /// <param name="effect">the name of the buff</param>
        /// <param name="variantName">Name of the variant to be unlocked</param>
        /// <param name="isUnlockVariant">Set to true if this buff unlocks the variant</param>
        /// <returns></returns>
        public static string FormatPlantBuff(
            string buffName,
            string effect,
            string variantName = "",
            bool isUnlockVariant = false
        )
        {
            return $"{buffName}："+
                    (isUnlockVariant && !string.IsNullOrWhiteSpace(variantName)
                    ? $"<nobr>·解锁<color=red>{variantName}</color></nobr>\n" : "")+$"\n{effect}";
        }
        /// <summary>
        /// Formats open buff text for a weak or strong ultimate.
        /// </summary>
        /// <param name="buffName">the name of the buff</param>
        /// <param name="effect">the name of the buff</param>
        /// <param name="upgradeEffect">Base plant upgrade effect</param>
        /// <param name="variantName">Name of the variant to be unlocked</param>
        /// <param name="isUnlockVariant">Set to true if this buff unlocks the variant</param>
        /// <returns></returns>
        public static string FormatUpgradablePlantBuff(
            string buffName,
            string effect,
            string upgradeEffect,
            string variantName = "",
            bool isUnlockVariant = false
        )
        {
            return $"{buffName}："+
                    (isUnlockVariant && !string.IsNullOrWhiteSpace(variantName)
                    ? $"<nobr>·解锁<color=red>{variantName}</color></nobr>\n" : "")+$"\n{effect}"+
                    $"<color=#FF7400>升级</color>：{upgradeEffect}";
        }
        /// <summary>
        /// Formats the unlock text for a strong-ultimate plant and its variant,
        /// including the variant transformation recipe.
        /// </summary>
        public static string FormatStrongUltimateUnlockBuff
        (
            string unlockedPlantName,
            string basePlant1,
            string baseplant2,
            string unlockedVariantPlantName,
            string variantToBase,
            string baseToVariant
        )
        {
            return $"<nobr>解锁<color=red>{unlockedPlantName}</color>\n" +
                    $"{basePlant1}+{baseplant2}</nobr>\n" +
                    $"<nobr>解锁<color=red>{unlockedVariantPlantName}</color></nobr>\n" +
                    $"<nobr>{variantToBase}←→{baseToVariant}</nobr>";

        }
        /// <summary>
        /// Formats the unlock text for a strong-ultimate plant
        /// and its two parent plants.
        /// </summary>
        public static string FormatStrongUltimateUnlockBuff
        (
            string unlockedPlantName,
            string basePlant1,
            string baseplant2
        )
        {
            return $"<nobr>解锁<color=red>{unlockedPlantName}</color>\n" +
                    $"{basePlant1}+{baseplant2}</nobr>";

        }
        /// <summary>
        /// Formats a rogue zombie description using health and attack
        /// classifications from the corresponding enums.
        /// </summary>
        public static string RogueZombieTextFormatter(string name, int level, RogueZombieHealth healthDesc, RogueZombieAttack attackDesc, string special)
        => RogueZombieTextFormatter
        (
            name,
            level,
            healthDesc switch
            {
                RogueZombieHealth.VeryLow => "很低",
                RogueZombieHealth.Low => "低",
                RogueZombieHealth.Mid => "中",
                RogueZombieHealth.High => "高",
                RogueZombieHealth.VeryHigh => "很高",
                _ => "未知"
            },
            attackDesc switch
            {
                RogueZombieAttack.VeryLow => "很低",
                RogueZombieAttack.Low => "低",
                RogueZombieAttack.Mid => "中",
                RogueZombieAttack.High => "高",
                RogueZombieAttack.VeryHigh => "很高",
                RogueZombieAttack.Crashing => "碾压",
                _ => "未知"
            },
            special
        );

        /// <summary>
        /// Formats a rogue zombie description from explicit health
        /// and attack description strings.
        /// </summary>
        public static string RogueZombieTextFormatter(string name, int level, string healthDesc, string attackDesc, string special)
        => $"{name?.Trim()}\n僵尸等级：{level}\n韧性：{healthDesc?.Trim()}\n攻击力：{attackDesc?.Trim()}\n特点：{special?.Trim()}\n";
        /// <summary>
        /// Builds formatted almanac text for a plant
        /// from its introduction and optional details.
        /// </summary>
        public static string CreateAlmanacEntry(
            string introduction,
            string specialtext = "removeifthisisdefaulted",
            (string, string) recipe = default,
            (object damage, float secondsinterval) attackinterval = default,
            (object amount, float interval, string unit) produceinterval = default,
            string[] specialeffects = null,
            (string, string) variantswitch = default,
            string feature = "removeifthisisdefaulted",
            string creator = "removeifthisisdefaulted",
            string usageconditions = "removeifthisisdefaulted",
            string flavor = "removeifthisisdefaulted")
        {
            //var sb = new StringBuilder();
            var entry = new AlmanacEntryData(introduction,specialtext != "removeifthisisdefaulted" ? specialtext : "");

            // Creator
            if (creator != "removeifthisisdefaulted")
                entry.Append(new DefaultAlmanacBlock("作者",creator));

            // Usage conditions
            if (usageconditions != "removeifthisisdefaulted")
                entry.Append(new DefaultAlmanacBlock("使用条件",usageconditions));

            // Recipe (optional for infuseable plants)
            if (recipe != default)
                entry.Append(new DefaultAlmanacBlock("融合配方",$"{recipe.Item1}+{recipe.Item2}"));

            // Variant switch
            if (variantswitch != default)
                entry.Append(new VariantAlmanacBlock(variantswitch.Item1,variantswitch.Item2));

            // Attack interval
            if (attackinterval != default)
                entry.Append(new DefaultAlmanacBlock("伤害",$"{attackinterval.damage}/{attackinterval.secondsinterval}秒"));

            // Produce interval
            if (produceinterval != default)
                entry.Append(new DefaultAlmanacBlock("生产",$"{produceinterval.amount}{produceinterval.unit}/{produceinterval.interval}秒"));

            // Feature
            if (feature != "removeifthisisdefaulted")
                entry.Append(new DefaultAlmanacBlock("特性",feature));

            // Special effects list
            if (specialeffects != null && specialeffects.Length > 0)
            {
                entry.Append(new AbilityTitleBlock());
                for (int i = 0; i < specialeffects.Length; i++)
                {
                    entry.Append(new AbilityAlmanacBlock((uint)i.AtMost(20),specialeffects[i]));
                }
            }

            // Flavor text
            if (flavor != "removeifthisisdefaulted")
            {
                entry.Append(new DefaultAlmanacBlock(flavor,""));
            }

            return entry;
        }

        /// <summary>
        /// Creates an xml colored block in this format: &lt;color=#color&gt;text&lt;/color&gt;
        /// </summary>
        public static string CreateColoredBlock(string text, Color color) => $"<color=#{color.r:X2}{color.g:X2}{color.b:X2}>{text}</color>";
        /// <summary>
        /// Creates an xml colored block in this format: &lt;color=#color&gt;text&lt;/color&gt;
        /// </summary>
        public static string CreateColoredBlock(string text, string color) => $"<color={color}>{text}</color>";

        /// <summary>
        /// Chinese character to use instead of a colon
        /// </summary>
        public const string Colon = "：";

        /// <summary>
        /// Chinese character to use instead of a semicolon
        /// </summary>
        public const string Semicolon = "；";
        
        /// <summary>
        /// Quote character to use in strings
        /// </summary>
        public const string LeftQuote = "“";
        
        /// <summary>
        /// Quote character to use in strings
        /// </summary>
        public const string RightQuote = "”";

        /// <summary>
        /// Chinese lenticular bracket (left)
        /// </summary>
        public const string LenticularLeft = "【";

        /// <summary>
        /// Chinese lenticular bracket (right)
        /// </summary>
        public const string LenticularRight = "】";

        /// <summary>
        /// Rhombus bullet point
        /// </summary>
        public const string RBulletPoint = "◆";
    }
    /// <summary>
    /// Alternative method to make almanac entries, more flexible
    /// </summary>
    public struct AlmanacEntryData
    {
        /// <summary/>
        public AlmanacEntryData(string introduction, string blueText = "")
        {
            sb = new();
            sb.AppendLine(introduction);
            sb.AppendLine();

            // Special text (blue highlight)
            if (!string.IsNullOrWhiteSpace(blueText))
            {
                sb.AppendLine($"<color=#0000FF>{blueText}</color>");
                sb.AppendLine();
            }
        }
        /// <summary/>
        public readonly StringBuilder sb;
        /// <summary/>
        public void Append(params IAlmanacBlock[] blocks)
        {
            foreach( var i in blocks)
            {
                sb.AppendLine(i.Format());
            }
        }

        /// <summary/>
        public override string ToString()
        {
            return sb.ToString();
        }

        /// <summary/>
        public static implicit operator string(AlmanacEntryData self) => self.ToString();
    }
    /// <summary/>
    public class DefaultAlmanacBlock(string name, string description) : IAlmanacBlock
    {
        /// <summary/>
        public string Name { get; } = name;
        /// <summary/>
        public string Description { get; } = description;
    }
    /// <summary/>
    public class VariantAlmanacBlock(string base1, string base2) : IAlmanacBlock
    {
        /// <summary/>
        public string Name { get; } = "转化配方";
        /// <summary/>
        public string Description { get; } = $"{base1}←→{base2}";
    }
    /// <summary/>
    public class SingleAlmanacBlock(string name) : IAlmanacBlock
    {
        /// <summary/>
        public string Name { get; } = name;
        /// <summary/>
        public string Description { get; } = "";
    }
    /// <summary/>
    public class AbilityTitleBlock : IAlmanacBlock
    {
        /// <summary/>
        public string Name { get; } = "特点";
        /// <summary/>
        public string Description { get; } = "";
    }
    /// <summary/>
    public class AbilityAlmanacBlock(uint index, string description) : IAlmanacBlock
    {
        /// <summary/>
        public string Name { get; } = index switch
        {
            1 => "①",
            2 => "②",
            3 => "③",
            4 => "④",
            5 => "⑤",
            6 => "⑥",
            7 => "⑦",
            8 => "⑧",
            9 => "⑨",
            10 => "⑩",
            11 => "⑪",
            12 => "⑫",
            13 => "⑬",
            14 => "⑭",
            15 => "⑮",
            16 => "⑯",
            17 => "⑰",
            18 => "⑱",
            19 => "⑲",
            20 => "⑳",
            _ => ""
        };
        /// <summary/>
        public string Description { get; } = description;
    }
    /// <summary/>
    public interface IAlmanacBlock
    {
        /// <summary/>
        public string Name { get; }
        /// <summary/>
        public string Description { get; }
        /// <summary/>
        public sealed string Format() => $"<color={"#3D1400"}>{Name}：</color><color={"#FF0000"}>{Description}</color>";
    }
}