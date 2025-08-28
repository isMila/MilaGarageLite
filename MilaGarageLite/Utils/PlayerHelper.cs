using Rocket.Unturned.Player;
using Steamworks;

namespace MilaGarageLite.Utils
{
    public static class PlayerHelper
    {
        public static string FindPlayerId(string identifier)
        {
            if (ulong.TryParse(identifier, out ulong steamIdValue) && steamIdValue > 76561197960265728L)
            {
                return identifier;
            }

            var player = UnturnedPlayer.FromName(identifier);

            return player?.Id;
        }
    }
}