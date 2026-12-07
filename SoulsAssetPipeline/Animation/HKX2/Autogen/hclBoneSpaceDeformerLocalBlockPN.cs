using SoulsFormats;
using System.Collections.Generic;
using System.Numerics;

namespace HKX2
{
    public partial class hclBoneSpaceDeformerLocalBlockPN : hclBoneSpaceDeformerLocalBlockP
    {
        public virtual uint Signature { get => 1935720411; }
        
        public List<hkPackedVector3> m_localNormal;
        
        public virtual void Read(PackFileDeserializer des, BinaryReaderEx br)
        {
        }
        
        public virtual void Write(PackFileSerializer s, BinaryWriterEx bw)
        {
        }
    }
}
