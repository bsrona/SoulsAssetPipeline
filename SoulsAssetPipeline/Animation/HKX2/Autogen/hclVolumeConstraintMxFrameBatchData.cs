using SoulsFormats;
using System.Collections.Generic;
using System.Numerics;

namespace HKX2
{
    public partial class hclVolumeConstraintMxFrameBatchData : IHavokObject
    {
        public virtual uint Signature { get => 3586077291; }
        
        public List<Vector4> m_frameVector;
        public List<ushort> m_particleIndex;
        public List<float> m_weight;
        
        public virtual void Read(PackFileDeserializer des, BinaryReaderEx br)
        {
        }
        
        public virtual void Write(PackFileSerializer s, BinaryWriterEx bw)
        {
        }
    }
}
