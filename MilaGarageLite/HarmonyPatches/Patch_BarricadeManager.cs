using HarmonyLib;
using MilaGarageLite.Components;
using SDG.Unturned;
using System;
using UnityEngine;

namespace MilaGarageLite.HarmonyPatches
{
    [HarmonyPatch(typeof(BarricadeManager))]
    public static class Patch_BarricadeManager
    {
        [HarmonyPatch("dropBarricade", new Type[] { typeof(Barricade), typeof(Transform), typeof(Vector3), typeof(float), typeof(float), typeof(float), typeof(ulong), typeof(ulong) })]
        [HarmonyPostfix]
        public static void Postfix_DropBarricade(Transform __result)
        {
            if (MilaGarageLite.BarricadeSpawnData == null || __result == null) return;

            BarricadeDrop barricadeDrop = BarricadeManager.FindBarricadeByRootTransform(__result);
            if (barricadeDrop == null) return;

            var initializer = barricadeDrop.model.gameObject.AddComponent<MilaBarricadeInitializer>();
            initializer.ParentVehicle = MilaGarageLite.BarricadeSpawnData.Item1;
            initializer.SavedBarricadeInfo = MilaGarageLite.BarricadeSpawnData.Item2;
            initializer.TheBarricadeDrop = barricadeDrop;
        }
    }
}