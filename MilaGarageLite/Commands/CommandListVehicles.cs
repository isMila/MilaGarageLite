using Rocket.API;
using Rocket.Unturned.Player;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using MilaGarageLite.Models;
using System;
using System.Threading.Tasks;
using SDG.Unturned;
using Logger = Rocket.Core.Logging.Logger;

namespace MilaGarageLite.Commands
{
    public class CommandListVehicles : IRocketCommand
    {
        public AllowedCaller AllowedCaller => AllowedCaller.Player;
        public string Name => "garages";
        public string Help => "Displays a list of your saved vehicles.";
        public string Syntax => "[page]";
        public List<string> Aliases => new List<string> { "garage", "glist" };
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

            try
            {
                var playerVehicles = await plugin.GarageDatabase.GetVehiclesForPlayerAsync(player.Id);

                if (playerVehicles.Count == 0)
                {
                    plugin.SendMessage(player, plugin.Translate("GarageList_None"), Color.yellow);
                    return;
                }

                int vehiclesPerPage = plugin.Configuration.Instance.General.VehiclesPerPageInList;
                int totalPages = (int)Math.Ceiling((double)playerVehicles.Count / vehiclesPerPage);
                int currentPage = 1;

                if (command.Length > 0 && (!int.TryParse(command[0], out currentPage) || currentPage < 1 || currentPage > totalPages))
                {
                    plugin.SendMessage(player, plugin.Translate("Invalid_Page"), Color.red);
                    return;
                }

                var vehiclesToShow = playerVehicles.Skip((currentPage - 1) * vehiclesPerPage).Take(vehiclesPerPage);

                plugin.SendMessage(player, plugin.Translate("GarageList_Header", currentPage, totalPages), Color.cyan);

                foreach (var vehicleInfo in vehiclesToShow)
                {
                    string message = plugin.Translate("GarageList_ItemFormat", vehicleInfo.Name, vehicleInfo.VehicleAssetName);
                    ChatManager.serverSendMessage($"<color=#00FFFF>[MilaGarageLite]</color> {message}", Color.white, null, player.SteamPlayer(), EChatMode.SAY, MilaGarageLite.ChatIconURL, true);
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, $"An error occurred executing /garages for {player.DisplayName}");
                plugin.SendMessage(player, plugin.Translate("Error_Internal"), Color.red);
            }
        }
    }
}