using Rocket.API;
using Rocket.Unturned.Player;
using SDG.Unturned;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using MilaGarageLite.Models;
using MilaGarageLite.Utils;
using System.Threading.Tasks;
using Logger = Rocket.Core.Logging.Logger;

namespace MilaGarageLite.Commands
{
    public class CommandAddVehicle : IRocketCommand
    {
        public AllowedCaller AllowedCaller => AllowedCaller.Player;
        public string Name => "gadd";
        public string Help => "Save the vehicle you're looking at to your garage.";
        public string Syntax => "<name>";
        public List<string> Aliases => new List<string> { "garageadd" };
        public List<string> Permissions => new List<string>();

        public async void Execute(IRocketPlayer caller, string[] command)
        {
            var player = (UnturnedPlayer)caller;
            var plugin = MilaGarageLite.Instance;

            if (plugin.GarageDatabase == null)
            {
                plugin.SendMessage(player, plugin.Translate("Plugin_Not_Ready"), Color.red);
                return;
            }

            try
            {
                if (command.Length < 1)
                {
                    plugin.SendMessage(player, plugin.Translate("AddUsage"), Color.red);
                    return;
                }
                string vehicleCustomName = string.Join(" ", command);

                var playerVehicles = await plugin.GarageDatabase.GetVehiclesForPlayerAsync(player.Id);
                int maxSlots = PermissionHelper.GetMaxSlotsForPlayer(player);

                if (playerVehicles.Count >= maxSlots)
                {
                    plugin.SendMessage(player, plugin.Translate("AddError_MaxVehicles", maxSlots), Color.red);
                    return;
                }

                if (playerVehicles.Any(v => v.Name.Equals(vehicleCustomName, StringComparison.InvariantCultureIgnoreCase)))
                {
                    plugin.SendMessage(player, plugin.Translate("AddError_NameExists"), Color.red);
                    return;
                }

                RaycastInfo raycast = DamageTool.raycast(new Ray(player.Player.look.aim.position, player.Player.look.aim.forward), 10f, RayMasks.VEHICLE);
                if (raycast.vehicle == null)
                {
                    plugin.SendMessage(player, plugin.Translate("AddError_NoVehicle"), Color.red);
                    return;
                }

                if (!raycast.vehicle.isLocked || raycast.vehicle.lockedOwner != player.CSteamID)
                {
                    plugin.SendMessage(player, plugin.Translate("AddError_NotOwner"), Color.red);
                    return;
                }

                var vehicleInfo = new VehicleInfo
                {
                    PlayerId = player.Id,
                    Name = vehicleCustomName,
                    VehicleID = VehicleVariantHelper.GetBaseId(raycast.vehicle.asset.id),
                    VehicleAssetGUID = raycast.vehicle.asset.GUID.ToString(),
                    VehicleAssetName = raycast.vehicle.asset.vehicleName,
                    VehicleHealth = raycast.vehicle.health,
                    VehicleBattery = raycast.vehicle.batteryCharge,
                    VehicleFuel = raycast.vehicle.fuel,
                    PaintColor = raycast.vehicle.PaintColor,
                    TireAliveMask = raycast.vehicle.tireAliveMask,
                    Items = new List<VehicleItem>(),
                    Barricades = new List<VehicleBarricade>()
                };

                var trunkItems = raycast.vehicle.trunkItems;
                for (byte i = 0; i < trunkItems.getItemCount(); i++)
                {
                    var jar = trunkItems.getItem(i);
                    vehicleInfo.Items.Add(new VehicleItem { ItemID = jar.item.id, Pos_X = jar.x, Pos_Y = jar.y, Rotation = jar.rot, Amount = jar.item.amount, Quality = jar.item.quality, State = jar.item.state });
                }
                trunkItems.clear();

                VehicleBarricadeRegion vehicleRegion = BarricadeManager.findRegionFromVehicle(raycast.vehicle);
                if (vehicleRegion != null)
                {
                    foreach (var drop in vehicleRegion.drops.ToList())
                    {
                        var data = drop.GetServersideData();
                        if (data?.barricade == null) continue;

                        var barricadeModel = new VehicleBarricade
                        {
                            ItemID = drop.asset.id,
                            Position = raycast.vehicle.transform.InverseTransformPoint(drop.model.position),
                            Rotation = Quaternion.Inverse(raycast.vehicle.transform.rotation) * drop.model.rotation,
                            Items = new List<VehicleItem>(),
                            Health = data.barricade.health,
                            State = data.barricade.state
                        };

                        if (drop.interactable is InteractableStorage storage)
                        {
                            for (byte i = 0; i < storage.items.getItemCount(); i++)
                            {
                                var jar = storage.items.getItem(i);
                                barricadeModel.Items.Add(new VehicleItem { ItemID = jar.item.id, Pos_X = jar.x, Pos_Y = jar.y, Rotation = jar.rot, Amount = jar.item.amount, Quality = jar.item.quality, State = jar.item.state });
                            }
                            storage.items.clear();
                        }
                        vehicleInfo.Barricades.Add(barricadeModel);

                        if (BarricadeManager.tryGetRegion(drop.model, out byte x, out byte y, out ushort plant, out _))
                        {
                            BarricadeManager.destroyBarricade(drop, x, y, plant);
                        }
                    }
                }

                await plugin.GarageDatabase.AddVehicleAsync(vehicleInfo);
                VehicleManager.askVehicleDestroy(raycast.vehicle);
                plugin.SendMessage(player, plugin.Translate("AddSuccess", vehicleInfo.VehicleAssetName, vehicleInfo.Name), Color.green);
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, $"An error occurred executing /gadd for {player.DisplayName}");
                plugin.SendMessage(player, plugin.Translate("Error_Internal"), Color.red);
            }
        }
    }
}