using Rocket.API;
using Rocket.Unturned.Player;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using MilaGarageLite.Utils;
using Logger = Rocket.Core.Logging.Logger;
using SDG.Unturned;

namespace MilaGarageLite.Commands
{
    public class CommandGarageAdmin : IRocketCommand
    {
        public AllowedCaller AllowedCaller => AllowedCaller.Both;
        public string Name => "gadmin";
        public string Help => "Administration commands for MilaGarageLite.";
        public string Syntax => "<list|wipe> <player>";
        public List<string> Aliases => new List<string>();
        public List<string> Permissions => new List<string>();

        public async void Execute(IRocketPlayer caller, string[] command)
        {
            var plugin = MilaGarageLite.Instance;

            if (command.Length < 2)
            {
                SendMessage(caller, plugin.Translate("AdminUsage"), Color.red);
                return;
            }

            string subCommand = command[0].ToLower();
            string targetIdentifier = command[1];

            string targetPlayerId = PlayerHelper.FindPlayerId(targetIdentifier);
            if (string.IsNullOrEmpty(targetPlayerId))
            {
                SendMessage(caller, plugin.Translate("AdminPlayerNotFound"), Color.red);
                return;
            }

            try
            {
                switch (subCommand)
                {
                    case "list":
                        await ExecuteListAsync(caller, targetPlayerId, targetIdentifier);
                        break;

                    case "wipe":
                        await ExecuteWipeAsync(caller, targetPlayerId, targetIdentifier);
                        break;

                    default:
                        SendMessage(caller, plugin.Translate("AdminUsage"), Color.red);
                        break;
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, $"An error occurred executing /gadmin for {caller.DisplayName} on target {targetIdentifier}");
                SendMessage(caller, plugin.Translate("Error_Internal"), Color.red);
            }
        }

        private async Task ExecuteListAsync(IRocketPlayer caller, string targetPlayerId, string originalIdentifier)
        {
            var plugin = MilaGarageLite.Instance;
            var vehicles = await plugin.GarageDatabase.GetVehiclesForPlayerAsync(targetPlayerId);

            if (vehicles.Count == 0)
            {
                SendMessage(caller, plugin.Translate("AdminList_None", originalIdentifier), Color.yellow);
                return;
            }

            SendMessage(caller, plugin.Translate("AdminList_Header", originalIdentifier), Color.cyan);
            foreach (var v in vehicles)
            {
                SendMessage(caller, plugin.Translate("AdminList_ItemFormat", v.Name, v.VehicleAssetName, v.VehicleID), Color.white);
            }
        }

        private async Task ExecuteWipeAsync(IRocketPlayer caller, string targetPlayerId, string originalIdentifier)
        {
            var plugin = MilaGarageLite.Instance;
            bool success = await plugin.GarageDatabase.WipePlayerDataAsync(targetPlayerId);

            if (success)
            {
                SendMessage(caller, plugin.Translate("AdminWipeSuccess", originalIdentifier), Color.green);
            }
            else
            {
                SendMessage(caller, plugin.Translate("AdminList_None", originalIdentifier), Color.yellow);
            }
        }

        private void SendMessage(IRocketPlayer caller, string message, Color color)
        {
            if (caller is UnturnedPlayer player)
            {
                MilaGarageLite.Instance.SendMessage(player, message, color);
            }
            else
            {
                Logger.Log(message);
            }
        }
    }
}