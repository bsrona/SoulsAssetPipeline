using SoulsFormats;
using System.Collections.Generic;
using System.Numerics;

namespace HKX2
{
    public partial class hclRuntimeConversionInfoSlotConversion : IHavokObject
    {
        public virtual uint Signature { get => 3638271097; }
        
        public List<byte> m_elements;
        public byte m_numElements;
        public byte m_index;
        public bool m_partialWrite;
        
        public virtual void Read(PackFileDeserializer des, BinaryReaderEx br)
        {
            m_numElements = br.ReadByte();
            m_index = br.ReadByte();
            m_partialWrite = br.ReadBoolean();
        }
        
        public virtual void Write(PackFileSerializer s, BinaryWriterEx bw)
        {
            bw.WriteByte(m_numElements);
            bw.WriteByte(m_index);
            bw.WriteBoolean(m_partialWrite);
        }
    }
}
