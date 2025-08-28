using System.Collections.Generic;

namespace MilaGarageLite.Models
{
    public class VehicleBarricade
    {
        public ushort ItemID { get; set; }
        public SerializableVector3 Position { get; set; }
        public SerializableQuaternion Rotation { get; set; }
        public List<VehicleItem> Items { get; set; }
        public ushort Health { get; set; }
        public byte[] State { get; set; }
    }
}