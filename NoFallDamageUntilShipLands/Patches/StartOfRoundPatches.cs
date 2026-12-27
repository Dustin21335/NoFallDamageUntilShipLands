using HarmonyLib;

namespace NoFallDamageUntilShipLands.Patches
{
    [HarmonyPatch(typeof(StartOfRound))]
    internal static class StartOfRoundPatches
    {
        [HarmonyPatch("StartGame"), HarmonyPostfix]
        private static void StartGamePostfix()
        {
            Plugin.ShipLanded = false;
        }

        [HarmonyPatch("OnShipLandedMiscEvents"), HarmonyPostfix]
        private static void OnShipLandedMiscEventsPostfix()
        {
            Plugin.ShipLanded = true;
        }

        [HarmonyPatch("ShipHasLeft"), HarmonyPostfix]
        private static void ShipHasLeftPostfix()
        {
            Plugin.ShipLanded = false;
        }
    }
}