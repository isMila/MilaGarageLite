using LiteDB;
using MilaGarageLite.Models;
using SDG.Unturned;
using System.Collections.Generic;

namespace MilaGarageLite.Models
{
    public class VehicleInfo
    {
        [BsonId]
        public ObjectId Id { get; set; }

        public string PlayerId { get; set; }
        public string Name { get; set; }
        public ushort VehicleID { get; set; }
        public string VehicleAssetGUID { get; set; }
        public string VehicleAssetName { get; set; }

        public ushort VehicleHealth { get; set; }
        public ushort VehicleBattery { get; set; }
        public ushort VehicleFuel { get; set; }
        public SerializableColor PaintColor { get; set; }
        public byte TireAliveMask { get; set; }

        public List<VehicleItem> Items { get; set; }
        public List<VehicleBarricade> Barricades { get; set; }
    }
}