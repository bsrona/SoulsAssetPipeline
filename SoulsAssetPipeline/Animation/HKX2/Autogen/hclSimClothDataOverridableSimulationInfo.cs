using SoulsFormats;
using System.Collections.Generic;
using System.Numerics;

namespace HKX2
{
    public partial class hclSimClothDataOverridableSimulationInfo : IHavokObject
    {
        public virtual uint Signature { get => 943429711; }
        
        public Vector4 m_gravity;
        public float m_globalDampingPerSecond;
        
        public virtual void Read(PackFileDeserializer des, BinaryReaderEx br)
        {
            m_gravity = des.ReadVector4(br);
            m_globalDampingPerSecond = br.ReadSingle();
            br.ReadByte();
        }
        
        public virtual void Write(PackFileSerializer s, BinaryWriterEx bw)
        {
            s.WriteVector4(bw, m_gravity);
            bw.WriteSingle(m_globalDampingPerSecond);
            bw.WriteByte(0);
        }
    }
}
