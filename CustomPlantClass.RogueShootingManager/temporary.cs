#if false
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using GameLevel.RogueShooting;
using GameLevel.RogueShooting.CurseBuffs;
using HarmonyLib;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using System.Collections.Generic;
using UI;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x0200001B RID: 27
[Obsolete("This is reference only")]
internal static class RogueShootingRegistration
{
	// Token: 0x06000073 RID: 115 RVA: 0x00004194 File Offset: 0x00002394
	public static void RegisterPlantConfig(PlantType A_0, string A_1, string A_2, string A_3, Func<BaseConfig> A_4, bool A_5 = false)
	{
		Field0.Add(A_0, new Class65(A_1, A_2, A_3, A_4, A_5));
	}

	// Token: 0x06000074 RID: 116 RVA: 0x000041BC File Offset: 0x000023BC
	
	public static void RegisterBuff(Class64 A_0, Func<Class64, BaseBuff> A_1)
	{
        Class83 @class = new Class83();
		@class.Field0 = A_0;
		if (Field1.Any(new Func<Class66, bool>(@class.IsDuplicateBuff)))
		{
			throw new ArgumentException("Duplicate RogueShooting buff: " + @class.Field0.Prop1 + ".", "definition");
		}
		Field1.Add(new Class66(@class.Field0, A_1));
	}

	// Token: 0x06000075 RID: 117 RVA: 0x0000422C File Offset: 0x0000242C
	
	public static void RegisterExpertPlant(PlantType A_0, string A_1, string A_2, string A_3, string A_4 = "")
	{
		if (A_0 == PlantType.Nothing || Field7.Contains(A_0))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 1);
			defaultInterpolatedStringHandler.AppendLiteral("Invalid or duplicate expert plant: ");
			defaultInterpolatedStringHandler.AppendFormatted(A_0);
			defaultInterpolatedStringHandler.AppendLiteral(".");
			throw new ArgumentException(defaultInterpolatedStringHandler.ToStringAndClear(), "type");
		}
        Class71 @class = new Class71(A_1, ShootingAlmanacCategory.Expert, A_2, A_3, A_4, Quality.diamond, A_0, "", 0);
		RegisterAlmanacEntry(@class);
		Field7.Add(A_0);
	}

	// Token: 0x06000076 RID: 118 RVA: 0x000042B4 File Offset: 0x000024B4
	public static void RegisterReward(Class69 A_0, float A_1 = 0.15f, Quality A_2 = Quality.silver)
	{
		RegisterRewardEntry(A_0, ShootingAlmanacCategory.Other, A_2, A_1, true);
	}

	// Token: 0x06000077 RID: 119 RVA: 0x000042CC File Offset: 0x000024CC
	public static void RegisterSuperUpgrade(Class69 A_0, float A_1 = 0.0001f)
	{
		RegisterRewardEntry(A_0, ShootingAlmanacCategory.SuperUpgrade, Quality.iridescent, A_1, false);
	}

	// Token: 0x06000078 RID: 120 RVA: 0x000042E4 File Offset: 0x000024E4
	
	public static void RegisterTacticGroup(string A_0, int A_1, TacticData A_2, TacticData A_3, TacticData A_4, TacticData A_5, bool A_6 = true)
	{
		if (string.IsNullOrWhiteSpace(A_0) || Field10.ContainsKey(A_0))
		{
			throw new ArgumentException("Invalid or duplicate tactic group: " + A_0 + ".", "name");
		}
		if (A_1 <= 0)
		{
			throw new ArgumentOutOfRangeException("weight");
		}
        TacticData[] array = new TacticData[] { A_2, A_3, A_4, A_5 };
        Class71[] array2 = new Class71[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
            TacticData @class = array[i];
			ValidateAdvBuff(@class);
			string text = FormattableString.Invariant(FormattableStringFactory.Create("Tactics:{0}", new object[] { (int)@class.Prop1 }));
			Quality quality = ((i == array.Length - 1) ? Quality.diamond : Quality.gold);
			array2[i] = new Class71(text, ShootingAlmanacCategory.Tactics, @class.Prop2, @class.Prop3, @class.Prop5, quality, PlantType.Nothing, A_0, i + 1);
			ValidateAlmanacEntry(array2[i]);
		}
		if (array.Select(new Func<TacticData, AdvBuff>(Class82.Field0.GetAdvBuffId)).Distinct().Count() == array.Length)
		{
			foreach (Class71 class2 in array2)
			{
				Field8.Add(class2.Prop1, class2);
			}
			foreach (TacticData class3 in array)
			{
				Field12.Add(class3.Prop1);
			}
			Field10.Add(A_0, new Class73(A_0, A_1, A_6, array));
			return;
		}
		throw new ArgumentException("A tactic group needs four distinct AdvBuff IDs.", "tier1");
	}

	// Token: 0x06000079 RID: 121 RVA: 0x000044AC File Offset: 0x000026AC
	
	public static void RegisterTrial(TacticData A_0, float A_1 = 0.1f, Func<ShootingManager, bool> A_2 = null)
	{
		ValidateProbability(A_1);
		ValidateAdvBuff(A_0);
		RegisterAlmanacEntry(new Class71(FormattableString.Invariant(FormattableStringFactory.Create("Trials:{0}", new object[] { (int)A_0.Prop1 })), ShootingAlmanacCategory.Trials, A_0.Prop2, A_0.Prop3, A_0.Prop5, Quality.curse, PlantType.Nothing, "", 0));
		Field12.Add(A_0.Prop1);
		Field11.Add(new Class74(A_0, A_1, A_2));
	}

	// Token: 0x0600007A RID: 122 RVA: 0x00004534 File Offset: 0x00002734
	
	private static void RegisterRewardEntry(Class69 A_0, ShootingAlmanacCategory A_1, Quality A_2, float A_3, bool A_4)
	{
		ArgumentNullException.ThrowIfNull(A_0, "definition");
		ArgumentNullException.ThrowIfNull(A_0.Prop4, "definition.OnGet");
		if (A_0.Prop5 <= 0)
		{
			throw new ArgumentOutOfRangeException("definition", "MaxCount must be positive.");
		}
		ValidateProbability(A_3);
		RegisterAlmanacEntry(new Class71(A_0.Prop1, A_1, A_0.Prop2, A_0.Prop3, A_0.Prop6, A_2, PlantType.Nothing, "", 0));
		Field9.Add(new QualitativeChangeData(A_0, A_2, A_3, A_4));
	}

	// Token: 0x0600007B RID: 123 RVA: 0x000045C4 File Offset: 0x000027C4
	
	private static void ValidateProbability(float A_0)
	{
		if (!float.IsFinite(A_0) || A_0 < 0f || A_0 > 1f)
		{
			throw new ArgumentOutOfRangeException("probability");
		}
	}

	// Token: 0x0600007C RID: 124 RVA: 0x000045FC File Offset: 0x000027FC
	
	private static void ValidateAdvBuff(TacticData A_0)
	{
		ArgumentNullException.ThrowIfNull(A_0, "definition");
		ArgumentNullException.ThrowIfNull(A_0.Prop4, "definition.Create");
		if ((int)A_0.Prop1 < 0 || Enum.IsDefined(A_0.Prop1) || Field12.Contains(A_0.Prop1))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 1);
			defaultInterpolatedStringHandler.AppendLiteral("Invalid or duplicate custom AdvBuff ID: ");
			defaultInterpolatedStringHandler.AppendFormatted(A_0.Prop1);
			defaultInterpolatedStringHandler.AppendLiteral(".");
			throw new ArgumentException(defaultInterpolatedStringHandler.ToStringAndClear(), "definition");
		}
	}

	// Token: 0x0600007D RID: 125 RVA: 0x00004698 File Offset: 0x00002898
	
	private static void ValidateAlmanacEntry(Class71 A_0)
	{
		if (string.IsNullOrWhiteSpace(A_0.Prop1) || Field8.ContainsKey(A_0.Prop1) || string.IsNullOrWhiteSpace(A_0.Prop3))
		{
			throw new ArgumentException("A RogueShooting entry needs a unique ID and a title: " + A_0.Prop1 + ".");
		}
	}

	// Token: 0x0600007E RID: 126 RVA: 0x000046F4 File Offset: 0x000028F4
	private static void RegisterAlmanacEntry(Class71 A_0)
	{
		ValidateAlmanacEntry(A_0);
		Field8.Add(A_0.Prop1, A_0);
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00004718 File Offset: 0x00002918
	
	public static void RegisterRoute(params PlantType[] A_0)
	{
        Class84 @class = new Class84();
		@class.Field0 = A_0;
		if (@class.Field0.Length < 2 || @class.Field0.Distinct().Count() != @class.Field0.Length)
		{
			throw new ArgumentException("A RogueShooting route requires at least two distinct plants and cannot contain cycles.", "route");
		}
		if (!Field2.Any(new Func<PlantType[], bool>(@class.RouteMatches)))
		{
			Field2.Add((PlantType[])@class.Field0.Clone());
		}
	}

	// Token: 0x06000080 RID: 128 RVA: 0x000047A8 File Offset: 0x000029A8
	public static void RegisterEvolution(PlantType A_0, PlantType A_1, PlantType A_2)
	{
		Field3.Add(new Class67(A_0, A_1, A_2));
	}

	// Token: 0x06000081 RID: 129 RVA: 0x000047C8 File Offset: 0x000029C8
	
	public static void RegisterZombieRoute(RandomZombieType A_0, string A_1, ZombieType A_2, Func<int, int, IEnumerable<ZombieType>> A_3, string A_4 = "")
	{
		if (A_0 < RandomZombieType.Default || Enum.IsDefined(A_0))
		{
			throw new ArgumentException("Use a non-negative ID outside the built-in zombie routes.", "route");
		}
		if (string.IsNullOrWhiteSpace(A_1))
		{
			throw new ArgumentException("A zombie route needs a display name.", "name");
		}
		if (A_2 == ZombieType.Nothing)
		{
			throw new ArgumentException("A zombie route needs a preview zombie.", "preview");
		}
		ArgumentNullException.ThrowIfNull(A_3, "getPool");
		Field6.Add(A_0, new Class68(A_1, A_2, A_4, A_3));
	}

	// Token: 0x06000082 RID: 130 RVA: 0x0000484C File Offset: 0x00002A4C
	
	public static void RegisterNativeBuffsGetter<T>() where T : BaseConfig
	{
		MethodInfo methodInfo = AccessTools.PropertyGetter(typeof(T), "Buffs");
		if (methodInfo == null || methodInfo.IsAbstract)
		{
			throw new ArgumentException("A concrete Buffs getter is required for " + typeof(T).FullName + ".");
		}
		Field4.Add(methodInfo);
	}

	// Token: 0x06000083 RID: 131 RVA: 0x000048B8 File Offset: 0x00002AB8
	
	public static void ApplyPatches(Harmony A_0)
	{
		if (Field0.Count != 0 || Field1.Count != 0 || Field2.Count != 0 || Field3.Count != 0 || Field4.Count != 0)
		{
			HarmonyMethod harmonyMethod = new HarmonyMethod(typeof(RogueShootingRegistration), "AfterGetNativeBuffs", null);
			foreach (MethodInfo methodInfo in Field4)
			{
				A_0.Patch(methodInfo, null, harmonyMethod, null, null, null);
			}
			A_0.CreateClassProcessor(typeof(Patches)).Patch();
		}
		if (Field6.Count != 0)
		{
			A_0.CreateClassProcessor(typeof(ZombieRoutePatches)).Patch();
		}
		if (Field8.Count != 0)
		{
			InitializeRegisteredBuffs();
			A_0.CreateClassProcessor(typeof(RewardPatches)).Patch();
		}
	}

	// Token: 0x06000084 RID: 132 RVA: 0x000049D0 File Offset: 0x00002BD0
	
	private static void InitializeRegisteredBuffs()
	{
		if (Field12.Count != 0)
		{
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore.GetNativeClassPointer(typeof(TravelMgr)));
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore.GetNativeClassPointer(typeof(TravelDictionary)));
			if (Field10.Count != 0)
			{
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore.GetNativeClassPointer(typeof(ShootingGroupBuff)));
			}
			Il2CppSystem.Collections.Generic.Dictionary<AdvBuff, BaseBuff<AdvBuff>> advBuffData = TravelMgr.AdvBuffData;
			Il2CppSystem.Collections.Generic.Dictionary<AdvBuff, string> advancedBuffsText = TravelDictionary.advancedBuffsText;
			Il2CppSystem.Collections.Generic.HashSet<AdvBuff> curseBuffs = TravelDictionary.CurseBuffs;
			foreach (AdvBuff advBuff in Field12)
			{
				if (advBuffData.ContainsKey(advBuff) || advancedBuffsText.ContainsKey(advBuff) || curseBuffs.Contains(advBuff))
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 1);
					defaultInterpolatedStringHandler.AppendLiteral("AdvBuff ID ");
					defaultInterpolatedStringHandler.AppendFormatted(advBuff);
					defaultInterpolatedStringHandler.AppendLiteral(" is already registered in the game.");
					throw new InvalidOperationException(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
			foreach (string text in Field10.Keys)
			{
				if (ShootingGroupBuff.NameToBuffs.ContainsKey(text) || ShootingGroupBuff.BaseWeights.ContainsKey(text) || ShootingGroupBuff.Weights.ContainsKey(text))
				{
					throw new InvalidOperationException("Tactic group " + text + " is already registered in the game.");
				}
			}
			(TacticData Definition, BaseBuff<AdvBuff> Buff)[] array = Field10.Values.SelectMany(new Func<Class73, IEnumerable<TacticData>>(Class82.Field0.GetTacticBuffs)).Select(new Func<TacticData, (TacticData Definition, BaseBuff<AdvBuff> Buff)>(Class82.Field0.CreateTacticBuff)).ToArray();
			(TacticData Definition, BaseBuff<AdvBuff> Buff)[] array2 = Field11.Select(new Func<Class74, (TacticData Definition, BaseBuff<AdvBuff> Buff)>(Class82.Field0.CreateTrialBuff)).ToArray();
			foreach ((TacticData Definition, BaseBuff<AdvBuff> Buff) valueTuple in array.Concat(array2))
			{
                TacticData item = valueTuple.Definition;
				BaseBuff<AdvBuff> item2 = valueTuple.Buff;
				advBuffData.Add(item.Prop1, item2);
				advancedBuffsText.Add(item.Prop1, item.Prop2 + "：" + item.Prop3);
			}
			(TacticData Definition, BaseBuff<AdvBuff> Buff)[] array3 = array2;
			for (int i = 0; i < array3.Length; i++)
			{
                TacticData item3 = array3[i].Definition;
				curseBuffs.Add(item3.Prop1);
			}
			foreach (Class73 @class in Field10.Values)
			{
				ShootingGroupBuff.NameToBuffs.Add(@class.Prop1, new Il2CppStructArray<AdvBuff>(@class.Prop4.Select(new Func<TacticData, AdvBuff>(Class82.Field0.GetTrialAdvBuffId)).ToArray()));
				ShootingGroupBuff.BaseWeights.Add(@class.Prop1, @class.Prop2);
				ShootingGroupBuff.Weights.Add(@class.Prop1, @class.Prop2);
				if (!@class.Prop3)
				{
					ShootingGroupBuff.endlessDisabledGroups.Add(@class.Prop1);
				}
			}
		}
	}

	// Token: 0x06000085 RID: 133 RVA: 0x00004D90 File Offset: 0x00002F90
	
	private static BaseBuff<AdvBuff> CreateAdvBuff(TacticData A_0, bool A_1)
	{
		BaseBuff<AdvBuff> baseBuff = A_0.Prop4();
		if (baseBuff == null || baseBuff.BuffType != A_0.Prop1 || baseBuff.TryCast<BaseCurse>() != null != A_1)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 1);
			defaultInterpolatedStringHandler.AppendLiteral("The factory for AdvBuff ");
			defaultInterpolatedStringHandler.AppendFormatted(A_0.Prop1);
			defaultInterpolatedStringHandler.AppendLiteral(" must create a matching ");
			throw new InvalidOperationException(defaultInterpolatedStringHandler.ToStringAndClear() + (A_1 ? "BaseCurse." : "tactic buff."));
		}
		return baseBuff;
	}

	// Token: 0x06000086 RID: 134 RVA: 0x00004E28 File Offset: 0x00003028
	private static bool RollProbability(float A_0, float A_1)
	{
		float num = A_0 * A_1;
		return num >= 1f || (num > 0f && UnityEngine.Random.value < num);
	}

	// Token: 0x06000087 RID: 135 RVA: 0x00004E58 File Offset: 0x00003058
	public static Il2CppSystem.Collections.Generic.List<BaseBuff> GetNativeBuffs(PlantType A_0)
	{
		Il2CppSystem.Collections.Generic.List<BaseBuff> list = new Il2CppSystem.Collections.Generic.List<BaseBuff>();
        Class65 @class;
		if (Field0.TryGetValue(A_0, out @class) && @class.Prop5)
		{
			list.Add(new DamageBuff(A_0));
			list.Add(new SpeedBuff(A_0));
		}
		AddRegisteredBuffs(A_0, list);
		return list;
	}

	// Token: 0x06000088 RID: 136 RVA: 0x00002053 File Offset: 0x00000253
	private static void AfterGetNativeBuffs(BaseConfig __instance, Il2CppSystem.Collections.Generic.List<BaseBuff> __result)
	{
		AddRegisteredBuffs(__instance.PlantType, __result);
	}

	// Token: 0x06000089 RID: 137 RVA: 0x00004EA8 File Offset: 0x000030A8
	private static void AddRegisteredBuffs(PlantType A_0, Il2CppSystem.Collections.Generic.List<BaseBuff> A_1)
	{
        HashSet<PlantType> hashSet = new HashSet<PlantType>(GetRelatedPlants(A_0));
		for (int i = 0; i < A_1.Count; i++)
		{
			UpgradeBuff upgradeBuff = A_1[i].TryCast<UpgradeBuff>();
			if (upgradeBuff != null)
			{
				foreach (Class67 @class in Field3)
				{
					if (@class.Prop1 == A_0 && @class.Prop2 == upgradeBuff.targetType)
					{
						upgradeBuff = new UpgradeBuff(A_0, @class.Prop3);
						A_1[i] = upgradeBuff;
						break;
					}
				}
				hashSet.Remove(upgradeBuff.targetType);
			}
		}
		foreach (PlantType plantType in hashSet)
		{
			A_1.Add(new UpgradeBuff(A_0, plantType));
		}
		foreach (Class66 class2 in Field1)
		{
			if (class2.Prop1.Prop2 == A_0)
			{
				A_1.Add(class2.Prop2(class2.Prop1));
			}
		}
	}

	// Token: 0x0600008A RID: 138 RVA: 0x00005020 File Offset: 0x00003220
	private static IEnumerable<PlantType> GetRelatedPlants(PlantType A_0)
	{
        HashSet<PlantType> relatedPlants = new HashSet<PlantType>();
		foreach (PlantType[] route in Field2)
		{
			if (System.Array.IndexOf(route, A_0) >= 0)
			{
				foreach (PlantType plantType in route)
				{
					if (plantType != A_0)
					{
						relatedPlants.Add(plantType);
					}
				}
			}
		}
		foreach (Class67 evolution in Field3)
		{
			if (evolution.Prop1 == A_0)
			{
				relatedPlants.Add(evolution.Prop2);
			}
			if (evolution.Prop2 == A_0)
			{
				relatedPlants.Add(evolution.Prop3);
			}
		}
		return relatedPlants;
	}

	// Token: 0x0600008B RID: 139 RVA: 0x0000503C File Offset: 0x0000323C
	private static Il2CppSystem.Collections.Generic.Dictionary<PlantType, BaseConfig> GetConfigs()
	{
		Il2CppSystem.Collections.Generic.Dictionary<PlantType, BaseConfig> configs = Config.configs;
		Il2CppSystem.Collections.Generic.Dictionary<PlantType, BaseConfig> dictionary;
		if (configs == null)
		{
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore.GetNativeClassPointer(typeof(Config)));
			dictionary = Config.configs;
		}
		else
		{
			dictionary = configs;
		}
		return dictionary;
	}

	// Token: 0x0600008C RID: 140 RVA: 0x00005074 File Offset: 0x00003274
	private static bool ContainsRoute(Il2CppSystem.Collections.Generic.List<Il2CppSystem.Collections.Generic.List<PlantType>> A_0, PlantType[] A_1)
	{
		Il2CppSystem.Collections.Generic.List<Il2CppSystem.Collections.Generic.List<PlantType>>.Enumerator enumerator = A_0.GetEnumerator();
		while (enumerator.MoveNext())
		{
            Class85 @class = new Class85();
			@class.Field0 = enumerator.Current;
			bool flag;
			if (@class.Field0.Count == A_1.Length)
			{
				flag = A_1.Select(new Func<PlantType, int, bool>(@class.RouteElementMatches)).All(new Func<bool, bool>(Class82.Field0.Identity));
			}
			else
			{
				flag = false;
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600008D RID: 141 RVA: 0x000050F8 File Offset: 0x000032F8
	private static void ApplyRouteEvolutions(Il2CppSystem.Collections.Generic.List<PlantType> A_0)
	{
		int num = A_0.Count - 1;
		if (num >= 1)
		{
			foreach (Class67 @class in Field3)
			{
				if (A_0[num - 1] == @class.Prop1 && A_0[num] == @class.Prop2)
				{
					string text = GetRouteId(A_0);
					A_0[num] = @class.Prop3;
					Field5.Add((text, GetRouteId(A_0)));
					break;
				}
			}
		}
	}

	// Token: 0x0600008E RID: 142 RVA: 0x000051B0 File Offset: 0x000033B0
	private static string GetRouteId(Il2CppSystem.Collections.Generic.List<PlantType> A_0)
	{
		return ShootingAlmanacUnlocks.RouteId(A_0.Cast<Il2CppSystem.Collections.Generic.IEnumerable<PlantType>>());
	}

	// Token: 0x0600008F RID: 143 RVA: 0x000051C8 File Offset: 0x000033C8
	private static void UnlockEvolvedRoutes(ShootingAlmanacUnlocks A_0)
	{
		RogueShootingData data = A_0.data;
		Il2CppSystem.Collections.Generic.List<string> list = ((data != null) ? data.unlockedRoutes : null);
		if (list != null)
		{
			foreach ((string OldId, string NewId) valueTuple in Field5)
			{
				string item = valueTuple.OldId;
				string item2 = valueTuple.NewId;
				if (list.Contains(item) && !list.Contains(item2))
				{
					list.Add(item2);
				}
			}
		}
	}

	// Token: 0x06000090 RID: 144 RVA: 0x0000525C File Offset: 0x0000345C
	private static Il2CppSystem.Collections.Generic.List<T> CopyReadOnlyList<T>(Il2CppSystem.Collections.Generic.IReadOnlyList<T> A_0)
	{
		int count = A_0.Cast<Il2CppSystem.Collections.Generic.IReadOnlyCollection<T>>().Count;
		Il2CppSystem.Collections.Generic.List<T> list = new Il2CppSystem.Collections.Generic.List<T>(count);
		for (int i = 0; i < count; i++)
		{
			list.Add(A_0[i]);
		}
		return list;
	}

	// Token: 0x06000091 RID: 145 RVA: 0x0000529C File Offset: 0x0000349C
	private static void AddRegisteredAlmanacBuffs(PlantType A_0, Il2CppSystem.Collections.Generic.List<ShootingAlmanacBuff> A_1)
	{
		foreach (Class66 @class in Field1)
		{
            Class64 class2 = @class.Prop1;
			if (class2.Prop2 == A_0)
			{
				A_1.Add(new ShootingAlmanacBuff(class2.Prop1, A_0, class2.Prop3, class2.Prop4, class2.Prop5, class2.Prop6, class2.Prop12, false));
			}
		}
	}

	// Token: 0x04000030 RID: 48
	private static readonly Dictionary<PlantType, Class65> Field0 = new Dictionary<PlantType, Class65>();

	// Token: 0x04000031 RID: 49
	private static readonly List<Class66> Field1 = new List<Class66>();

	// Token: 0x04000032 RID: 50
	private static readonly List<PlantType[]> Field2 = new List<PlantType[]>();

	// Token: 0x04000033 RID: 51
	private static readonly List<Class67> Field3 = new List<Class67>();

	// Token: 0x04000034 RID: 52
	private static readonly HashSet<MethodInfo> Field4 = new HashSet<MethodInfo>();

	// Token: 0x04000035 RID: 53
	private static readonly HashSet<(string OldId, string NewId)> Field5 = new HashSet<(string OldId, string NewId)>();

	// Token: 0x04000036 RID: 54
	private static readonly Dictionary<RandomZombieType, Class68> Field6 = new Dictionary<RandomZombieType, Class68>();

	// Token: 0x04000037 RID: 55
	private static readonly HashSet<PlantType> Field7 = new HashSet<PlantType>();

	// Token: 0x04000038 RID: 56
	private static readonly Dictionary<string, Class71> Field8 = new Dictionary<string, Class71>(StringComparer.Ordinal);

	// Token: 0x04000039 RID: 57
	private static readonly List<QualitativeChangeData> Field9 = new List<QualitativeChangeData>();

	// Token: 0x0400003A RID: 58
	private static readonly Dictionary<string, Class73> Field10 = new Dictionary<string, Class73>(StringComparer.Ordinal);

	// Token: 0x0400003B RID: 59
	private static readonly List<Class74> Field11 = new List<Class74>();

	// Token: 0x0400003C RID: 60
	private static readonly HashSet<AdvBuff> Field12 = new HashSet<AdvBuff>();

	// Token: 0x0200001C RID: 28
	internal sealed class Class64 : IEquatable<Class64>
	{
		// Token: 0x06000093 RID: 147 RVA: 0x000053C8 File Offset: 0x000035C8
		public Class64(string A_1, PlantType A_2, string A_3, string A_4, Quality A_5, int A_6, float A_7, float A_8 = 0f, float A_9 = 0f, float A_10 = 0f, PlantType A_11 = PlantType.Nothing, string A_12 = "", Action<Plant> A_13 = null, Func<ShootingManager, bool> A_14 = null)
		{
			this.Prop1 = A_1;
			this.Prop2 = A_2;
			this.Prop3 = A_3;
			this.Prop4 = A_4;
			this.Prop5 = A_5;
			this.Prop6 = A_6;
			this.Prop7 = A_7;
			this.Prop8 = A_8;
			this.Prop9 = A_9;
			this.Prop10 = A_10;
			this.Prop11 = A_11;
			this.Prop12 = A_12;
			this.Prop13 = A_13;
			this.Prop14 = A_14;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000094 RID: 148 RVA: 0x0000544C File Offset: 0x0000364C
		private Type Prop0
		{
			get
			{
				return typeof(Class64);
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00005464 File Offset: 0x00003664
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00005478 File Offset: 0x00003678
		public string Prop1 { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000097 RID: 151 RVA: 0x0000548C File Offset: 0x0000368C
		// (set) Token: 0x06000098 RID: 152 RVA: 0x000054A0 File Offset: 0x000036A0
		public PlantType Prop2 { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000099 RID: 153 RVA: 0x000054B4 File Offset: 0x000036B4
		// (set) Token: 0x0600009A RID: 154 RVA: 0x000054C8 File Offset: 0x000036C8
		public string Prop3 { get; set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600009B RID: 155 RVA: 0x000054DC File Offset: 0x000036DC
		// (set) Token: 0x0600009C RID: 156 RVA: 0x000054F0 File Offset: 0x000036F0
		public string Prop4 { get; set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00005504 File Offset: 0x00003704
		// (set) Token: 0x0600009E RID: 158 RVA: 0x00005518 File Offset: 0x00003718
		public Quality Prop5 { get; set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600009F RID: 159 RVA: 0x0000552C File Offset: 0x0000372C
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x00005540 File Offset: 0x00003740
		public int Prop6 { get; set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00005554 File Offset: 0x00003754
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x00005568 File Offset: 0x00003768
		public float Prop7 { get; set; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x0000557C File Offset: 0x0000377C
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00005590 File Offset: 0x00003790
		public float Prop8 { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x000055A4 File Offset: 0x000037A4
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x000055B8 File Offset: 0x000037B8
		public float Prop9 { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x000055CC File Offset: 0x000037CC
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x000055E0 File Offset: 0x000037E0
		public float Prop10 { get; set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x000055F4 File Offset: 0x000037F4
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00005608 File Offset: 0x00003808
		public PlantType Prop11 { get; set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000AB RID: 171 RVA: 0x0000561C File Offset: 0x0000381C
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00005630 File Offset: 0x00003830
		public string Prop12 { get; set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00005644 File Offset: 0x00003844
		// (set) Token: 0x060000AE RID: 174 RVA: 0x00005658 File Offset: 0x00003858
		public Action<Plant> Prop13 { get; set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000AF RID: 175 RVA: 0x0000566C File Offset: 0x0000386C
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x00005680 File Offset: 0x00003880
		public Func<ShootingManager, bool> Prop14 { get; set; }

		// Token: 0x060000B1 RID: 177 RVA: 0x00005694 File Offset: 0x00003894
		public bool CanAppear(ShootingManager A_1)
		{
			return (this.Prop11 == PlantType.Nothing || (A_1 != null && A_1.CurrentPlants.Contains(this.Prop11))) && (this.Prop14 == null || (A_1 != null && this.Prop14(A_1)));
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x000056EC File Offset: 0x000038EC
		public void Apply(Plant A_1)
		{
			if (!(A_1 == null))
			{
				if (this.Prop8 != 0f)
				{
					float num;
					A_1.damageAdder.TryGetValue(PlantDamageAdder.Shooting, out num);
					A_1.damageAdder[PlantDamageAdder.Shooting] = num + this.Prop8;
					A_1.AdjustDamage();
				}
				if (this.Prop9 != 0f)
				{
					A_1.ModifyHealth(PlantHealthAdder.Shooting, this.Prop9, true);
				}
				if (this.Prop10 != 0f)
				{
					A_1.AddSpeed(this.Prop10);
				}
				Action<Plant> action = this.Prop13;
				if (action != null)
				{
					action(A_1);
				}
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00005794 File Offset: 0x00003994
		
		
		
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BuffDefinition");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000057E4 File Offset: 0x000039E4
		
		
		
		private bool PrintMembers(StringBuilder A_1)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			A_1.Append("Id = ");
			A_1.Append(this.Prop1);
			A_1.Append(", Owner = ");
			A_1.Append(this.Prop2.ToString());
			A_1.Append(", Title = ");
			A_1.Append(this.Prop3);
			A_1.Append(", Description = ");
			A_1.Append(this.Prop4);
			A_1.Append(", Quality = ");
			A_1.Append(this.Prop5.ToString());
			A_1.Append(", MaxCount = ");
			A_1.Append(this.Prop6.ToString());
			A_1.Append(", Weight = ");
			A_1.Append(this.Prop7.ToString());
			A_1.Append(", Damage = ");
			A_1.Append(this.Prop8.ToString());
			A_1.Append(", Health = ");
			A_1.Append(this.Prop9.ToString());
			A_1.Append(", Speed = ");
			A_1.Append(this.Prop10.ToString());
			A_1.Append(", Partner = ");
			A_1.Append(this.Prop11.ToString());
			A_1.Append(", Condition = ");
			A_1.Append(this.Prop12);
			A_1.Append(", Effect = ");
			A_1.Append(this.Prop13);
			A_1.Append(", Requirement = ");
			A_1.Append(this.Prop14);
			return true;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000059D4 File Offset: 0x00003BD4
		
		
		public static bool operator !=(Class64 left, Class64 right)
		{
			return !(left == right);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000059EC File Offset: 0x00003BEC
		
		
		public static bool operator ==(Class64 left, Class64 right)
		{
			return left is null ? right is null : left.Equals(right);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00005A10 File Offset: 0x00003C10
		
		public override int GetHashCode()
		{
			return (((((((((((((System.Collections.Generic.EqualityComparer<Type>.Default.GetHashCode(this.Prop0) * -1521134295 + System.Collections.Generic.EqualityComparer<string>.Default.GetHashCode(this.Field0)) * -1521134295 + System.Collections.Generic.EqualityComparer<PlantType>.Default.GetHashCode(this.Field1)) * -1521134295 + System.Collections.Generic.EqualityComparer<string>.Default.GetHashCode(this.Field2)) * -1521134295 + System.Collections.Generic.EqualityComparer<string>.Default.GetHashCode(this.Field3)) * -1521134295 + System.Collections.Generic.EqualityComparer<Quality>.Default.GetHashCode(this.Field4)) * -1521134295 + System.Collections.Generic.EqualityComparer<int>.Default.GetHashCode(this.Field5)) * -1521134295 + System.Collections.Generic.EqualityComparer<float>.Default.GetHashCode(this.Field6)) * -1521134295 + System.Collections.Generic.EqualityComparer<float>.Default.GetHashCode(this.Field7)) * -1521134295 + System.Collections.Generic.EqualityComparer<float>.Default.GetHashCode(this.Field8)) * -1521134295 + System.Collections.Generic.EqualityComparer<float>.Default.GetHashCode(this.Field9)) * -1521134295 + System.Collections.Generic.EqualityComparer<PlantType>.Default.GetHashCode(this.Field10)) * -1521134295 + System.Collections.Generic.EqualityComparer<string>.Default.GetHashCode(this.Field11)) * -1521134295 + System.Collections.Generic.EqualityComparer<Action<Plant>>.Default.GetHashCode(this.Field12)) * -1521134295 + System.Collections.Generic.EqualityComparer<Func<ShootingManager, bool>>.Default.GetHashCode(this.Field13);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00005B70 File Offset: 0x00003D70
		
		
		public override bool Equals(object A_1)
		{
			return this.Equals(A_1 as Class64);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00005B8C File Offset: 0x00003D8C
		
		
		public bool Equals(Class64 other)
		{
			return this == other || (other != null && this.Prop0 == other.Prop0 && System.Collections.Generic.EqualityComparer<string>.Default.Equals(this.Field0, other.Field0) && System.Collections.Generic.EqualityComparer<PlantType>.Default.Equals(this.Field1, other.Field1) && System.Collections.Generic.EqualityComparer<string>.Default.Equals(this.Field2, other.Field2) && System.Collections.Generic.EqualityComparer<string>.Default.Equals(this.Field3, other.Field3) && System.Collections.Generic.EqualityComparer<Quality>.Default.Equals(this.Field4, other.Field4) && System.Collections.Generic.EqualityComparer<int>.Default.Equals(this.Field5, other.Field5) && System.Collections.Generic.EqualityComparer<float>.Default.Equals(this.Field6, other.Field6) && System.Collections.Generic.EqualityComparer<float>.Default.Equals(this.Field7, other.Field7) && System.Collections.Generic.EqualityComparer<float>.Default.Equals(this.Field8, other.Field8) && System.Collections.Generic.EqualityComparer<float>.Default.Equals(this.Field9, other.Field9) && System.Collections.Generic.EqualityComparer<PlantType>.Default.Equals(this.Field10, other.Field10) && System.Collections.Generic.EqualityComparer<string>.Default.Equals(this.Field11, other.Field11) && System.Collections.Generic.EqualityComparer<Action<Plant>>.Default.Equals(this.Field12, other.Field12) && System.Collections.Generic.EqualityComparer<Func<ShootingManager, bool>>.Default.Equals(this.Field13, other.Field13));
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00005D28 File Offset: 0x00003F28
		
		
		public Class64 Clone()
		{
			return new Class64(this);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00005D3C File Offset: 0x00003F3C
		
		private Class64(Class64 A_1)
		{
			this.Prop1 = A_1.Field0;
			this.Prop2 = A_1.Field1;
			this.Prop3 = A_1.Field2;
			this.Prop4 = A_1.Field3;
			this.Prop5 = A_1.Field4;
			this.Prop6 = A_1.Field5;
			this.Prop7 = A_1.Field6;
			this.Prop8 = A_1.Field7;
			this.Prop9 = A_1.Field8;
			this.Prop10 = A_1.Field9;
			this.Prop11 = A_1.Field10;
			this.Prop12 = A_1.Field11;
			this.Prop13 = A_1.Field12;
			this.Prop14 = A_1.Field13;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00005DFC File Offset: 0x00003FFC
		
		public void Deconstruct(out string A_1, out PlantType A_2, out string A_3, out string A_4, out Quality A_5, out int A_6, out float A_7, out float A_8, out float A_9, out float A_10, out PlantType A_11, out string A_12, out Action<Plant> A_13, out Func<ShootingManager, bool> A_14)
		{
			A_1 = this.Prop1;
			A_2 = this.Prop2;
			A_3 = this.Prop3;
			A_4 = this.Prop4;
			A_5 = this.Prop5;
			A_6 = this.Prop6;
			A_7 = this.Prop7;
			A_8 = this.Prop8;
			A_9 = this.Prop9;
			A_10 = this.Prop10;
			A_11 = this.Prop11;
			A_12 = this.Prop12;
			A_13 = this.Prop13;
			A_14 = this.Prop14;
		}

		// Token: 0x0400003D RID: 61
		
		
		private readonly string Field0;

		// Token: 0x0400003E RID: 62
		
		
		private readonly PlantType Field1;

		// Token: 0x0400003F RID: 63
		
		
		private readonly string Field2;

		// Token: 0x04000040 RID: 64
		
		
		private readonly string Field3;

		// Token: 0x04000041 RID: 65
		
		
		private readonly Quality Field4;

		// Token: 0x04000042 RID: 66
		
		
		private readonly int Field5;

		// Token: 0x04000043 RID: 67
		
		
		private readonly float Field6;

		// Token: 0x04000044 RID: 68
		
		
		private readonly float Field7;

		// Token: 0x04000045 RID: 69
		
		
		private readonly float Field8;

		// Token: 0x04000046 RID: 70
		
		
		private readonly float Field9;

		// Token: 0x04000047 RID: 71
		
		
		private readonly PlantType Field10;

		// Token: 0x04000048 RID: 72
		
		
		private readonly string Field11;

		// Token: 0x04000049 RID: 73
		
		
		private readonly Action<Plant> Field12;

		// Token: 0x0400004A RID: 74
		
		
		private readonly Func<ShootingManager, bool> Field13;
	}

	// Token: 0x0200001D RID: 29
	private sealed class Class65 : IEquatable<Class65>
	{
		// Token: 0x060000BD RID: 189 RVA: 0x00005E84 File Offset: 0x00004084
		public Class65(string A_1, string A_2, string A_3, Func<BaseConfig> A_4, bool A_5) : base()
		{
			this.Prop1 = A_1;
			this.Prop2 = A_2;
			this.Prop3 = A_3;
			this.Prop4 = A_4;
			this.Prop5 = A_5;
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00005EBC File Offset: 0x000040BC
		
		
		private Type Prop0
		{
			
			
			get
			{
				return typeof(Class65);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00005ED4 File Offset: 0x000040D4
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00005EE8 File Offset: 0x000040E8
		public string Prop1 { get; set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00005EFC File Offset: 0x000040FC
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00005F10 File Offset: 0x00004110
		public string Prop2 { get; set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00005F24 File Offset: 0x00004124
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00005F38 File Offset: 0x00004138
		public string Prop3 { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00005F4C File Offset: 0x0000414C
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00005F60 File Offset: 0x00004160
		public Func<BaseConfig> Prop4 { get; set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00005F74 File Offset: 0x00004174
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x00005F88 File Offset: 0x00004188
		public bool Prop5 { get; set; }

		// Token: 0x060000C9 RID: 201 RVA: 0x00005F9C File Offset: 0x0000419C
		
		
		
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("PlantConfig");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00005FEC File Offset: 0x000041EC
		
		
		
		private bool PrintMembers(StringBuilder A_1)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			A_1.Append("Id = ");
			A_1.Append(this.Prop1);
			A_1.Append(", Name = ");
			A_1.Append(this.Prop2);
			A_1.Append(", Role = ");
			A_1.Append(this.Prop3);
			A_1.Append(", Create = ");
			A_1.Append(this.Prop4);
			A_1.Append(", IncludeStatBuffs = ");
			A_1.Append(this.Prop5.ToString());
			return true;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00006090 File Offset: 0x00004290
		
		
		public static bool operator !=(Class65 left, Class65 right)
		{
			return !(left == right);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000060A8 File Offset: 0x000042A8
		
		
		public static bool operator ==(Class65 left, Class65 right)
		{
			return left is null ? right is null : left.Equals(right);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000060CC File Offset: 0x000042CC
		
		public override int GetHashCode()
		{
			return ((((System.Collections.Generic.EqualityComparer<Type>.Default.GetHashCode(this.Prop0) * -1521134295 + System.Collections.Generic.EqualityComparer<string>.Default.GetHashCode(this.Field0)) * -1521134295 + System.Collections.Generic.EqualityComparer<string>.Default.GetHashCode(this.Field1)) * -1521134295 + System.Collections.Generic.EqualityComparer<string>.Default.GetHashCode(this.Field2)) * -1521134295 + System.Collections.Generic.EqualityComparer<Func<BaseConfig>>.Default.GetHashCode(this.Field3)) * -1521134295 + System.Collections.Generic.EqualityComparer<bool>.Default.GetHashCode(this.Field4);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000615C File Offset: 0x0000435C
		
		
		public override bool Equals(object A_1)
		{
			return this.Equals(A_1 as Class65);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00006178 File Offset: 0x00004378
		
		
		public bool Equals(Class65 other)
		{
			return this == other || (other != null && this.Prop0 == other.Prop0 && System.Collections.Generic.EqualityComparer<string>.Default.Equals(this.Field0, other.Field0) && System.Collections.Generic.EqualityComparer<string>.Default.Equals(this.Field1, other.Field1) && System.Collections.Generic.EqualityComparer<string>.Default.Equals(this.Field2, other.Field2) && System.Collections.Generic.EqualityComparer<Func<BaseConfig>>.Default.Equals(this.Field3, other.Field3) && System.Collections.Generic.EqualityComparer<bool>.Default.Equals(this.Field4, other.Field4));
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00006224 File Offset: 0x00004424
		
		
		public Class65 Clone()
		{
			return new Class65(this);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00006238 File Offset: 0x00004438
		
		private Class65(Class65 A_1)
		{
			this.Prop1 = A_1.Field0;
			this.Prop2 = A_1.Field1;
			this.Prop3 = A_1.Field2;
			this.Prop4 = A_1.Field3;
			this.Prop5 = A_1.Field4;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000628C File Offset: 0x0000448C
		
		public void Deconstruct(out string A_1, out string A_2, out string A_3, out Func<BaseConfig> A_4, out bool A_5)
		{
			A_1 = this.Prop1;
			A_2 = this.Prop2;
			A_3 = this.Prop3;
			A_4 = this.Prop4;
			A_5 = this.Prop5;
		}

		// Token: 0x0400004B RID: 75
		
		
		private readonly string Field0;

		// Token: 0x0400004C RID: 76
		
		
		private readonly string Field1;

		// Token: 0x0400004D RID: 77
		
		
		private readonly string Field2;

		// Token: 0x0400004E RID: 78
		
		
		private readonly Func<BaseConfig> Field3;

		// Token: 0x0400004F RID: 79
		
		
		private readonly bool Field4;
	}

	// Token: 0x0200001E RID: 30
	private sealed class Class66 : IEquatable<Class66>
	{
		// Token: 0x060000D3 RID: 211 RVA: 0x000062C4 File Offset: 0x000044C4
		public Class66(Class64 A_1, Func<Class64, BaseBuff> A_2) : base()
		{
			this.Prop1 = A_1;
			this.Prop2 = A_2;
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x000062E8 File Offset: 0x000044E8
		
		
		private Type Prop0
		{
			
			
			get
			{
				return typeof(Class66);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00006300 File Offset: 0x00004500
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00006314 File Offset: 0x00004514
		public Class64 Prop1 { get; set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00006328 File Offset: 0x00004528
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x0000633C File Offset: 0x0000453C
		public Func<Class64, BaseBuff> Prop2 { get; set; }

		// Token: 0x060000D9 RID: 217 RVA: 0x00006350 File Offset: 0x00004550
		
		
		
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("RegisteredBuff");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000063A0 File Offset: 0x000045A0
		
		
		
		private bool PrintMembers(StringBuilder A_1)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			A_1.Append("Definition = ");
			A_1.Append(this.Prop1);
			A_1.Append(", Create = ");
			A_1.Append(this.Prop2);
			return true;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x000063E8 File Offset: 0x000045E8
		
		
		public static bool operator !=(Class66 left, Class66 right)
		{
			return !(left == right);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00006400 File Offset: 0x00004600
		
		
		public static bool operator ==(Class66 left, Class66 right)
		{
			return left is null ? right is null : left.Equals(right);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00006424 File Offset: 0x00004624
		
		public override int GetHashCode()
		{
			return (System.Collections.Generic.EqualityComparer<Type>.Default.GetHashCode(this.Prop0) * -1521134295 + System.Collections.Generic.EqualityComparer<Class64>.Default.GetHashCode(this.Field0)) * -1521134295 + System.Collections.Generic.EqualityComparer<Func<Class64, BaseBuff>>.Default.GetHashCode(this.Field1);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00006470 File Offset: 0x00004670
		
		
		public override bool Equals(object A_1)
		{
			return this.Equals(A_1 as Class66);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000648C File Offset: 0x0000468C
		
		
		public bool Equals(Class66 other)
		{
			return this == other || (other != null && this.Prop0 == other.Prop0 && System.Collections.Generic.EqualityComparer<Class64>.Default.Equals(this.Field0, other.Field0) && System.Collections.Generic.EqualityComparer<Func<Class64, BaseBuff>>.Default.Equals(this.Field1, other.Field1));
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000064E8 File Offset: 0x000046E8
		
		
		public Class66 Clone()
		{
			return new Class66(this);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000064FC File Offset: 0x000046FC
		
		private Class66(Class66 A_1)
		{
			this.Prop1 = A_1.Field0;
			this.Prop2 = A_1.Field1;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00006528 File Offset: 0x00004728
		
		public void Deconstruct(out Class64 A_1, out Func<Class64, BaseBuff> A_2)
		{
			A_1 = this.Prop1;
			A_2 = this.Prop2;
		}

		// Token: 0x04000050 RID: 80
		
		
		private readonly Class64 Field0;

		// Token: 0x04000051 RID: 81
		
		
		private readonly Func<Class64, BaseBuff> Field1;
	}

	// Token: 0x0200001F RID: 31
	
	
	private sealed class Class67 : IEquatable<Class67>
	{
		// Token: 0x060000E3 RID: 227 RVA: 0x00006548 File Offset: 0x00004748
		public Class67(PlantType A_1, PlantType A_2, PlantType A_3) : base()
		{
			this.Prop1 = A_1;
			this.Prop2 = A_2;
			this.Prop3 = A_3;
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00006570 File Offset: 0x00004770
		
		private Type Prop0
		{
			
			get
			{
				return typeof(Class67);
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00006588 File Offset: 0x00004788
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x0000659C File Offset: 0x0000479C
		public PlantType Prop1 { get; set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x000065B0 File Offset: 0x000047B0
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x000065C4 File Offset: 0x000047C4
		public PlantType Prop2 { get; set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x000065D8 File Offset: 0x000047D8
		// (set) Token: 0x060000EA RID: 234 RVA: 0x000065EC File Offset: 0x000047EC
		public PlantType Prop3 { get; set; }

		// Token: 0x060000EB RID: 235 RVA: 0x00006600 File Offset: 0x00004800
		
		
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("TerminalReplacement");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00006650 File Offset: 0x00004850
		
		
		private bool PrintMembers(StringBuilder A_1)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			A_1.Append("Source = ");
			A_1.Append(this.Prop1.ToString());
			A_1.Append(", Previous = ");
			A_1.Append(this.Prop2.ToString());
			A_1.Append(", Target = ");
			A_1.Append(this.Prop3.ToString());
			return true;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000066DC File Offset: 0x000048DC
		
		
		public static bool operator !=(Class67 left, Class67 right)
		{
			return !(left == right);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000066F4 File Offset: 0x000048F4
		
		
		public static bool operator ==(Class67 left, Class67 right)
		{
			return left is null ? right is null : left.Equals(right);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00006718 File Offset: 0x00004918
		
		public override int GetHashCode()
		{
			return ((System.Collections.Generic.EqualityComparer<Type>.Default.GetHashCode(this.Prop0) * -1521134295 + System.Collections.Generic.EqualityComparer<PlantType>.Default.GetHashCode(this.Field0)) * -1521134295 + System.Collections.Generic.EqualityComparer<PlantType>.Default.GetHashCode(this.Field1)) * -1521134295 + System.Collections.Generic.EqualityComparer<PlantType>.Default.GetHashCode(this.Field2);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000677C File Offset: 0x0000497C
		
		
		public override bool Equals(object A_1)
		{
			return this.Equals(A_1 as Class67);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00006798 File Offset: 0x00004998
		
		
		public bool Equals(Class67 other)
		{
			return this == other || (other != null && this.Prop0 == other.Prop0 && System.Collections.Generic.EqualityComparer<PlantType>.Default.Equals(this.Field0, other.Field0) && System.Collections.Generic.EqualityComparer<PlantType>.Default.Equals(this.Field1, other.Field1) && System.Collections.Generic.EqualityComparer<PlantType>.Default.Equals(this.Field2, other.Field2));
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000680C File Offset: 0x00004A0C
		
		public Class67 Clone()
		{
			return new Class67(this);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00006820 File Offset: 0x00004A20
		
		private Class67(Class67 A_1)
		{
			this.Prop1 = A_1.Field0;
			this.Prop2 = A_1.Field1;
			this.Prop3 = A_1.Field2;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0000685C File Offset: 0x00004A5C
		
		public void Deconstruct(out PlantType A_1, out PlantType A_2, out PlantType A_3)
		{
			A_1 = this.Prop1;
			A_2 = this.Prop2;
			A_3 = this.Prop3;
		}

		// Token: 0x04000052 RID: 82
		
		
		private readonly PlantType Field0;

		// Token: 0x04000053 RID: 83
		
		
		private readonly PlantType Field1;

		// Token: 0x04000054 RID: 84
		
		
		private readonly PlantType Field2;
	}

	// Token: 0x02000020 RID: 32
	private sealed class Class68 : IEquatable<Class68>
	{
		// Token: 0x060000F5 RID: 245 RVA: 0x00006884 File Offset: 0x00004A84
		public Class68(string A_1, ZombieType A_2, string A_3, Func<int, int, IEnumerable<ZombieType>> A_4) : base()
		{
			this.Prop1 = A_1;
			this.Prop2 = A_2;
			this.Prop3 = A_3;
			this.Prop4 = A_4;
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x000068B8 File Offset: 0x00004AB8
		
		
		private Type Prop0
		{
			
			
			get
			{
				return typeof(Class68);
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x000068D0 File Offset: 0x00004AD0
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x000068E4 File Offset: 0x00004AE4
		public string Prop1 { get; set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000068F8 File Offset: 0x00004AF8
		// (set) Token: 0x060000FA RID: 250 RVA: 0x0000690C File Offset: 0x00004B0C
		public ZombieType Prop2 { get; set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00006920 File Offset: 0x00004B20
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00006934 File Offset: 0x00004B34
		public string Prop3 { get; set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00006948 File Offset: 0x00004B48
		// (set) Token: 0x060000FE RID: 254 RVA: 0x0000695C File Offset: 0x00004B5C
		public Func<int, int, IEnumerable<ZombieType>> Prop4 { get; set; }

		// Token: 0x060000FF RID: 255 RVA: 0x00006970 File Offset: 0x00004B70
		
		
		
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ZombieRoute");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x06000100 RID: 256 RVA: 0x000069C0 File Offset: 0x00004BC0
		
		
		
		private bool PrintMembers(StringBuilder A_1)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			A_1.Append("Name = ");
			A_1.Append(this.Prop1);
			A_1.Append(", Preview = ");
			A_1.Append(this.Prop2.ToString());
			A_1.Append(", Description = ");
			A_1.Append(this.Prop3);
			A_1.Append(", GetPool = ");
			A_1.Append(this.Prop4);
			return true;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00006A4C File Offset: 0x00004C4C
		
		
		public static bool operator !=(Class68 left, Class68 right)
		{
			return !(left == right);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00006A64 File Offset: 0x00004C64
		
		
		public static bool operator ==(Class68 left, Class68 right)
		{
			return left is null ? right is null : left.Equals(right);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00006A88 File Offset: 0x00004C88
		
		public override int GetHashCode()
		{
			return (((System.Collections.Generic.EqualityComparer<Type>.Default.GetHashCode(this.Prop0) * -1521134295 + System.Collections.Generic.EqualityComparer<string>.Default.GetHashCode(this.Field0)) * -1521134295 + System.Collections.Generic.EqualityComparer<ZombieType>.Default.GetHashCode(this.Field1)) * -1521134295 + System.Collections.Generic.EqualityComparer<string>.Default.GetHashCode(this.Field2)) * -1521134295 + System.Collections.Generic.EqualityComparer<Func<int, int, System.Collections.Generic.IEnumerable<ZombieType>>>.Default.GetHashCode(this.Field3);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00006B04 File Offset: 0x00004D04
		
		
		public override bool Equals(object A_1)
		{
			return this.Equals(A_1 as Class68);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00006B20 File Offset: 0x00004D20
		
		
		public bool Equals(Class68 other)
		{
			return this == other || (other != null && this.Prop0 == other.Prop0 && System.Collections.Generic.EqualityComparer<string>.Default.Equals(this.Field0, other.Field0) && System.Collections.Generic.EqualityComparer<ZombieType>.Default.Equals(this.Field1, other.Field1) && System.Collections.Generic.EqualityComparer<string>.Default.Equals(this.Field2, other.Field2) && System.Collections.Generic.EqualityComparer<Func<int, int, System.Collections.Generic.IEnumerable<ZombieType>>>.Default.Equals(this.Field3, other.Field3));
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00006BAC File Offset: 0x00004DAC
		
		
		public Class68 Clone()
		{
			return new Class68(this);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00006BC0 File Offset: 0x00004DC0
		
		private Class68(Class68 A_1)
		{
			this.Prop1 = A_1.Field0;
			this.Prop2 = A_1.Field1;
			this.Prop3 = A_1.Field2;
			this.Prop4 = A_1.Field3;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00006C08 File Offset: 0x00004E08
		
		public void Deconstruct(out string A_1, out ZombieType A_2, out string A_3, out Func<int, int, IEnumerable<ZombieType>> A_4)
		{
			A_1 = this.Prop1;
			A_2 = this.Prop2;
			A_3 = this.Prop3;
			A_4 = this.Prop4;
		}

		// Token: 0x04000055 RID: 85
		
		
		private readonly string Field0;

		// Token: 0x04000056 RID: 86
		
		
		private readonly ZombieType Field1;

		// Token: 0x04000057 RID: 87
		
		
		private readonly string Field2;

		// Token: 0x04000058 RID: 88
		
		
		private readonly Func<int, int, IEnumerable<ZombieType>> Field3;
	}

	// Token: 0x02000021 RID: 33
	internal sealed class Class69 : IEquatable<Class69>
	{
		// Token: 0x06000109 RID: 265 RVA: 0x00006C38 File Offset: 0x00004E38
		public Class69(string A_1, string A_2, string A_3, Action<ShootingManager> A_4, int A_5 = 1, string A_6 = "", Func<ShootingManager, bool> A_7 = null) : base()
		{
			this.Prop1 = A_1;
			this.Prop2 = A_2;
			this.Prop3 = A_3;
			this.Prop4 = A_4;
			this.Prop5 = A_5;
			this.Prop6 = A_6;
			this.Prop7 = A_7;
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00006C80 File Offset: 0x00004E80
		
		
		private Type Prop0
		{
			
			
			get
			{
				return typeof(Class69);
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00006C98 File Offset: 0x00004E98
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00006CAC File Offset: 0x00004EAC
		public string Prop1 { get; set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00006CC0 File Offset: 0x00004EC0
		// (set) Token: 0x0600010E RID: 270 RVA: 0x00006CD4 File Offset: 0x00004ED4
		public string Prop2 { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00006CE8 File Offset: 0x00004EE8
		// (set) Token: 0x06000110 RID: 272 RVA: 0x00006CFC File Offset: 0x00004EFC
		public string Prop3 { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00006D10 File Offset: 0x00004F10
		// (set) Token: 0x06000112 RID: 274 RVA: 0x00006D24 File Offset: 0x00004F24
		public Action<ShootingManager> Prop4 { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00006D38 File Offset: 0x00004F38
		// (set) Token: 0x06000114 RID: 276 RVA: 0x00006D4C File Offset: 0x00004F4C
		public int Prop5 { get; set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00006D60 File Offset: 0x00004F60
		// (set) Token: 0x06000116 RID: 278 RVA: 0x00006D74 File Offset: 0x00004F74
		public string Prop6 { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00006D88 File Offset: 0x00004F88
		// (set) Token: 0x06000118 RID: 280 RVA: 0x00006D9C File Offset: 0x00004F9C
		public Func<ShootingManager, bool> Prop7 { get; set; }

		// Token: 0x06000119 RID: 281 RVA: 0x00006DB0 File Offset: 0x00004FB0
		
		
		
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("RewardDefinition");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00006E00 File Offset: 0x00005000
		
		
		
		private bool PrintMembers(StringBuilder A_1)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			A_1.Append("Id = ");
			A_1.Append(this.Prop1);
			A_1.Append(", Title = ");
			A_1.Append(this.Prop2);
			A_1.Append(", Description = ");
			A_1.Append(this.Prop3);
			A_1.Append(", OnGet = ");
			A_1.Append(this.Prop4);
			A_1.Append(", MaxCount = ");
			A_1.Append(this.Prop5.ToString());
			A_1.Append(", Condition = ");
			A_1.Append(this.Prop6);
			A_1.Append(", Requirement = ");
			A_1.Append(this.Prop7);
			return true;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00006ED8 File Offset: 0x000050D8
		
		
		public static bool operator !=(Class69 left, Class69 right)
		{
			return !(left == right);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00006EF0 File Offset: 0x000050F0
		
		
		public static bool operator ==(Class69 left, Class69 right)
		{
			return left is null ? right is null : left.Equals(right);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00006F14 File Offset: 0x00005114
		
		public override int GetHashCode()
		{
			return ((((((System.Collections.Generic.EqualityComparer<Type>.Default.GetHashCode(this.Prop0) * -1521134295 + System.Collections.Generic.EqualityComparer<string>.Default.GetHashCode(this.Field0)) * -1521134295 + System.Collections.Generic.EqualityComparer<string>.Default.GetHashCode(this.Field1)) * -1521134295 + System.Collections.Generic.EqualityComparer<string>.Default.GetHashCode(this.Field2)) * -1521134295 + System.Collections.Generic.EqualityComparer<Action<ShootingManager>>.Default.GetHashCode(this.Field3)) * -1521134295 + System.Collections.Generic.EqualityComparer<int>.Default.GetHashCode(this.Field4)) * -1521134295 + System.Collections.Generic.EqualityComparer<string>.Default.GetHashCode(this.Field5)) * -1521134295 + System.Collections.Generic.EqualityComparer<Func<ShootingManager, bool>>.Default.GetHashCode(this.Field6);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00006FD4 File Offset: 0x000051D4
		
		
		public override bool Equals(object A_1)
		{
			return this.Equals(A_1 as Class69);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00006FF0 File Offset: 0x000051F0
		
		
		public bool Equals(Class69 other)
		{
			return this == other || (other != null && this.Prop0 == other.Prop0 && System.Collections.Generic.EqualityComparer<string>.Default.Equals(this.Field0, other.Field0) && System.Collections.Generic.EqualityComparer<string>.Default.Equals(this.Field1, other.Field1) && System.Collections.Generic.EqualityComparer<string>.Default.Equals(this.Field2, other.Field2) && System.Collections.Generic.EqualityComparer<Action<ShootingManager>>.Default.Equals(this.Field3, other.Field3) && System.Collections.Generic.EqualityComparer<int>.Default.Equals(this.Field4, other.Field4) && System.Collections.Generic.EqualityComparer<string>.Default.Equals(this.Field5, other.Field5) && System.Collections.Generic.EqualityComparer<Func<ShootingManager, bool>>.Default.Equals(this.Field6, other.Field6));
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000070D0 File Offset: 0x000052D0
		
		
		public Class69 Clone()
		{
			return new Class69(this);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x000070E4 File Offset: 0x000052E4
		
		private Class69(Class69 A_1)
		{
			this.Prop1 = A_1.Field0;
			this.Prop2 = A_1.Field1;
			this.Prop3 = A_1.Field2;
			this.Prop4 = A_1.Field3;
			this.Prop5 = A_1.Field4;
			this.Prop6 = A_1.Field5;
			this.Prop7 = A_1.Field6;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0000714C File Offset: 0x0000534C
		
		public void Deconstruct(out string A_1, out string A_2, out string A_3, out Action<ShootingManager> A_4, out int A_5, out string A_6, out Func<ShootingManager, bool> A_7)
		{
			A_1 = this.Prop1;
			A_2 = this.Prop2;
			A_3 = this.Prop3;
			A_4 = this.Prop4;
			A_5 = this.Prop5;
			A_6 = this.Prop6;
			A_7 = this.Prop7;
		}

		// Token: 0x04000059 RID: 89
		
		
		private readonly string Field0;

		// Token: 0x0400005A RID: 90
		
		
		private readonly string Field1;

		// Token: 0x0400005B RID: 91
		
		
		private readonly string Field2;

		// Token: 0x0400005C RID: 92
		
		
		private readonly Action<ShootingManager> Field3;

		// Token: 0x0400005D RID: 93
		
		
		private readonly int Field4;

		// Token: 0x0400005E RID: 94
		
		
		private readonly string Field5;

		// Token: 0x0400005F RID: 95
		
		
		private readonly Func<ShootingManager, bool> Field6;
	}

	// Token: 0x02000022 RID: 34
	internal sealed class TacticData : IEquatable<TacticData>
	{
		// Token: 0x06000123 RID: 291 RVA: 0x00007198 File Offset: 0x00005398
		public TacticData(AdvBuff A_1, string A_2, string A_3, Func<BaseBuff<AdvBuff>> A_4, string A_5 = "") : base()
		{
			this.Prop1 = A_1;
			this.Prop2 = A_2;
			this.Prop3 = A_3;
			this.Prop4 = A_4;
			this.Prop5 = A_5;
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000124 RID: 292 RVA: 0x000071D0 File Offset: 0x000053D0
		
		
		private Type Prop0
		{
			
			
			get
			{
				return typeof(TacticData);
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000125 RID: 293 RVA: 0x000071E8 File Offset: 0x000053E8
		// (set) Token: 0x06000126 RID: 294 RVA: 0x000071FC File Offset: 0x000053FC
		public AdvBuff Prop1 { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00007210 File Offset: 0x00005410
		// (set) Token: 0x06000128 RID: 296 RVA: 0x00007224 File Offset: 0x00005424
		public string Prop2 { get; set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00007238 File Offset: 0x00005438
		// (set) Token: 0x0600012A RID: 298 RVA: 0x0000724C File Offset: 0x0000544C
		public string Prop3 { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00007260 File Offset: 0x00005460
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00007274 File Offset: 0x00005474
		public Func<BaseBuff<AdvBuff>> Prop4 { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00007288 File Offset: 0x00005488
		// (set) Token: 0x0600012E RID: 302 RVA: 0x0000729C File Offset: 0x0000549C
		public string Prop5 { get; set; }

		// Token: 0x0600012F RID: 303 RVA: 0x000072B0 File Offset: 0x000054B0
		
		
		
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("AdvancedBuffDefinition");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00007300 File Offset: 0x00005500
		
		
		
		private bool PrintMembers(StringBuilder A_1)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			A_1.Append("Id = ");
			A_1.Append(this.Prop1.ToString());
			A_1.Append(", Title = ");
			A_1.Append(this.Prop2);
			A_1.Append(", Description = ");
			A_1.Append(this.Prop3);
			A_1.Append(", Create = ");
			A_1.Append(this.Prop4);
			A_1.Append(", Condition = ");
			A_1.Append(this.Prop5);
			return true;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x000073A4 File Offset: 0x000055A4
		
		
		public static bool operator !=(TacticData left, TacticData right)
		{
			return !(left == right);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x000073BC File Offset: 0x000055BC
		
		
		public static bool operator ==(TacticData left, TacticData right)
		{
			return left is null ? right is null : left.Equals(right);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000073E0 File Offset: 0x000055E0
		
		public override int GetHashCode()
		{
			return ((((System.Collections.Generic.EqualityComparer<Type>.Default.GetHashCode(this.Prop0) * -1521134295 + System.Collections.Generic.EqualityComparer<AdvBuff>.Default.GetHashCode(this.Field0)) * -1521134295 + System.Collections.Generic.EqualityComparer<string>.Default.GetHashCode(this.Field1)) * -1521134295 + System.Collections.Generic.EqualityComparer<string>.Default.GetHashCode(this.Field2)) * -1521134295 + System.Collections.Generic.EqualityComparer<Func<BaseBuff<AdvBuff>>>.Default.GetHashCode(this.Field3)) * -1521134295 + System.Collections.Generic.EqualityComparer<string>.Default.GetHashCode(this.Field4);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00007470 File Offset: 0x00005670
		
		
		public override bool Equals(object A_1)
		{
			return this.Equals(A_1 as TacticData);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000748C File Offset: 0x0000568C
		
		
		public bool Equals(TacticData other)
		{
			return this == other || (other != null && this.Prop0 == other.Prop0 && System.Collections.Generic.EqualityComparer<AdvBuff>.Default.Equals(this.Field0, other.Field0) && System.Collections.Generic.EqualityComparer<string>.Default.Equals(this.Field1, other.Field1) && System.Collections.Generic.EqualityComparer<string>.Default.Equals(this.Field2, other.Field2) && System.Collections.Generic.EqualityComparer<Func<BaseBuff<AdvBuff>>>.Default.Equals(this.Field3, other.Field3) && System.Collections.Generic.EqualityComparer<string>.Default.Equals(this.Field4, other.Field4));
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00007538 File Offset: 0x00005738
		
		
		public TacticData Clone()
		{
			return new TacticData(this);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000754C File Offset: 0x0000574C
		
		private TacticData(TacticData A_1)
		{
			this.Prop1 = A_1.Field0;
			this.Prop2 = A_1.Field1;
			this.Prop3 = A_1.Field2;
			this.Prop4 = A_1.Field3;
			this.Prop5 = A_1.Field4;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000759C File Offset: 0x0000579C
		
		public void Deconstruct(out AdvBuff A_1, out string A_2, out string A_3, out Func<BaseBuff<AdvBuff>> A_4, out string A_5)
		{
			A_1 = this.Prop1;
			A_2 = this.Prop2;
			A_3 = this.Prop3;
			A_4 = this.Prop4;
			A_5 = this.Prop5;
		}

		// Token: 0x04000060 RID: 96
		
		
		private readonly AdvBuff Field0;

		// Token: 0x04000061 RID: 97
		
		
		private readonly string Field1;

		// Token: 0x04000062 RID: 98
		
		
		private readonly string Field2;

		// Token: 0x04000063 RID: 99
		
		
		private readonly Func<BaseBuff<AdvBuff>> Field3;

		// Token: 0x04000064 RID: 100
		
		
		private readonly string Field4;
	}

	// Token: 0x02000023 RID: 35
	private sealed class Class71 : IEquatable<Class71>
	{
		// Token: 0x06000139 RID: 313 RVA: 0x000075D4 File Offset: 0x000057D4
		public Class71(string A_1, ShootingAlmanacCategory A_2, string A_3, string A_4, string A_5, Quality A_6, PlantType A_7 = PlantType.Nothing, string A_8 = "", int A_9 = 0) : base()
		{
			this.Prop1 = A_1;
			this.Prop2 = A_2;
			this.Prop3 = A_3;
			this.Prop4 = A_4;
			this.Prop5 = A_5;
			this.Prop6 = A_6;
			this.Prop7 = A_7;
			this.Prop8 = A_8;
			this.Prop9 = A_9;
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00007630 File Offset: 0x00005830
		
		
		private Type Prop0
		{
			
			
			get
			{
				return typeof(Class71);
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600013B RID: 315 RVA: 0x00007648 File Offset: 0x00005848
		// (set) Token: 0x0600013C RID: 316 RVA: 0x0000765C File Offset: 0x0000585C
		public string Prop1 { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00007670 File Offset: 0x00005870
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00007684 File Offset: 0x00005884
		public ShootingAlmanacCategory Prop2 { get; set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00007698 File Offset: 0x00005898
		// (set) Token: 0x06000140 RID: 320 RVA: 0x000076AC File Offset: 0x000058AC
		public string Prop3 { get; set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000141 RID: 321 RVA: 0x000076C0 File Offset: 0x000058C0
		// (set) Token: 0x06000142 RID: 322 RVA: 0x000076D4 File Offset: 0x000058D4
		public string Prop4 { get; set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000143 RID: 323 RVA: 0x000076E8 File Offset: 0x000058E8
		// (set) Token: 0x06000144 RID: 324 RVA: 0x000076FC File Offset: 0x000058FC
		public string Prop5 { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00007710 File Offset: 0x00005910
		// (set) Token: 0x06000146 RID: 326 RVA: 0x00007724 File Offset: 0x00005924
		public Quality Prop6 { get; set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00007738 File Offset: 0x00005938
		// (set) Token: 0x06000148 RID: 328 RVA: 0x0000774C File Offset: 0x0000594C
		public PlantType Prop7 { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00007760 File Offset: 0x00005960
		// (set) Token: 0x0600014A RID: 330 RVA: 0x00007774 File Offset: 0x00005974
		public string Prop8 { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00007788 File Offset: 0x00005988
		// (set) Token: 0x0600014C RID: 332 RVA: 0x0000779C File Offset: 0x0000599C
		public int Prop9 { get; set; }

		// Token: 0x0600014D RID: 333 RVA: 0x000077B0 File Offset: 0x000059B0
		
		
		
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CatalogEntry");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00007800 File Offset: 0x00005A00
		
		
		
		private bool PrintMembers(StringBuilder A_1)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			A_1.Append("Id = ");
			A_1.Append(this.Prop1);
			A_1.Append(", Category = ");
			A_1.Append(this.Prop2.ToString());
			A_1.Append(", Title = ");
			A_1.Append(this.Prop3);
			A_1.Append(", Description = ");
			A_1.Append(this.Prop4);
			A_1.Append(", Condition = ");
			A_1.Append(this.Prop5);
			A_1.Append(", Quality = ");
			A_1.Append(this.Prop6.ToString());
			A_1.Append(", Plant = ");
			A_1.Append(this.Prop7.ToString());
			A_1.Append(", Group = ");
			A_1.Append(this.Prop8);
			A_1.Append(", Tier = ");
			A_1.Append(this.Prop9.ToString());
			return true;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00007938 File Offset: 0x00005B38
		
		
		public static bool operator !=(Class71 left, Class71 right)
		{
			return !(left == right);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00007950 File Offset: 0x00005B50
		
		
		public static bool operator ==(Class71 left, Class71 right)
		{
			return left is null ? right is null : left.Equals(right);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00007974 File Offset: 0x00005B74
		
		public override int GetHashCode()
		{
			return ((((((((System.Collections.Generic.EqualityComparer<Type>.Default.GetHashCode(this.Prop0) * -1521134295 + System.Collections.Generic.EqualityComparer<string>.Default.GetHashCode(this.Field0)) * -1521134295 + System.Collections.Generic.EqualityComparer<ShootingAlmanacCategory>.Default.GetHashCode(this.Field1)) * -1521134295 + System.Collections.Generic.EqualityComparer<string>.Default.GetHashCode(this.Field2)) * -1521134295 + System.Collections.Generic.EqualityComparer<string>.Default.GetHashCode(this.Field3)) * -1521134295 + System.Collections.Generic.EqualityComparer<string>.Default.GetHashCode(this.Field4)) * -1521134295 + System.Collections.Generic.EqualityComparer<Quality>.Default.GetHashCode(this.Field5)) * -1521134295 + System.Collections.Generic.EqualityComparer<PlantType>.Default.GetHashCode(this.Field6)) * -1521134295 + System.Collections.Generic.EqualityComparer<string>.Default.GetHashCode(this.Field7)) * -1521134295 + System.Collections.Generic.EqualityComparer<int>.Default.GetHashCode(this.Field8);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00007A60 File Offset: 0x00005C60
		
		
		public override bool Equals(object A_1)
		{
			return this.Equals(A_1 as Class71);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00007A7C File Offset: 0x00005C7C
		
		
		public bool Equals(Class71 other)
		{
			return this == other || (other != null && this.Prop0 == other.Prop0 && System.Collections.Generic.EqualityComparer<string>.Default.Equals(this.Field0, other.Field0) && System.Collections.Generic.EqualityComparer<ShootingAlmanacCategory>.Default.Equals(this.Field1, other.Field1) && System.Collections.Generic.EqualityComparer<string>.Default.Equals(this.Field2, other.Field2) && System.Collections.Generic.EqualityComparer<string>.Default.Equals(this.Field3, other.Field3) && System.Collections.Generic.EqualityComparer<string>.Default.Equals(this.Field4, other.Field4) && System.Collections.Generic.EqualityComparer<Quality>.Default.Equals(this.Field5, other.Field5) && System.Collections.Generic.EqualityComparer<PlantType>.Default.Equals(this.Field6, other.Field6) && System.Collections.Generic.EqualityComparer<string>.Default.Equals(this.Field7, other.Field7) && System.Collections.Generic.EqualityComparer<int>.Default.Equals(this.Field8, other.Field8));
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00007B94 File Offset: 0x00005D94
		
		
		public Class71 Clone()
		{
			return new Class71(this);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00007BA8 File Offset: 0x00005DA8
		
		private Class71(Class71 A_1)
		{
			this.Prop1 = A_1.Field0;
			this.Prop2 = A_1.Field1;
			this.Prop3 = A_1.Field2;
			this.Prop4 = A_1.Field3;
			this.Prop5 = A_1.Field4;
			this.Prop6 = A_1.Field5;
			this.Prop7 = A_1.Field6;
			this.Prop8 = A_1.Field7;
			this.Prop9 = A_1.Field8;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00007C28 File Offset: 0x00005E28
		
		public void Deconstruct(out string A_1, out ShootingAlmanacCategory A_2, out string A_3, out string A_4, out string A_5, out Quality A_6, out PlantType A_7, out string A_8, out int A_9)
		{
			A_1 = this.Prop1;
			A_2 = this.Prop2;
			A_3 = this.Prop3;
			A_4 = this.Prop4;
			A_5 = this.Prop5;
			A_6 = this.Prop6;
			A_7 = this.Prop7;
			A_8 = this.Prop8;
			A_9 = this.Prop9;
		}

		// Token: 0x04000065 RID: 101
		
		
		private readonly string Field0;

		// Token: 0x04000066 RID: 102
		
		
		private readonly ShootingAlmanacCategory Field1;

		// Token: 0x04000067 RID: 103
		
		
		private readonly string Field2;

		// Token: 0x04000068 RID: 104
		
		
		private readonly string Field3;

		// Token: 0x04000069 RID: 105
		
		
		private readonly string Field4;

		// Token: 0x0400006A RID: 106
		
		
		private readonly Quality Field5;

		// Token: 0x0400006B RID: 107
		
		
		private readonly PlantType Field6;

		// Token: 0x0400006C RID: 108
		
		
		private readonly string Field7;

		// Token: 0x0400006D RID: 109
		
		
		private readonly int Field8;
	}

	// Token: 0x02000024 RID: 36
	private sealed class QualitativeChangeData : IEquatable<QualitativeChangeData>
	{
		// Token: 0x06000157 RID: 343 RVA: 0x00007C84 File Offset: 0x00005E84
		public QualitativeChangeData(Class69 A_1, Quality A_2, float A_3, bool A_4) : base()
		{
			this.Prop1 = A_1;
			this.Prop2 = A_2;
			this.Prop3 = A_3;
			this.Prop4 = A_4;
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000158 RID: 344 RVA: 0x00007CB8 File Offset: 0x00005EB8
		
		
		private Type Prop0
		{
			
			
			get
			{
				return typeof(QualitativeChangeData);
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00007CD0 File Offset: 0x00005ED0
		// (set) Token: 0x0600015A RID: 346 RVA: 0x00007CE4 File Offset: 0x00005EE4
		public Class69 Prop1 { get; set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00007CF8 File Offset: 0x00005EF8
		// (set) Token: 0x0600015C RID: 348 RVA: 0x00007D0C File Offset: 0x00005F0C
		public Quality Prop2 { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00007D20 File Offset: 0x00005F20
		// (set) Token: 0x0600015E RID: 350 RVA: 0x00007D34 File Offset: 0x00005F34
		public float Prop3 { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00007D48 File Offset: 0x00005F48
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00007D5C File Offset: 0x00005F5C
		public bool Prop4 { get; set; }

		// Token: 0x06000161 RID: 353 RVA: 0x00007D70 File Offset: 0x00005F70
		
		
		
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Reward");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00007DC0 File Offset: 0x00005FC0
		
		
		
		private bool PrintMembers(StringBuilder A_1)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			A_1.Append("Definition = ");
			A_1.Append(this.Prop1);
			A_1.Append(", Quality = ");
			A_1.Append(this.Prop2.ToString());
			A_1.Append(", Probability = ");
			A_1.Append(this.Prop3.ToString());
			A_1.Append(", AffectedByLuck = ");
			A_1.Append(this.Prop4.ToString());
			return true;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00007E68 File Offset: 0x00006068
		
		
		public static bool operator !=(QualitativeChangeData left, QualitativeChangeData right)
		{
			return !(left == right);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00007E80 File Offset: 0x00006080
		
		
		public static bool operator ==(QualitativeChangeData left, QualitativeChangeData right)
		{
			return left is null ? right is null : left.Equals(right);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00007EA4 File Offset: 0x000060A4
		
		public override int GetHashCode()
		{
			return (((System.Collections.Generic.EqualityComparer<Type>.Default.GetHashCode(this.Prop0) * -1521134295 + System.Collections.Generic.EqualityComparer<Class69>.Default.GetHashCode(this.Field0)) * -1521134295 + System.Collections.Generic.EqualityComparer<Quality>.Default.GetHashCode(this.Field1)) * -1521134295 + System.Collections.Generic.EqualityComparer<float>.Default.GetHashCode(this.Field2)) * -1521134295 + System.Collections.Generic.EqualityComparer<bool>.Default.GetHashCode(this.Field3);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00007F20 File Offset: 0x00006120
		
		
		public override bool Equals(object A_1)
		{
			return this.Equals(A_1 as QualitativeChangeData);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00007F3C File Offset: 0x0000613C
		
		
		public bool Equals(QualitativeChangeData other)
		{
			return this == other || (other != null && this.Prop0 == other.Prop0 && System.Collections.Generic.EqualityComparer<Class69>.Default.Equals(this.Field0, other.Field0) && System.Collections.Generic.EqualityComparer<Quality>.Default.Equals(this.Field1, other.Field1) && System.Collections.Generic.EqualityComparer<float>.Default.Equals(this.Field2, other.Field2) && System.Collections.Generic.EqualityComparer<bool>.Default.Equals(this.Field3, other.Field3));
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00007FC8 File Offset: 0x000061C8
		
		
		public QualitativeChangeData Clone()
		{
			return new QualitativeChangeData(this);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00007FDC File Offset: 0x000061DC
		
		private QualitativeChangeData(QualitativeChangeData A_1)
		{
			this.Prop1 = A_1.Field0;
			this.Prop2 = A_1.Field1;
			this.Prop3 = A_1.Field2;
			this.Prop4 = A_1.Field3;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00008020 File Offset: 0x00006220
		
		public void Deconstruct(out Class69 A_1, out Quality A_2, out float A_3, out bool A_4)
		{
			A_1 = this.Prop1;
			A_2 = this.Prop2;
			A_3 = this.Prop3;
			A_4 = this.Prop4;
		}

		// Token: 0x0400006E RID: 110
		
		
		private readonly Class69 Field0;

		// Token: 0x0400006F RID: 111
		
		
		private readonly Quality Field1;

		// Token: 0x04000070 RID: 112
		
		
		private readonly float Field2;

		// Token: 0x04000071 RID: 113
		
		
		private readonly bool Field3;
	}

	// Token: 0x02000025 RID: 37
	private sealed class Class73 : IEquatable<Class73>
	{
		// Token: 0x0600016B RID: 363 RVA: 0x00008050 File Offset: 0x00006250
		public Class73(string A_1, int A_2, bool A_3, TacticData[] A_4) : base()
		{
			this.Prop1 = A_1;
			this.Prop2 = A_2;
			this.Prop3 = A_3;
			this.Prop4 = A_4;
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00008084 File Offset: 0x00006284
		
		
		private Type Prop0
		{
			
			
			get
			{
				return typeof(Class73);
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600016D RID: 365 RVA: 0x0000809C File Offset: 0x0000629C
		// (set) Token: 0x0600016E RID: 366 RVA: 0x000080B0 File Offset: 0x000062B0
		public string Prop1 { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600016F RID: 367 RVA: 0x000080C4 File Offset: 0x000062C4
		// (set) Token: 0x06000170 RID: 368 RVA: 0x000080D8 File Offset: 0x000062D8
		public int Prop2 { get; set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000171 RID: 369 RVA: 0x000080EC File Offset: 0x000062EC
		// (set) Token: 0x06000172 RID: 370 RVA: 0x00008100 File Offset: 0x00006300
		public bool Prop3 { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000173 RID: 371 RVA: 0x00008114 File Offset: 0x00006314
		// (set) Token: 0x06000174 RID: 372 RVA: 0x00008128 File Offset: 0x00006328
		public TacticData[] Prop4 { get; set; }

		// Token: 0x06000175 RID: 373 RVA: 0x0000813C File Offset: 0x0000633C
		
		
		
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("TacticGroup");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000818C File Offset: 0x0000638C
		
		
		
		private bool PrintMembers(StringBuilder A_1)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			A_1.Append("Name = ");
			A_1.Append(this.Prop1);
			A_1.Append(", Weight = ");
			A_1.Append(this.Prop2.ToString());
			A_1.Append(", AllowEndless = ");
			A_1.Append(this.Prop3.ToString());
			A_1.Append(", Tiers = ");
			A_1.Append(this.Prop4);
			return true;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00008224 File Offset: 0x00006424
		
		
		public static bool operator !=(Class73 left, Class73 right)
		{
			return !(left == right);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000823C File Offset: 0x0000643C
		
		
		public static bool operator ==(Class73 left, Class73 right)
		{
			return left is null ? right is null : left.Equals(right);
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00008260 File Offset: 0x00006460
		
		public override int GetHashCode()
		{
			return (((System.Collections.Generic.EqualityComparer<Type>.Default.GetHashCode(this.Prop0) * -1521134295 + System.Collections.Generic.EqualityComparer<string>.Default.GetHashCode(this.Field0)) * -1521134295 + System.Collections.Generic.EqualityComparer<int>.Default.GetHashCode(this.Field1)) * -1521134295 + System.Collections.Generic.EqualityComparer<bool>.Default.GetHashCode(this.Field2)) * -1521134295 + System.Collections.Generic.EqualityComparer<TacticData[]>.Default.GetHashCode(this.Field3);
		}

		// Token: 0x0600017A RID: 378 RVA: 0x000082DC File Offset: 0x000064DC
		
		
		public override bool Equals(object A_1)
		{
			return this.Equals(A_1 as Class73);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x000082F8 File Offset: 0x000064F8
		
		
		public bool Equals(Class73 other)
		{
			return this == other || (other != null && this.Prop0 == other.Prop0 && System.Collections.Generic.EqualityComparer<string>.Default.Equals(this.Field0, other.Field0) && System.Collections.Generic.EqualityComparer<int>.Default.Equals(this.Field1, other.Field1) && System.Collections.Generic.EqualityComparer<bool>.Default.Equals(this.Field2, other.Field2) && System.Collections.Generic.EqualityComparer<TacticData[]>.Default.Equals(this.Field3, other.Field3));
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00008384 File Offset: 0x00006584
		
		
		public Class73 Clone()
		{
			return new Class73(this);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00008398 File Offset: 0x00006598
		
		private Class73(Class73 A_1)
		{
			this.Prop1 = A_1.Field0;
			this.Prop2 = A_1.Field1;
			this.Prop3 = A_1.Field2;
			this.Prop4 = A_1.Field3;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x000083DC File Offset: 0x000065DC
		
		public void Deconstruct(out string A_1, out int A_2, out bool A_3, out TacticData[] A_4)
		{
			A_1 = this.Prop1;
			A_2 = this.Prop2;
			A_3 = this.Prop3;
			A_4 = this.Prop4;
		}

		// Token: 0x04000072 RID: 114
		
		
		private readonly string Field0;

		// Token: 0x04000073 RID: 115
		
		
		private readonly int Field1;

		// Token: 0x04000074 RID: 116
		
		
		private readonly bool Field2;

		// Token: 0x04000075 RID: 117
		
		
		private readonly TacticData[] Field3;
	}

	// Token: 0x02000026 RID: 38
	private sealed class Class74 : IEquatable<Class74>
	{
		// Token: 0x0600017F RID: 383 RVA: 0x0000840C File Offset: 0x0000660C
		public Class74(TacticData A_1, float A_2, Func<ShootingManager, bool> A_3) : base()
		{
			this.Prop1 = A_1;
			this.Prop2 = A_2;
			this.Prop3 = A_3;
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00008434 File Offset: 0x00006634
		
		
		private Type Prop0
		{
			
			
			get
			{
				return typeof(Class74);
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000181 RID: 385 RVA: 0x0000844C File Offset: 0x0000664C
		// (set) Token: 0x06000182 RID: 386 RVA: 0x00008460 File Offset: 0x00006660
		public TacticData Prop1 { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000183 RID: 387 RVA: 0x00008474 File Offset: 0x00006674
		// (set) Token: 0x06000184 RID: 388 RVA: 0x00008488 File Offset: 0x00006688
		public float Prop2 { get; set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000185 RID: 389 RVA: 0x0000849C File Offset: 0x0000669C
		// (set) Token: 0x06000186 RID: 390 RVA: 0x000084B0 File Offset: 0x000066B0
		public Func<ShootingManager, bool> Prop3 { get; set; }

		// Token: 0x06000187 RID: 391 RVA: 0x000084C4 File Offset: 0x000066C4
		
		
		
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Trial");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00008514 File Offset: 0x00006714
		
		
		
		private bool PrintMembers(StringBuilder A_1)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			A_1.Append("Definition = ");
			A_1.Append(this.Prop1);
			A_1.Append(", Probability = ");
			A_1.Append(this.Prop2.ToString());
			A_1.Append(", Requirement = ");
			A_1.Append(this.Prop3);
			return true;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00008584 File Offset: 0x00006784
		
		
		public static bool operator !=(Class74 left, Class74 right)
		{
			return !(left == right);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000859C File Offset: 0x0000679C
		
		
		public static bool operator ==(Class74 left, Class74 right)
		{
			return left is null ? right is null : left.Equals(right);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000085C0 File Offset: 0x000067C0
		
		public override int GetHashCode()
		{
			return ((System.Collections.Generic.EqualityComparer<Type>.Default.GetHashCode(this.Prop0) * -1521134295 + System.Collections.Generic.EqualityComparer<TacticData>.Default.GetHashCode(this.Field0)) * -1521134295 + System.Collections.Generic.EqualityComparer<float>.Default.GetHashCode(this.Field1)) * -1521134295 + System.Collections.Generic.EqualityComparer<Func<ShootingManager, bool>>.Default.GetHashCode(this.Field2);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00008624 File Offset: 0x00006824
		
		
		public override bool Equals(object A_1)
		{
			return this.Equals(A_1 as Class74);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00008640 File Offset: 0x00006840
		
		
		public bool Equals(Class74 other)
		{
			return this == other || (other != null && this.Prop0 == other.Prop0 && System.Collections.Generic.EqualityComparer<TacticData>.Default.Equals(this.Field0, other.Field0) && System.Collections.Generic.EqualityComparer<float>.Default.Equals(this.Field1, other.Field1) && System.Collections.Generic.EqualityComparer<Func<ShootingManager, bool>>.Default.Equals(this.Field2, other.Field2));
		}

		// Token: 0x0600018E RID: 398 RVA: 0x000086B4 File Offset: 0x000068B4
		
		
		public Class74 Clone()
		{
			return new Class74(this);
		}

		// Token: 0x0600018F RID: 399 RVA: 0x000086C8 File Offset: 0x000068C8
		
		private Class74(Class74 A_1)
		{
			this.Prop1 = A_1.Field0;
			this.Prop2 = A_1.Field1;
			this.Prop3 = A_1.Field2;
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00008704 File Offset: 0x00006904
		
		public void Deconstruct(out TacticData A_1, out float A_2, out Func<ShootingManager, bool> A_3)
		{
			A_1 = this.Prop1;
			A_2 = this.Prop2;
			A_3 = this.Prop3;
		}

		// Token: 0x04000076 RID: 118
		
		
		private readonly TacticData Field0;

		// Token: 0x04000077 RID: 119
		
		
		private readonly float Field1;

		// Token: 0x04000078 RID: 120
		
		
		private readonly Func<ShootingManager, bool> Field2;
	}

	// Token: 0x02000027 RID: 39
	[HarmonyPatch]
	private static class RewardPatches
	{
		// Token: 0x06000191 RID: 401 RVA: 0x0000872C File Offset: 0x0000692C
		[HarmonyPostfix]
		[HarmonyPatch(typeof(ShootingManager), nameof(ShootingManager.Awake))]
		private static void AddExpertPlants(ShootingManager __instance)
		{
			foreach (PlantType plantType in Field7)
			{
				bool flag = !__instance.ExpertPlants.Contains(plantType);
				if (flag)
				{
					__instance.ExpertPlants.Add(plantType);
				}
			}
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000879C File Offset: 0x0000699C
		[HarmonyPostfix]
		[HarmonyPatch(typeof(ShootingManager), nameof(ShootingManager.RegisterOtherBuff))]
		private static void AddRewards(ShootingManager __instance, MultipleChoiceMenu menu)
		{
            Class76 @class = new Class76();
			@class.__instance = __instance;
			foreach (QualitativeChangeData class2 in Field9)
			{
                Class77 class3 = new Class77();
				class3.Field0 = @class;
				class3.definition = class2.Prop1;
				if (class3.Field0.__instance.GetBuffChoiceCount(PlantType.Nothing, class3.definition.Prop1) >= class3.definition.Prop5)
				{
					goto IL_00C0;
				}
				Func<ShootingManager, bool> func = class3.definition.Prop7;
				if (func != null && !func(class3.Field0.__instance))
				{
					goto IL_00C0;
				}
				bool flag = !RollProbability(class2.Prop3, class2.Prop4 ? class3.Field0.__instance.LuckyMultiplier : 1f);
				IL_00C1:
				bool flag2 = flag;
				if (flag2)
				{
					continue;
				}
				menu.RegisterOption(class3.definition.Prop2, class3.definition.Prop3, new Action(class3.ApplyReward), PlantType.Nothing, ZombieType.Nothing, class2.Prop2, true, null);
				continue;
				IL_00C0:
				flag = true;
				goto IL_00C1;
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x000088D8 File Offset: 0x00006AD8
		[HarmonyPostfix]
		[HarmonyPatch(typeof(ShootingManager), nameof(ShootingManager.RefisterMissionBuff))]
		private static void AddTrials(ShootingManager __instance, MultipleChoiceMenu menu)
		{
			bool flag = !__instance.hellMode;
			if (!flag)
			{
				foreach (Class74 @class in Field11)
				{
                    Class78 class2 = new Class78();
					class2.definition = @class.Prop1;
					if (Lawnf.TravelAdvanced(class2.definition.Prop1))
					{
						goto IL_00A0;
					}
					Func<ShootingManager, bool> func = @class.Prop3;
					if ((func != null && !func(__instance)) || !TravelMgr.AdvBuffData[class2.definition.Prop1].Cast<BaseCurse>().CanAppear)
					{
						goto IL_00A0;
					}
					bool flag2 = !RollProbability(@class.Prop2, __instance.LuckyMultiplier);
					IL_00A1:
					bool flag3 = flag2;
					if (flag3)
					{
						continue;
					}
					menu.RegisterOption(class2.definition.Prop2, class2.definition.Prop3, new Action(class2.GetNormalBuff), PlantType.Nothing, ZombieType.Nothing, Quality.curse, true, null);
					continue;
					IL_00A0:
					flag2 = true;
					goto IL_00A1;
				}
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x000089F0 File Offset: 0x00006BF0
		[HarmonyPostfix]
		[HarmonyPatch(typeof(ShootingAlmanacCatalog), nameof(ShootingAlmanacCatalog.Build))]
		private static void AddCatalogEntries(ShootingAlmanacDirectory __result)
		{
			foreach (IGrouping<ShootingAlmanacCategory, Class71> grouping in Field8.Values.GroupBy(new Func<Class71, ShootingAlmanacCategory>(RewardPatches.Class75.Field0.GetCategory)))
			{
				Il2CppSystem.Collections.Generic.IReadOnlyList<ShootingAlmanacEntry> readOnlyList;
				Il2CppSystem.Collections.Generic.List<ShootingAlmanacEntry> list = (__result.categories.TryGetValue(grouping.Key, out readOnlyList) ? CopyReadOnlyList(readOnlyList) : new Il2CppSystem.Collections.Generic.List<ShootingAlmanacEntry>());
                HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
				foreach (ShootingAlmanacEntry shootingAlmanacEntry in list)
				{
					hashSet.Add(shootingAlmanacEntry.Id);
				}
				foreach (Class71 @class in grouping)
				{
					bool flag = hashSet.Add(@class.Prop1);
					if (flag)
					{
						list.Add(new ShootingAlmanacEntry(@class.Prop1, @class.Prop2, @class.Prop3, @class.Prop4, @class.Prop5, @class.Prop6, @class.Prop7, @class.Prop2 == ShootingAlmanacCategory.Expert, @class.Prop8, @class.Prop9));
					}
				}
				__result.categories[grouping.Key] = list.AsReadOnly().Cast<Il2CppSystem.Collections.Generic.IReadOnlyList<ShootingAlmanacEntry>>();
			}
		}

		// Token: 0x02000028 RID: 40
		
		[Serializable]
		private sealed class Class75
		{
			// Token: 0x06000197 RID: 407 RVA: 0x00002077 File Offset: 0x00000277
			internal ShootingAlmanacCategory GetCategory(Class71 entry)
			{
				return entry.Prop2;
			}

			// Token: 0x04000079 RID: 121
			public static readonly Class75 Field0 = new Class75();

			// Token: 0x0400007A RID: 122
			public static Func<Class71, ShootingAlmanacCategory> Field1;
		}

		// Token: 0x02000029 RID: 41
		
		private sealed class Class76
		{
			// Token: 0x0400007B RID: 123
			public ShootingManager __instance;
		}

		// Token: 0x0200002A RID: 42
		
		private sealed class Class77
		{
			// Token: 0x0600019A RID: 410 RVA: 0x00008B9C File Offset: 0x00006D9C
			internal void ApplyReward()
			{
				bool flag = this.Field0.__instance.GetBuffChoiceCount(PlantType.Nothing, this.definition.Prop1) >= this.definition.Prop5;
				if (!flag)
				{
					this.definition.Prop4(this.Field0.__instance);
					this.Field0.__instance.RecordBuffChoice(PlantType.Nothing, this.definition.Prop1);
				}
			}

			// Token: 0x0400007C RID: 124
			public Class69 definition;

			// Token: 0x0400007D RID: 125
			public Class76 Field0;
		}

		// Token: 0x0200002B RID: 43
		
		private sealed class Class78
		{
			// Token: 0x0600019C RID: 412 RVA: 0x00008C18 File Offset: 0x00006E18
			internal void GetNormalBuff()
			{
				bool flag = !Lawnf.TravelAdvanced(this.definition.Prop1);
				if (flag)
				{
					TravelMgr.Instance.GetNormalBuff(this.definition.Prop1);
				}
			}

			// Token: 0x0400007E RID: 126
			public TacticData definition;
		}
	}

	// Token: 0x0200002C RID: 44
	[HarmonyPatch]
	private static class ZombieRoutePatches
	{
		// Token: 0x0600019D RID: 413 RVA: 0x00008C54 File Offset: 0x00006E54
		[HarmonyPrefix]
		[HarmonyPatch(typeof(ShootingManager), nameof(ShootingManager.ShowRoundChoices))]
		private static void BeginChoices(ShootingManager __instance, out RouteChoices __state)
		{
			__state = ZombieRoutePatches.currentChoices;
			ZombieRoutePatches.currentChoices = (__instance.FruitNinjaMode ? null : new RouteChoices());
			bool flag = ZombieRoutePatches.currentChoices == null;
			if (!flag)
			{
				foreach (KeyValuePair<RandomZombieType, Class68> keyValuePair in Field6)
				{
					RandomZombieType randomZombieType;
                    Class68 @class;
					keyValuePair.Deconstruct(out randomZombieType, out @class);
					RandomZombieType randomZombieType2 = randomZombieType;
                    Class68 class2 = @class;
					__instance.showTypes[randomZombieType2] = class2.Prop2;
				}
			}
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0000207F File Offset: 0x0000027F
		[HarmonyFinalizer]
		[HarmonyPatch(typeof(ShootingManager), nameof(ShootingManager.ShowRoundChoices))]
		private static void EndChoices(RouteChoices __state)
		{
			ZombieRoutePatches.currentChoices = __state;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00008CF4 File Offset: 0x00006EF4
		[HarmonyPostfix]
		[HarmonyPatch(typeof(ShootingManager), nameof(ShootingManager.OpenRoundChoice))]
		private static void TrackMenu(MultipleChoiceMenu __result)
		{
			bool flag = ZombieRoutePatches.currentChoices != null;
			if (flag)
			{
				ZombieRoutePatches.currentChoices.Menu = __result;
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00008D1C File Offset: 0x00006F1C
		[HarmonyPrefix]
		[HarmonyPatch(typeof(MultipleChoiceMenu), nameof(MultipleChoiceMenu.RegisterWindow))]
		private static void AddOptions(MultipleChoiceMenu __instance)
		{
            Class79 @class = new Class79();
            RouteChoices routeChoices = ZombieRoutePatches.currentChoices;
			bool flag = ((routeChoices != null) ? routeChoices.Menu : null) != __instance;
			if (!flag)
			{
				ZombieRoutePatches.currentChoices.Menu = null;
				MultipleChoiceMenu.OptionData optionData = __instance.optionDatas[0];
				@class.chooseNativeRoute = optionData.call;
				optionData.call = new Action(@class.ChooseNativeRoute);
				using (Dictionary<RandomZombieType, Class68>.Enumerator enumerator = Field6.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
                        Class80 class2 = new Class80();
                        KeyValuePair<RandomZombieType, Class68> keyValuePair = enumerator.Current;
						RandomZombieType randomZombieType;
                        Class68 class3;
						keyValuePair.Deconstruct(out randomZombieType, out class3);
						class2.type = randomZombieType;
                        Class68 class4 = class3;
						__instance.RegisterOption(class4.Prop1, class4.Prop3, new Action(class2.SelectRoute), PlantType.Nothing, class4.Prop2, Quality.random, true, null);
					}
				}
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00008E20 File Offset: 0x00007020
		[HarmonyPostfix]
		[HarmonyPatch(typeof(ShootingManager), nameof(ShootingManager.RandomSettings))]
		private static void IncludeInRandomSettings(ShootingManager __instance)
		{
			bool flag = !__instance.FruitNinjaMode;
			if (flag)
			{
				ZombieRoutePatches.MaybeSelectRegisteredRoute();
			}
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00008E44 File Offset: 0x00007044
		private static void MaybeSelectRegisteredRoute()
		{
			int num = UnityEngine.Random.Range(0, Enum.GetValues<RandomZombieType>().Length + Field6.Count);
			bool flag = num < Field6.Count;
			if (flag)
			{
				ShootingManager.randomType = Field6.Keys.ElementAt(num);
			}
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00008E94 File Offset: 0x00007094
		[HarmonyPrefix]
		[HarmonyPatch(typeof(ShootingManager), nameof(ShootingManager.GetRouteName))]
		private static bool GetRegisteredName(RandomZombieType route, ref string __result)
		{
            Class68 @class;
			bool flag = !Field6.TryGetValue(route, out @class);
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				__result = @class.Prop1;
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00008EC8 File Offset: 0x000070C8
		[HarmonyPrefix]
		[HarmonyPatch(typeof(ShootingManager), nameof(ShootingManager.GetZombiePool))]
		private static bool GetRegisteredPool(int wave, RandomZombieType route, int waveToAdd, ref Il2CppSystem.Collections.Generic.List<ZombieType> __result)
		{
            Class68 @class;
			bool flag = !Field6.TryGetValue(route, out @class);
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				Il2CppSystem.Collections.Generic.List<ZombieType> list = new Il2CppSystem.Collections.Generic.List<ZombieType>();
				foreach (ZombieType zombieType in @class.Prop4(wave, waveToAdd))
				{
					list.Add(zombieType);
				}
				__result = ((list.Count != 0) ? list : ShootingManager.GetZombiePool(wave, RandomZombieType.Default, waveToAdd));
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x0400007F RID: 127
		[ThreadStatic]
		private static RouteChoices currentChoices;

		// Token: 0x0200002D RID: 45
		private sealed class RouteChoices
		{
			// Token: 0x04000080 RID: 128
			public MultipleChoiceMenu Menu;
		}

		// Token: 0x0200002E RID: 46
		
		private sealed class Class79
		{
			// Token: 0x060001A7 RID: 423 RVA: 0x00002087 File Offset: 0x00000287
			internal void ChooseNativeRoute()
			{
				chooseNativeRoute.Invoke();
				ZombieRoutePatches.MaybeSelectRegisteredRoute();
			}

			// Token: 0x04000081 RID: 129
			public UnityAction chooseNativeRoute;
		}

		// Token: 0x0200002F RID: 47
		
		private sealed class Class80
		{
			// Token: 0x060001A9 RID: 425 RVA: 0x0000209C File Offset: 0x0000029C
			internal void SelectRoute()
			{
				ShootingManager.randomType = this.type;
			}

			// Token: 0x04000082 RID: 130
			public RandomZombieType type;
		}
	}

	// Token: 0x02000030 RID: 48
	[HarmonyPatch]
	private static class Patches
	{
		// Token: 0x060001AA RID: 426 RVA: 0x000020AA File Offset: 0x000002AA
		[HarmonyPrefix]
		[HarmonyPatch(typeof(ShootingManager), nameof(ShootingManager.Awake))]
		private static void InitializeConfigs()
		{
			GetConfigs();
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00008F60 File Offset: 0x00007160
		[HarmonyPostfix]
		[HarmonyPatch(typeof(ShootingManager), nameof(ShootingManager.Awake))]
		private static void RegisterPlantConfigs()
		{
			Il2CppSystem.Collections.Generic.Dictionary<PlantType, BaseConfig> configs = Config.configs;
			foreach (KeyValuePair<PlantType, Class65> keyValuePair in Field0)
			{
				PlantType plantType;
                Class65 @class;
				keyValuePair.Deconstruct(out plantType, out @class);
				PlantType plantType2 = plantType;
                Class65 class2 = @class;
				bool flag = !configs.ContainsKey(plantType2);
				if (flag)
				{
					configs.Add(plantType2, class2.Prop4());
				}
			}
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00008FEC File Offset: 0x000071EC
		[HarmonyPrefix]
		[HarmonyPatch(typeof(ShootingAlmanacCatalog), nameof(ShootingAlmanacCatalog.Build))]
		private static void BeforeBuild(out Dictionary<PlantType, BaseConfig> __state)
		{
			__state = new Dictionary<PlantType, BaseConfig>();
			Il2CppSystem.Collections.Generic.Dictionary<PlantType, BaseConfig> dictionary = GetConfigs();
			foreach (Il2CppSystem.Collections.Generic.KeyValuePair<PlantType, BaseConfig> keyValuePair in dictionary)
			{
				BaseConfig value = keyValuePair.Value;
				bool flag = Field0.ContainsKey(keyValuePair.Key) || !Enum.IsDefined(keyValuePair.Key) || (value != null && RuntimeSpecificsStore.IsInjected(value.ObjectClass));
				if (flag)
				{
					__state.Add(keyValuePair.Key, value);
				}
			}
			foreach (PlantType plantType in __state.Keys)
			{
				dictionary.Remove(plantType);
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x000090C0 File Offset: 0x000072C0
		[HarmonyFinalizer]
		[HarmonyPatch(typeof(ShootingAlmanacCatalog), nameof(ShootingAlmanacCatalog.Build))]
		private static void RestoreConfigs(Dictionary<PlantType, BaseConfig> __state)
		{
			bool flag = __state == null;
			if (!flag)
			{
				foreach (KeyValuePair<PlantType, BaseConfig> keyValuePair in __state)
				{
					PlantType plantType;
					BaseConfig baseConfig;
					keyValuePair.Deconstruct(out plantType, out baseConfig);
					PlantType plantType2 = plantType;
					BaseConfig baseConfig2 = baseConfig;
					Config.configs[plantType2] = baseConfig2;
				}
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00009134 File Offset: 0x00007334
		[HarmonyPostfix]
		[HarmonyPatch(typeof(ShootingAlmanacCatalog), nameof(ShootingAlmanacCatalog.Build))]
		private static void ExtendCatalog(ShootingAlmanacDirectory __result)
		{
			Il2CppSystem.Collections.Generic.IReadOnlyList<PlantType> roots = __result.Roots;
			int count = roots.Cast<Il2CppSystem.Collections.Generic.IReadOnlyCollection<PlantType>>().Count;
			for (int i = 0; i < count; i++)
			{
				PlantType plantType = roots[i];
				Il2CppSystem.Collections.Generic.IReadOnlyList<Il2CppSystem.Collections.Generic.List<PlantType>> readOnlyList;
				bool flag = __result.routes.TryGetValue(plantType, out readOnlyList);
				if (flag)
				{
					foreach (Il2CppSystem.Collections.Generic.List<PlantType> list in CopyReadOnlyList(readOnlyList))
					{
						ApplyRouteEvolutions(list);
					}
				}
			}
			foreach (PlantType[] array in Field2)
			{
				Il2CppSystem.Collections.Generic.List<Il2CppSystem.Collections.Generic.List<PlantType>> list2 = CopyReadOnlyList(__result.GetRoutes(array[0]));
				bool flag2 = ContainsRoute(list2, array);
				if (!flag2)
				{
					Il2CppSystem.Collections.Generic.List<PlantType> list3 = new Il2CppSystem.Collections.Generic.List<PlantType>(array.Length);
					foreach (PlantType plantType2 in array)
					{
						list3.Add(plantType2);
					}
					list2.Add(list3);
					__result.routes[array[0]] = list2.AsReadOnly().Cast<Il2CppSystem.Collections.Generic.IReadOnlyList<Il2CppSystem.Collections.Generic.List<PlantType>>>();
				}
			}
            IEnumerable<PlantType> enumerable = Field1.Select(new Func<Class66, PlantType>(Patches.Class81.Field0.GetBuffOwner)).Concat(Field2.SelectMany(new Func<PlantType[], IEnumerable<PlantType>>(Patches.Class81.Field0.GetRoutePlants))).Distinct();
			foreach (PlantType plantType3 in enumerable)
			{
				bool flag3 = Field0.ContainsKey(plantType3);
				if (!flag3)
				{
					ShootingAlmanacPlant plant = __result.GetPlant(plantType3);
					bool flag4 = plant == null;
					if (!flag4)
					{
						Il2CppSystem.Collections.Generic.List<ShootingAlmanacBuff> list4 = CopyReadOnlyList(plant.Buffs);
						AddRegisteredAlmanacBuffs(plantType3, list4);
						__result.plants[plantType3] = new ShootingAlmanacPlant(plantType3, plant.Name, plant.Role, plant.IsTerminal && !GetRelatedPlants(plantType3).Any(), list4, plant.PortraitResourcePath);
					}
				}
			}
			foreach (KeyValuePair<PlantType, Class65> keyValuePair in Field0)
			{
				PlantType plantType4;
                Class65 @class;
				keyValuePair.Deconstruct(out plantType4, out @class);
				PlantType plantType5 = plantType4;
                Class65 class2 = @class;
				Il2CppSystem.Collections.Generic.List<ShootingAlmanacBuff> list5 = new Il2CppSystem.Collections.Generic.List<ShootingAlmanacBuff>();
				bool flag5 = class2.Prop5;
				if (flag5)
				{
					list5.Add(new ShootingAlmanacBuff(class2.Prop1 + ":damage", plantType5, "伤害强化", "按词条品质提高伤害。", Quality.random, 1000, "", false));
					list5.Add(new ShootingAlmanacBuff(class2.Prop1 + ":speed", plantType5, "攻速强化", "按词条品质提高攻击速度。", Quality.random, 50, "", false));
				}
				AddRegisteredAlmanacBuffs(plantType5, list5);
				__result.plants[plantType5] = new ShootingAlmanacPlant(plantType5, class2.Prop2, class2.Prop3, !GetRelatedPlants(plantType5).Any(), list5);
			}
		}

		// Token: 0x060001AF RID: 431 RVA: 0x000020B2 File Offset: 0x000002B2
		[HarmonyPrefix]
		[HarmonyPatch(typeof(ShootingAlmanacUnlocks), nameof(ShootingAlmanacUnlocks.IsRouteUnlocked))]
		private static void BeforeCheckRoute(ShootingAlmanacUnlocks __instance)
		{
			UnlockEvolvedRoutes(__instance);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x000020B2 File Offset: 0x000002B2
		[HarmonyPrefix]
		[HarmonyPatch(typeof(ShootingAlmanacUnlocks), nameof(ShootingAlmanacUnlocks.IsUpgradeUnlocked))]
		private static void BeforeCheckUpgrade(ShootingAlmanacUnlocks __instance)
		{
			UnlockEvolvedRoutes(__instance);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x000094B8 File Offset: 0x000076B8
		[HarmonyPostfix]
		[HarmonyPatch(typeof(ShootingAlmanacDirectory), nameof(ShootingAlmanacDirectory.GetPortrait))]
		private static void UseRegisteredPortrait(PlantType plantType, ref Sprite __result)
		{
			GameObject gameObject = null;
			bool flag = !Field0.ContainsKey(plantType) || __result != null || GameAPP.resourcesManager == null || !GameAPP.resourcesManager.plantPreviews.TryGetValue(plantType, out gameObject) || gameObject == null;
			if (!flag)
			{
				foreach (SpriteRenderer spriteRenderer in gameObject.GetComponentsInChildren<SpriteRenderer>(true))
				{
					bool flag2 = spriteRenderer.sprite != null;
					if (flag2)
					{
						__result = spriteRenderer.sprite;
						break;
					}
				}
			}
		}

		// Token: 0x02000031 RID: 49
		
		[Serializable]
		private sealed class Class81
		{
			// Token: 0x060001B4 RID: 436 RVA: 0x000020C7 File Offset: 0x000002C7
			internal PlantType GetBuffOwner(Class66 buff)
			{
				return buff.Prop1.Prop2;
			}

			// Token: 0x060001B5 RID: 437 RVA: 0x000020D4 File Offset: 0x000002D4
			internal IEnumerable<PlantType> GetRoutePlants(PlantType[] route)
			{
				return route.Take(route.Length - 1);
			}

			// Token: 0x04000083 RID: 131
			public static readonly Class81 Field0 = new Class81();

			// Token: 0x04000084 RID: 132
			public static Func<Class66, PlantType> Field1;

			// Token: 0x04000085 RID: 133
			public static Func<PlantType[], IEnumerable<PlantType>> Field2;
		}
	}

	// Token: 0x02000032 RID: 50
	
	[Serializable]
	private sealed class Class82
	{
		// Token: 0x060001B8 RID: 440 RVA: 0x00009590 File Offset: 0x00007790
		internal AdvBuff GetAdvBuffId(TacticData A_1)
		{
			return A_1.Prop1;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x000095A4 File Offset: 0x000077A4
		internal IEnumerable<TacticData> GetTacticBuffs(Class73 A_1)
		{
			return A_1.Prop4;
		}

		// Token: 0x060001BA RID: 442 RVA: 0x000095B8 File Offset: 0x000077B8
		internal (TacticData Definition, BaseBuff<AdvBuff> Buff) CreateTacticBuff(TacticData A_1)
		{
			return (A_1, CreateAdvBuff(A_1, false));
		}

		// Token: 0x060001BB RID: 443 RVA: 0x000095D4 File Offset: 0x000077D4
		internal (TacticData Definition, BaseBuff<AdvBuff> Buff) CreateTrialBuff(Class74 A_1)
		{
			return (A_1.Prop1, CreateAdvBuff(A_1.Prop1, true));
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00009590 File Offset: 0x00007790
		internal AdvBuff GetTrialAdvBuffId(TacticData A_1)
		{
			return A_1.Prop1;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x000095F8 File Offset: 0x000077F8
		internal bool Identity(bool A_1)
		{
			return A_1;
		}

		// Token: 0x04000086 RID: 134
		public static readonly Class82 Field0 = new Class82();

		// Token: 0x04000087 RID: 135
		public static Func<TacticData, AdvBuff> Field1;

		// Token: 0x04000088 RID: 136
		public static Func<Class73, IEnumerable<TacticData>> Field2;

		// Token: 0x04000089 RID: 137
		public static Func<TacticData, (TacticData Definition, BaseBuff<AdvBuff> Buff)> Field3;

		// Token: 0x0400008A RID: 138
		public static Func<Class74, (TacticData Definition, BaseBuff<AdvBuff> Buff)> Field4;

		// Token: 0x0400008B RID: 139
		public static Func<TacticData, AdvBuff> Field5;

		// Token: 0x0400008C RID: 140
		public static Func<bool, bool> Field6;
	}

	// Token: 0x02000033 RID: 51
	
	private sealed class Class83
	{
		// Token: 0x060001BF RID: 447 RVA: 0x0000961C File Offset: 0x0000781C
		internal bool IsDuplicateBuff(Class66 A_1)
		{
			return A_1.Prop1.Prop1 == this.Field0.Prop1 || (A_1.Prop1.Prop2 == this.Field0.Prop2 && A_1.Prop1.Prop3 == this.Field0.Prop3);
		}

		// Token: 0x0400008D RID: 141
		public Class64 Field0;
	}

	// Token: 0x02000034 RID: 52
	
	private sealed class Class84
	{
		// Token: 0x060001C1 RID: 449 RVA: 0x00009680 File Offset: 0x00007880
		internal bool RouteMatches(PlantType[] A_1)
		{
			return A_1.SequenceEqual(this.Field0);
		}

		// Token: 0x0400008E RID: 142
		public PlantType[] Field0;
	}

	// Token: 0x02000035 RID: 53
	
	private sealed class Class85
	{
		// Token: 0x060001C3 RID: 451 RVA: 0x0000969C File Offset: 0x0000789C
		internal bool RouteElementMatches(PlantType A_1, int A_2)
		{
			return A_1 == this.Field0[A_2];
		}

		// Token: 0x0400008F RID: 143
		public Il2CppSystem.Collections.Generic.List<PlantType> Field0;
	}
}
#endif