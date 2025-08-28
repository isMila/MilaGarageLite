using System.Collections.Generic;

namespace MilaGarageLite.Utils
{
    public static class VehicleVariantHelper
    {
        public static readonly Dictionary<ushort, ushort> VanillaVariantToBaseMap = new Dictionary<ushort, ushort>
        {
            { 2, 1 }, { 3, 1 }, { 4, 1 }, { 5, 1 }, { 6, 1 }, { 7, 1 }, { 8, 1 },
            { 10, 9 }, { 11, 9 }, { 12, 9 }, { 13, 9 }, { 14, 9 }, { 15, 9 }, { 16, 9 },
            { 18, 17 }, { 19, 17 }, { 20, 17 }, { 21, 17 }, { 22, 17 }, { 23, 17 }, { 24, 17 },
            { 26, 25 }, { 27, 25 }, { 28, 25 }, { 29, 25 }, { 30, 25 }, { 31, 25 }, { 32, 25 },
            { 81, 80 }, { 82, 80 }, { 83, 80 }, { 84, 80 }, { 85, 80 }, { 86, 80 }, { 87, 80 },
            { 89, 88 }, { 90, 88 }, { 91, 88 },
        };

        public static ushort GetBaseId(ushort vehicleId)
        {
            return VanillaVariantToBaseMap.TryGetValue(vehicleId, out ushort baseId) ? baseId : vehicleId;
        }
    }
}