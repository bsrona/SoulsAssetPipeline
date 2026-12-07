using SoulsFormats;
using System.Collections.Generic;
using System.Numerics;

namespace HKX2
{
    public partial class hclBoneSpaceDeformerLocalBlockPNTB : hclBoneSpaceDeformerLocalBlockPNT
    {
        public virtual uint Signature { get => 389705734; }
        
        public List<hkPackedVector3> m_localBiTangent;
        
        public virtual void Read(PackFileDeserializer des, BinaryReaderEx br)
        {
        }
        
        public virtual void Write(PackFileSerializer s, BinaryWriterEx bw)
        {
        }
    }
}
