namespace MilaGarageLite.Models
{
    public class VehicleItem
    {
        public byte Pos_X { get; set; }
        public byte Pos_Y { get; set; }
        public byte Rotation { get; set; }
        public ushort ItemID { get; set; }
        public byte Amount { get; set; }
        public byte Quality { get; set; }
        public byte[] State { get; set; }
    }
}