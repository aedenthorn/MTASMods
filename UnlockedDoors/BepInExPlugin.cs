using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using Pathea;
using Pathea.FrameworkNs;
using Pathea.InfoTip;
using Pathea.ScenarioNs;
using Pathea.SceneInfoNs;
using System;
using System.Collections;
using System.Reflection;

namespace UnlockedDoors
{
    [BepInPlugin("aedenthorn.UnlockedDoors", "Unlocked Doors", "0.2.0")]
    public partial class BepInExPlugin : BaseUnityPlugin
    {
        private static BepInExPlugin context;

        public static ConfigEntry<bool> modEnabled;
        public static ConfigEntry<bool> isDebug;
        public static ConfigEntry<bool> unlockPrivateDoors;
        public static ConfigEntry<bool> unlockScheduleDoors;

        //public static ConfigEntry<int> nexusID;

        public static void Dbgl(string str = "", LogLevel logLevel = LogLevel.Debug)
        {
            if (isDebug.Value)
                context.Logger.Log(logLevel, str);
        }
        public void Awake()
        {

            context = this;
            modEnabled = Config.Bind<bool>("General", "Enabled", true, "Enable this mod");
            isDebug = Config.Bind<bool>("General", "IsDebug", true, "Enable debug logs");
            unlockPrivateDoors = Config.Bind<bool>("Options", "UnlockPrivateDoors", true, "Unlock interior private doors");
            unlockScheduleDoors = Config.Bind<bool>("Options", "UnlockScheduleDoors", true, "Unlock exterior doors that have schedules");

            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), null);

            Dbgl("Mod Loaded");
        }

        [HarmonyPatch(typeof(Portal), "OnInteract")]
        static class Portal_OnInteract_Patch
        {
            public static bool Prefix(Portal __instance, ActionInfoGaming actionInfo)
            {
                if (!modEnabled.Value || actionInfo.ActionName != "ChangeScene" || !unlockScheduleDoors.Value)
                    return true;
                Dbgl("Unlocking door " + __instance.name);
                SceneExtranceInst infoByName = Module<SceneInfoMgr>.Self.GetInfoByName<SceneExtranceInst>((string)AccessTools.Property(typeof(Portal), "curExtranceName").GetValue(__instance));
                AdditiveScene scene = infoByName.exitArea.scene;
                Singleton<CoroutineMgr>.Instance.StartCoroutine((IEnumerator)AccessTools.Method(typeof(Portal), "GoToScenario").Invoke(__instance, new object[] { scene, infoByName }));
                return false;
            }
        }
        [HarmonyPatch(typeof(AutoDoor), "CheckSocialLevel")]
        static class AutoDoor_CheckSocialLevel_Patch
        {
            public static bool Prefix(AutoDoor __instance, ref bool __result)
            {
                if (!modEnabled.Value || !unlockPrivateDoors.Value)
                    return true;
                Dbgl("Checking social level for door " + __instance.name);
                __result = true;
                return false;
            }
        }
        [HarmonyPatch(typeof(AutoDoorCondition_Favor), "IsOk")]
        static class AutoDoorCondition_Favor_IsOk_Patch
        {
            public static bool Prefix(AutoDoorCondition_Favor __instance, ref bool __result)
            {
                if (!modEnabled.Value || !unlockPrivateDoors.Value)
                    return true;
                Dbgl("Checking social level for favor condition");
                __result = true;
                return false;
            }
        }

        [HarmonyPatch(typeof(AutoDoorCondition_DateTime), "IsOk")]
        static class AutoDoorCondition_DateTime_IsOk_Patch
        {
            public static bool Prefix(AutoDoorCondition_DateTime __instance, ref bool __result)
            {
                if (!modEnabled.Value || !unlockScheduleDoors.Value)
                    return true;
                Dbgl("Checking social level for date/time condition");
                __result = true;
                return false;
            }
        }

        [HarmonyPatch(typeof(AutoDoorCondition_DayTime), "IsOk")]
        static class AutoDoorCondition_DayTime_IsOk_Patch
        {
            public static bool Prefix(AutoDoorCondition_DayTime __instance, ref bool __result)
            {
                if (!modEnabled.Value || !unlockScheduleDoors.Value)
                    return true;
                Dbgl("Checking social level for day/time condition");
                __result = true;
                return false;
            }
        }

    }
}
