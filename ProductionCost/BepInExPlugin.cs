using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using Pathea.MachineNs;
using System.Reflection;

namespace ProductionCost
{
    [BepInPlugin("aedenthorn.ProductionCost", "Production Cost", "0.2.0")]
    public partial class BepInExPlugin : BaseUnityPlugin
    {
        private static BepInExPlugin context;

        public static ConfigEntry<bool> modEnabled;
        public static ConfigEntry<bool> isDebug;
        public static ConfigEntry<float> fuelCostMult;
        public static ConfigEntry<float> waterCostMult;
        public static ConfigEntry<float> manureCostMult;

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
            fuelCostMult = Config.Bind<float>("Options", "FuelCostMult", 0.5f, "Fuel cost multiplier");
            waterCostMult = Config.Bind<float>("Options", "WaterCostMult", 0.5f, "Water cost multiplier");
            manureCostMult = Config.Bind<float>("Options", "ManureCostMult", 0.5f, "Manure cost multiplier");

            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), null);

            Dbgl("Mod Loaded");
        }

        [HarmonyPatch(typeof(MachineFuelSupport), "ModifyPerMinuteCost")]
        static class MachineFuelSupport_ModifyPerMinuteCost_Patch
        {
            public static void Postfix(ref float cost)
            {
                if (!modEnabled.Value)
                    return;
                cost *= fuelCostMult.Value;
            }
        }

        [HarmonyPatch(typeof(MachineWaterSupport), "ModifyPerMinuteCost")]
        static class MachineWaterSupport_ModifyPerMinuteCost_Patch
        {
            public static void Postfix(ref float cost)
            {
                if (!modEnabled.Value)
                    return;
                cost *= waterCostMult.Value;
            }
        }

        [HarmonyPatch(typeof(MachineManureSupport), "ModifyPerMinuteCost")]
        static class MachineManureSupport_ModifyPerMinuteCost_Patch
        {
            public static void Postfix(ref float cost)
            {
                if (!modEnabled.Value)
                    return;
                cost *= manureCostMult.Value;
            }
        }
    }
}
