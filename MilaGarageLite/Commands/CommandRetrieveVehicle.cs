using Rocket.API;
using Rocket.Unturned.Player;
using SDG.Unturned;
using System;
using System.Collections.Generic;
using UnityEngine;
using MilaGarageLite.Models;
using System.Threading.Tasks;
using Logger = Rocket.Core.Logging.Logger;

namespace MilaGarageLite.Commands
{
    public class CommandRetrieveVehicle : IRocketCommand
    {
        private const float SPAWN_DISTANCE = 8.0f;
        private const float SPAWN_HEIGHT = 2.0f;

        public AllowedCaller AllowedCaller => AllowedCaller.Player;
        public string Name => "gr";
        public string Help => "Retrieve a vehicle from your garage.";
        public string Syntax => "<name>";
        public List<string> Aliases => new List<string> { "gretrieve" };
        public List<string> Permissions => new List<string> ();

        public async void Execute(IRocketPlayer caller, string[] command)
        {
            var player = (UnturnedPlayer)caller;
            var plugin = MilaGarageLite.Instance;

            if (plugin.GarageDatabase == null)
            {
                plugin.SendMessage(player, plugin.Translate("Plugin_Not_Ready"), Color.red);
                return;
            }

            VehicleInfo vehicleInfo = null;

            try
            {
                if (command.Length < 1)
                {
                    plugin.SendMessage(player, plugin.Translate("RetrieveUsage"), Color.red);
                    return;
                }
                string vehicleCustomName = string.Join(" ", command);

                vehicleInfo = await plugin.GarageDatabase.GetVehicleByNameAsync(player.Id, vehicleCustomName);
                if (vehicleInfo == null)
                {
                    plugin.SendMessage(player, plugin.Translate("RetrieveError_NotFound", vehicleCustomName), Color.red);
                    return;
                }

                if (!Guid.TryParse(vehicleInfo.VehicleAssetGUID, out Guid vehicleGUID) || Assets.find(vehicleGUID) == null)
                {
                    plugin.SendMessage(player, plugin.Translate("RetrieveError_InvalidAsset", vehicleInfo.VehicleAssetName), Color.red);
                    return;
                }
                VehicleAsset assetToSpawn = (VehicleAsset)Assets.find(vehicleGUID);

                if (!await plugin.GarageDatabase.RemoveVehicleAsync(player.Id, vehicleCustomName))
                {
                    throw new Exception("Failed to remove vehicle from database before spawning.");
                }

                Vector3 spawnPosition = GetSafeSpawnPosition(player, out Quaternion spawnRotation);
                if (spawnPosition == Vector3.zero)
                {
                    plugin.SendMessage(player, plugin.Translate("RetrieveError_NoSurface"), Color.red);
                    await plugin.GarageDatabase.AddVehicleAsync(vehicleInfo);
                    return;
                }

                if (Physics.CheckBox(spawnPosition + Vector3.up, new Vector3(3, 3, 3), spawnRotation, RayMasks.VEHICLE | RayMasks.BARRICADE | RayMasks.STRUCTURE))
                {
                    plugin.SendMessage(player, plugin.Translate("RetrieveError_Obstructed"), Color.red);
                    await plugin.GarageDatabase.AddVehicleAsync(vehicleInfo);
                    return;
                }

                MilaGarageLite.VehicleToSpawnInfo = vehicleInfo;
                InteractableVehicle spawnedVehicle = VehicleManager.spawnLockedVehicleForPlayerV2(assetToSpawn, spawnPosition, spawnRotation, player.Player, vehicleInfo.PaintColor);

                if (spawnedVehicle == null)
                {
                    plugin.SendMessage(player, plugin.Translate("RetrieveError_SpawnFailed"), Color.red);
                    await plugin.GarageDatabase.AddVehicleAsync(vehicleInfo);
                    return;
                }

                if (vehicleInfo.Items != null)
                {
                    foreach (var itemInfo in vehicleInfo.Items)
                    {
                        Item newItem = new Item(itemInfo.ItemID, itemInfo.Amount, itemInfo.Quality, itemInfo.State);
                        spawnedVehicle.trunkItems.addItem(itemInfo.Pos_X, itemInfo.Pos_Y, itemInfo.Rotation, newItem);
                    }
                }

                plugin.StartCoroutine(plugin.RestoreBarricadesAndItemsCoroutine(spawnedVehicle, vehicleInfo));

                plugin.SendMessage(player, plugin.Translate("RetrieveSuccess", vehicleCustomName), Color.green);
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, $"An error occurred executing /gr for {player.DisplayName}");
                plugin.SendMessage(player, plugin.Translate("Error_Internal"), Color.red);

                if (vehicleInfo != null)
                {
                    await plugin.GarageDatabase.AddVehicleAsync(vehicleInfo);
                }
            }
        }

        private Vector3 GetSafeSpawnPosition(UnturnedPlayer player, out Quaternion spawnRotation)
        {
            Transform playerTransform = player.Player.transform;
            spawnRotation = playerTransform.rotation * Quaternion.Euler(0, 180, 0);

            Vector3 rayOrigin = playerTransform.position + (playerTransform.forward * SPAWN_DISTANCE) + (Vector3.up * SPAWN_HEIGHT);
            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, 40f, RayMasks.GROUND | RayMasks.ENVIRONMENT | RayMasks.LARGE | RayMasks.MEDIUM))
            {
                return hit.point + Vector3.up * 0.5f;
            }
            return Vector3.zero;
        }
    }
}