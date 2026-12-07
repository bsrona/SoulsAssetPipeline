using SoulsFormats;
using System.Collections.Generic;
using System.Numerics;

namespace HKX2
{
    public partial class hclBoneSpaceDeformerLocalBlockPNT : hclBoneSpaceDeformerLocalBlockPN
    {
        public virtual uint Signature { get => 2839795730; }
        
        public List<hkPackedVector3> m_localTangent;
        
        public virtual void Read(PackFileDeserializer des, BinaryReaderEx br)
        {
        }
        
        public virtual void Write(PackFileSerializer s, BinaryWriterEx bw)
        {
        }
    }
}
