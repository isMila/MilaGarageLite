using Rocket.API;
using Rocket.Core;
using System;
using System.Linq;

namespace MilaGarageLite.Utils
{
    public static class PermissionHelper
    {
        public static int GetMaxSlotsForPlayer(IRocketPlayer player)
        {
            var plugin = MilaGarageLite.Instance;
            var config = plugin.Configuration.Instance;

            int maxSlots = config.General.DefaultMaxSlots;

            string permissionPrefix = config.General.SlotPermissionPrefix;

            try
            {
                var slotPermissions = R.Permissions.GetPermissions(player)
                    .Where(p => p.Name.StartsWith(permissionPrefix, StringComparison.InvariantCultureIgnoreCase));

                foreach (var permission in slotPermissions)
                {
                    string numberPart = permission.Name.Substring(permissionPrefix.Length);
                    if (int.TryParse(numberPart, out int slots) && slots > maxSlots)
                    {
                        maxSlots = slots;
                    }
                }
            }
            catch (Exception ex)
            {
                Rocket.Core.Logging.Logger.LogException(ex, $"Error getting permissions for player {player.DisplayName}");
            }

            return maxSlots;
        }
    }
}