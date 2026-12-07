using SoulsFormats;
using System.Collections.Generic;
using System.Numerics;

namespace HKX2
{
    public partial class hclObjectSpaceDeformerLocalBlockPNT : IHavokObject
    {
        public virtual uint Signature { get => 562865437; }
        
        public List<hkPackedVector3> m_localPosition;
        public List<hkPackedVector3> m_localNormal;
        public List<hkPackedVector3> m_localTangent;
        
        public virtual void Read(PackFileDeserializer des, BinaryReaderEx br)
        {
        }
        
        public virtual void Write(PackFileSerializer s, BinaryWriterEx bw)
        {
        }
    }
}
