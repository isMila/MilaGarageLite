using SDG.Unturned;
using System;
using System.Reflection;
using Logger = Rocket.Core.Logging.Logger;

namespace MilaGarageLite.Utils
{
    public static class BarricadeDropHelper
    {
        private static PropertyInfo _serversideDataProperty;
        public static BarricadeData GetServersideData(this BarricadeDrop drop)
        {
            try
            {
                if (_serversideDataProperty == null)
                {
                    _serversideDataProperty = typeof(BarricadeDrop).GetProperty("serversideData", BindingFlags.Instance | BindingFlags.NonPublic);
                    if (_serversideDataProperty == null)
                    {
                        Logger.LogError("[MilaGarageLite] Critical Reflection Error! Could not find 'serversideData' property.");
                        return null;
                    }
                }
                return _serversideDataProperty?.GetValue(drop) as BarricadeData;
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "[MilaGarageLite] Exception while attempting to access 'serversideData':");
                return null;
            }
        }
    }
}