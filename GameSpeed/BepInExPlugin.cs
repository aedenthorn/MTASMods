using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using Pathea;
using Pathea.FrameworkNs;
using Pathea.InfoTip;
using Pathea.OptionNs;
using Pathea.SleepNs;
using Pathea.TimeNs;
using Pathea.UISystemV2.UI;
using Pathea.UISystemV2.UIControl;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace GameSpeed
{
    [BepInPlugin("aedenthorn.GameSpeed", "Game Speed", "0.2.0")]
    public partial class BepInExPlugin : BaseUnityPlugin
    {
        private static BepInExPlugin context;

        public static ConfigEntry<bool> modEnabled;
        public static ConfigEntry<bool> isDebug;
        public static ConfigEntry<KeyCode> pauseKey;
        public static ConfigEntry<KeyCode> increaseKey;
        public static ConfigEntry<KeyCode> decreaseKey;
        public static ConfigEntry<KeyCode> modKey;
        public static ConfigEntry<KeyCode> backKey;
        public static ConfigEntry<KeyCode> forwardKey;
        public static ConfigEntry<string> pauseMessage;
        public static ConfigEntry<string> timeMessage;
        public static ConfigEntry<bool> paused;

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
            paused = Config.Bind<bool>("ZToggle", "IsPaused", false, "Time paused");
            pauseKey = Config.Bind<KeyCode>("Options", "PauseKey", KeyCode.Pause, "Key to press to toggle pause.");
            increaseKey = Config.Bind<KeyCode>("Options", "IncreaseKey", KeyCode.Equals, "Key to press to increase speed.");
            decreaseKey = Config.Bind<KeyCode>("Options", "DecreaseKey", KeyCode.Minus, "Key to press to decrease speed.");
            //backKey = Config.Bind<KeyCode>("Options", "BackKey", KeyCode.LeftBracket, "Key to press to go back one hour.");
            //forwardKey = Config.Bind<KeyCode>("Options", "ForwardKey", KeyCode.RightBracket, "Key to press to go forward one hour.");
            pauseMessage = Config.Bind<string>("Options", "PauseMessage", "Time paused: {0}", "Message to display when toggling pause.");
            timeMessage = Config.Bind<string>("Options", "TimeMessage", "Time scale: {0}x", "Message to display when changing time scale.");
            modKey = Config.Bind<KeyCode>("Options", "ModKey", KeyCode.LeftShift, "Modifier key to increase change rate.");

            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), null);

            Dbgl("Mod Loaded");
        }

        [HarmonyPatch(typeof(OptionPartControl), nameof(OptionPartControl.RefreshUI))]
        static class OptionPartControl_RefreshUI_Patch
        {
            public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                Dbgl("Transpiling OptionPartControl.RefreshUI");
                List<CodeInstruction> codes = instructions.ToList();
                for(int i = 0; i < codes.Count; i++)
                {
                    if (i < codes.Count - 3 && codes[i].operand is FieldInfo fi && fi == AccessTools.Field(typeof(OptionPartUI), nameof(OptionPartUI.timeScale)) && codes[i + 3].operand != null && codes[i + 3].operand is MethodInfo && (MethodInfo)codes[i + 3].operand == AccessTools.Method(typeof(OptionSliderValueElement), nameof(OptionSliderValueElement.SetMinMax)))
                    {
                        codes[i + 1].operand = 0f;
                        codes[i + 2].operand = 10f;
                    }
                }
                return codes.AsEnumerable();
            }
        }
        [HarmonyPatch(typeof(TimeModule), nameof(TimeModule.IsTimePaused))]
        [HarmonyPatch(MethodType.Getter)]
        static class TimeModule_IsTimePaused_Patch
        {
            public static bool Prefix(ref bool __result)
            {
                if (!modEnabled.Value || !paused.Value)
                    return true;
                __result = true;
                return false;
            }
        }

        [HarmonyPatch(typeof(TimeModule), "Update")]
        static class TimeModule_Update_Patch
        {
            public static void Prefix()
            {
                if (!modEnabled.Value)
                    return;
                if (Input.GetKeyDown(pauseKey.Value))
                {
                    paused.Value = !paused.Value;
                    InfoTipMgr.Instance.SendCustomImageTip(string.Format(pauseMessage.Value, paused.Value), CustomSpritePreset.CalendarRemind);
                }
                float increase = 0;
                if (Input.GetKeyDown(increaseKey.Value))
                {
                    increase = 0.1f;
                }
                else if (Input.GetKeyDown(decreaseKey.Value))
                {
                    increase = -0.1f;
                }
                else
                {
                    return;
                }
                var mod = Input.GetKey(modKey.Value);
                float scale = OptionMgr.Instance.GetTimeScale();
                float newSpeed = scale;
                if(mod)
                {
                    newSpeed = increase > 0 ? Mathf.CeilToInt(scale + 0.1f) : Mathf.FloorToInt(scale - 0.1f);
                }
                else
                {
                    newSpeed = scale + increase;
                }
                newSpeed = Mathf.Clamp(Mathf.RoundToInt(newSpeed * 10f) / 10f, 0f, 10f);
                OptionMgr.Instance.SetTimeScale(newSpeed); 
                InfoTipMgr.Instance.SendCustomImageTip(string.Format(timeMessage.Value, newSpeed), CustomSpritePreset.CalendarRemind);
            }
        }
    }
}
