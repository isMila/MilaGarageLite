using HarmonyLib;
using SDG.Unturned;
using System;
using UnityEngine;

namespace MilaGarageLite.HarmonyPatches
{
    [HarmonyPatch(typeof(VehicleManager))]
    public static class Patch_VehicleManager
    {
        [HarmonyPatch("spawnLockedVehicleForPlayerV2", new Type[] { typeof(VehicleAsset), typeof(Vector3), typeof(Quaternion), typeof(Player), typeof(Color32) })]
        [HarmonyPostfix]
        public static void Postfix_SpawnLockedVehicle(ref InteractableVehicle __result)
        {
            var savedInfo = MilaGarageLite.VehicleToSpawnInfo;
            if (savedInfo == null || __result == null)
                return;

            __result.health = savedInfo.VehicleHealth;
            __result.fuel = savedInfo.VehicleFuel;
            __result.batteryCharge = savedInfo.VehicleBattery;

            VehicleManager.sendVehicleHealth(__result, savedInfo.VehicleHealth);
            VehicleManager.sendVehicleFuel(__result, savedInfo.VehicleFuel);
            VehicleManager.sendVehicleBatteryCharge(__result, savedInfo.VehicleBattery);
            VehicleManager.sendVehicleTireAliveMask(__result, savedInfo.TireAliveMask);

            MilaGarageLite.VehicleToSpawnInfo = null;
        }
    }
}