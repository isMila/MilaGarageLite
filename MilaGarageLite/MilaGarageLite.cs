using HarmonyLib;
using MilaGarageLite.Components;
using MilaGarageLite.Data;
using MilaGarageLite.Models;
using MilaGarageLite.Services;
using Rocket.API.Collections;
using Rocket.Core.Plugins;
using Rocket.Unturned.Player;
using SDG.Unturned;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using Logger = Rocket.Core.Logging.Logger;

namespace MilaGarageLite
{
    public class MilaGarageLite : RocketPlugin<MilaGarageLiteConfiguration>
    {
        public static MilaGarageLite Instance { get; private set; }
        public GarageDatabase GarageDatabase { get; private set; }
        public Harmony HarmonyInstance { get; private set; }

        public static VehicleInfo VehicleToSpawnInfo = null;
        public static Tuple<InteractableVehicle, VehicleBarricade> BarricadeSpawnData = null;

        public const string ChatIconURL = "https://imgur.com/LK914gE.png";

        protected override void Load()
        {
            Instance = this;

            HarmonyInstance = new Harmony("com.milagarage.lite.patch");
            HarmonyInstance.PatchAll();

            _ = InitializePluginAsync();

            Logger.Log("");
            Logger.Log("=============================================", ConsoleColor.Yellow);
            Logger.Log("      ███╗   ███╗", ConsoleColor.Magenta);
            Logger.Log("      ████╗ ████║", ConsoleColor.Magenta);
            Logger.Log("      ██╔████╔██║", ConsoleColor.Magenta);
            Logger.Log("      ██║╚██╔╝██║", ConsoleColor.Magenta);
            Logger.Log("      ██║ ╚═╝ ██║", ConsoleColor.Magenta);
            Logger.Log("      ╚═╝     ╚═╝", ConsoleColor.Magenta);
            Logger.Log("---------------------------------------------", ConsoleColor.Yellow);
            Logger.Log($"      Plugin: {Name}", ConsoleColor.White);
            Logger.Log("      Created by: Mila", ConsoleColor.White);
            Logger.Log($"      Version: {Assembly.GetName().Version}", ConsoleColor.White);
            Logger.Log("=============================================", ConsoleColor.Yellow);
        }

        private async Task InitializePluginAsync()
        {
            Logger.Log("Using data provider: LiteDB (Optimized)");

            var dataProvider = new LiteDbDataProvider();
            GarageDatabase = new GarageDatabase(dataProvider);
            await GarageDatabase.InitializeAsync();

            Logger.Log($"[{Name}] has been loaded and is ready!");
        }

        protected override void Unload()
        {
            HarmonyInstance?.UnpatchAll(HarmonyInstance.Id);

            UnloadAsync().GetAwaiter().GetResult();

            Instance = null;
            Logger.Log($"[{Name}] has been unloaded.");
        }

        private async Task UnloadAsync()
        {
            if (GarageDatabase != null && GarageDatabase.DataProvider is IDisposable disposableProvider)
            {
                await GarageDatabase.SaveAsync();
                disposableProvider.Dispose();
                Logger.Log("Database connection closed properly.");
            }
        }

        public override TranslationList DefaultTranslations => new TranslationList
{
    { "Plugin_Not_Ready", "[!] The plugin is initializing, please wait a few seconds." },
    { "Error_Internal", "[!] An internal error has occurred. Please contact an administrator." },

    { "AddUsage", "[?] Usage: /gadd <name>" },
    { "AddError_NoVehicle", "[!] You are not looking at a vehicle." },
    { "AddError_NotLocked", "[!] You must lock the vehicle to save it." },
    { "AddError_NotOwner", "[!] You are not the owner of this vehicle." },
    { "AddError_MaxVehicles", "[!] You have reached the saved vehicle limit ({0})." },
    { "AddError_NameExists", "[!] You already have a vehicle saved with that name." },
    { "AddSuccess", "[+] Vehicle '{0}' saved as '{1}'." },

    { "RetrieveUsage", "[?] Usage: /gr <name>" },
    { "RetrieveError_NotFound", "[!] No vehicle was found with the name '{0}'." },
    { "RetrieveError_SpawnFailed", "[!] Error: The vehicle could not be spawned. It has been returned to your garage." },
    { "RetrieveError_InvalidAsset", "[!] Error: The vehicle asset '{0}' no longer exists or is corrupt." },
    { "RetrieveError_Obstructed", "[!] The spawn area is obstructed. Try in a clearer area." },
    { "RetrieveError_NoSurface", "[!] No safe surface was found to spawn the vehicle. Look for a flatter place." },
    { "RetrieveSuccess", "[+] Vehicle '{0}' retrieved." },

    { "GarageList_None", "[i] You have no saved vehicles." },
    { "GarageList_Header", "[i] --- Your Saved Vehicles (Page {0}/{1}) ---" },
    { "GarageList_ItemFormat", "- {0} (Type: {1})" },
    { "Invalid_Page", "[!] Invalid page number." },

    { "AdminUsage", "Usage: /gadmin <wipe|list> <player>" },
    { "AdminPlayerNotFound", "[!] Player not found (try with their SteamID64)." },
    { "AdminWipeUsage", "Usage: /gadmin wipe <player/steamId>" },
    { "AdminWipeSuccess", "[+] Player {0}'s garage successfully wiped." },
    { "AdminListUsage", "Usage: /gadmin list <player/steamId>" },
    { "AdminList_None", "Player {0} has no saved vehicles." },
    { "AdminList_Header", "--- Garage of {0} ---" },
    { "AdminList_ItemFormat", "- {0} (Type: {1}, ID: {2})" }
};

        public IEnumerator RestoreBarricadesAndItemsCoroutine(InteractableVehicle vehicle, VehicleInfo savedInfo)
        {
            const int BARRICADES_PER_TICK = 5;

            if (savedInfo.Barricades == null || !savedInfo.Barricades.Any())
                yield break;

            yield return null;

            int barricadesProcessedThisTick = 0;
            foreach (var vehicleBarricadeInfo in savedInfo.Barricades)
            {
                if (!(Assets.find(EAssetType.ITEM, vehicleBarricadeInfo.ItemID) is ItemBarricadeAsset asset)) continue;

                try
                {
                    MilaGarageLite.BarricadeSpawnData = new Tuple<InteractableVehicle, VehicleBarricade>(vehicle, vehicleBarricadeInfo);

                    Barricade barricadeToDrop = new Barricade(asset, vehicleBarricadeInfo.Health, vehicleBarricadeInfo.State);

                    BarricadeManager.dropBarricade(
                        barricadeToDrop,
                        vehicle.transform,
                        Vector3.zero, 0f, 0f, 0f,
                        vehicle.lockedOwner.m_SteamID,
                        vehicle.lockedGroup.m_SteamID
                    );
                }
                finally
                {
                    MilaGarageLite.BarricadeSpawnData = null;
                }

                barricadesProcessedThisTick++;
                if (barricadesProcessedThisTick >= BARRICADES_PER_TICK)
                {
                    barricadesProcessedThisTick = 0;
                    yield return null;
                }
            }
        }

        public void SendMessage(UnturnedPlayer player, string message, Color color)
        {
            string finalMessage = $"<color=#00FFFF>[MilaGarageLite]</color> {message}";
            ChatManager.serverSendMessage(finalMessage, color, null, player.SteamPlayer(), EChatMode.SAY, ChatIconURL, true);
        }
    }
}