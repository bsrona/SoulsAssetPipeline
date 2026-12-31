using SoulsFormats;
using System.Collections.Generic;
using System.Numerics;

namespace HKX2
{
    public partial class hclVolumeConstraintMxApplyBatchData : IHavokObject
    {
        public virtual uint Signature { get => 2552784552; }
        
        public List<Vector4> m_frameVector;
        public List<ushort> m_particleIndex;
        public List<float> m_stiffness;
        
        public virtual void Read(PackFileDeserializer des, BinaryReaderEx br)
        {
        }
        
        public virtual void Write(PackFileSerializer s, BinaryWriterEx bw)
        {
        }
    }
}
