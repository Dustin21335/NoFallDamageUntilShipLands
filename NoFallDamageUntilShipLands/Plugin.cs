using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace NoFallDamageUntilShipLands
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        internal new static ManualLogSource Logger { get; private set; }

        internal static ConfigEntry<bool> ConfigEnabled { get; private set; }

        internal static bool ShipLanded { get; set; }

        private void Awake()
        {
            Logger = base.Logger;
            ConfigEnabled = Config.Bind("General", "Enabled", true, "Enable or disable the mod.");
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), MyPluginInfo.PLUGIN_GUID);
            Logger.LogInfo($"{MyPluginInfo.PLUGIN_NAME} is loaded!");
        }
    }
}
