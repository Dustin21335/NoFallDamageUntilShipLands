using GameNetcodeStuff;
using HarmonyLib;

namespace NoFallDamageUntilShipLands.Patches
{
    [HarmonyPatch(typeof(PlayerControllerB))]
    internal static class PlayerControllerBPatches
    {
        // ReSharper disable once InconsistentNaming
        [HarmonyPatch("PlayerHitGroundEffects"), HarmonyPrefix]
        public static void PlayerHitGroundEffects(PlayerControllerB __instance)
        {
            if (Plugin.ConfigEnabled.Value && !Plugin.ShipLanded) __instance.takingFallDamage = false;
        }
    }
}
