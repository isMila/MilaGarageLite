using UnityEngine;

namespace MilaGarageLite.Models
{
    public class SerializableColor
    {
        public byte R { get; set; }
        public byte G { get; set; }
        public byte B { get; set; }
        public byte A { get; set; }

        public SerializableColor() { }

        public SerializableColor(byte r, byte g, byte b, byte a)
        {
            R = r;
            G = g;
            B = b;
            A = a;
        }

        public static implicit operator SerializableColor(Color32 c)
        {
            return new SerializableColor(c.r, c.g, c.b, c.a);
        }

        public static implicit operator Color32(SerializableColor c)
        {
            return new Color32(c.R, c.G, c.B, c.A);
        }
    }
}