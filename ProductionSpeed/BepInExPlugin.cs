using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using Pathea;
using Pathea.FrameworkNs;
using Pathea.HomeNs;
using Pathea.MachineNs;
using Pathea.Plants;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace ProductionSpeed
{
    [BepInPlugin("aedenthorn.ProductionSpeed", "Production Speed", "0.2.0")]
    public partial class BepInExPlugin : BaseUnityPlugin
    {
        private static BepInExPlugin context;

        public static ConfigEntry<bool> modEnabled;
        public static ConfigEntry<bool> isDebug;
        public static ConfigEntry<bool> realTime;
        public static ConfigEntry<float> speedMult;
        public static bool fakeSleep;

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
            realTime = Config.Bind<bool>("General", "RealTime", false, "Use real time instead of game time");
            speedMult = Config.Bind<float>("Options", "SpeedMult", 2, "Speed multiplier");

            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), null);

            Dbgl("Mod Loaded");
        }

        [HarmonyPatch(typeof(MachineProductQueue), nameof(MachineProductQueue.Work))]
        static class MachineProductQueue_Work_Patch
        {
            public static void Prefix(ref float minutes)
            {
                if (!modEnabled.Value)
                    return;
                minutes *= speedMult.Value;
            }
        }

        [HarmonyPatch(typeof(MachineModule), "Update")]
        static class MachineModule_Update_Patch
        {
            public static bool Prefix(MachineModule __instance, List<MachineBase> ___machines)
            {
                if (!modEnabled.Value || !realTime.Value)
                    return true;
                var time = Time.deltaTime * speedMult.Value;
                foreach (MachineBase machineBase in ___machines)
                {
                    machineBase.Update(time);
                }
                Module<PlantManager>.Self.UpdateFragment(time);
                Singleton<PlantWaterManager>.Instance.UpdateFragment(time);
                return false;
            }
        }
    }
}
