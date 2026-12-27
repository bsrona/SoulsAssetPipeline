using SoulsFormats;
using System.Collections.Generic;
using System.Numerics;

namespace HKX2
{
    public partial class hclBoneSpaceDeformerBlendEntryBlock : HavokObject
    {        
        public List<ushort> m_vertexIndices;
        public List<ushort> m_boneIndices;
    }

	public partial class hclBoneSpaceDeformerFourBlendEntryBlock : hclBoneSpaceDeformerThreeBlendEntryBlock
	{
	}

	public partial class hclBoneSpaceDeformerThreeBlendEntryBlock : hclBoneSpaceDeformerBlendEntryBlock
	{
		public List<byte> m_padding;
	}

	public partial class hclBoneSpaceDeformerTwoBlendEntryBlock : hclBoneSpaceDeformerBlendEntryBlock
	{
	}

	public partial class hclBoneSpaceDeformerOneBlendEntryBlock : hclBoneSpaceDeformerBlendEntryBlock
    {
    }

    public partial class hclBoneSpaceDeformer : IHavokObject
    {
        public virtual uint Signature { get => 1766829204; }
        
        public enum ControlByte
        {
            FOUR_BLEND = 0,
            THREE_BLEND = 1,
            TWO_BLEND = 2,
            ONE_BLEND = 3,
            NEXT_SPU_BATCH = 4,
        }
        
        public List<hclBoneSpaceDeformerFourBlendEntryBlock> m_fourBlendEntries;
        public List<hclBoneSpaceDeformerThreeBlendEntryBlock> m_threeBlendEntries;
        public List<hclBoneSpaceDeformerTwoBlendEntryBlock> m_twoBlendEntries;
        public List<hclBoneSpaceDeformerOneBlendEntryBlock> m_oneBlendEntries;
        public List<byte> m_controlBytes;
        public ushort m_startVertexIndex;
        public ushort m_endVertexIndex;
        public bool m_partialWrite;
        
        public virtual void Read(PackFileDeserializer des, BinaryReaderEx br)
        {
            m_controlBytes = des.ReadByteArray(br);
            m_startVertexIndex = br.ReadUInt16();
            m_endVertexIndex = br.ReadUInt16();
            m_partialWrite = br.ReadBoolean();
            br.ReadByte();
        }
        
        public virtual void Write(PackFileSerializer s, BinaryWriterEx bw)
        {
            s.WriteByteArray(bw, m_controlBytes);
            bw.WriteUInt16(m_startVertexIndex);
            bw.WriteUInt16(m_endVertexIndex);
            bw.WriteBoolean(m_partialWrite);
            bw.WriteByte(0);
        }
    }
}
