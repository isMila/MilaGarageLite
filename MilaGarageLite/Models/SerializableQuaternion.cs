using UnityEngine;

namespace MilaGarageLite.Models
{
    public class SerializableQuaternion
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }
        public float W { get; set; }

        public SerializableQuaternion() { }
        public SerializableQuaternion(float x, float y, float z, float w) { X = x; Y = y; Z = z; W = w; }

        public static implicit operator SerializableQuaternion(Quaternion q) => new SerializableQuaternion(q.x, q.y, q.z, q.w);
        public static implicit operator Quaternion(SerializableQuaternion q) => new Quaternion(q.X, q.Y, q.Z, q.W);
    }
}