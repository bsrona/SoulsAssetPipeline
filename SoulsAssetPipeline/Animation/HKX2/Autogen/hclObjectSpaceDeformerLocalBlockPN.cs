using SoulsFormats;
using System.Collections.Generic;
using System.Numerics;

namespace HKX2
{
    public partial class hclObjectSpaceDeformerLocalBlockPN : IHavokObject
    {
        public virtual uint Signature { get => 4134474178; }
        
        public List<hkPackedVector3> m_localPosition;
        public List<hkPackedVector3> m_localNormal;
        
        public virtual void Read(PackFileDeserializer des, BinaryReaderEx br)
        {
        }
        
        public virtual void Write(PackFileSerializer s, BinaryWriterEx bw)
        {
        }
    }
}
