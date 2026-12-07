using SoulsFormats;
using System.Collections.Generic;
using System.Numerics;

namespace HKX2
{
    public partial class hclBoneSpaceDeformerLocalBlockP : IHavokObject
    {
        public virtual uint Signature { get => 4045235075; }
        
        public List<Vector4> m_localPosition;
        
        public virtual void Read(PackFileDeserializer des, BinaryReaderEx br)
        {
        }
        
        public virtual void Write(PackFileSerializer s, BinaryWriterEx bw)
        {
        }
    }
}
