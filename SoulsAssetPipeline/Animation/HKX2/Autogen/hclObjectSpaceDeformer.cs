using SoulsFormats;
using System.Collections.Generic;
using System.Numerics;

namespace HKX2
{
	public partial class hclObjectSpaceDeformerBlendEntryBlock : HavokObject
	{
		public List<ushort> m_vertexIndices;
		public List<ushort> m_boneIndices;
	};

	public partial class hclObjectSpaceDeformerMultiByteBlendEntryBlock : hclObjectSpaceDeformerBlendEntryBlock
	{
		public List<byte> m_boneWeights;
	};

	public partial class hclObjectSpaceDeformerMultiShortBlendEntryBlock : hclObjectSpaceDeformerBlendEntryBlock
	{
		public List<ushort> m_boneWeights;
	};

	public partial class hclObjectSpaceDeformerEightBlendEntryBlock : hclObjectSpaceDeformerMultiShortBlendEntryBlock
	{
	};

	public partial class hclObjectSpaceDeformerSevenBlendEntryBlock : hclObjectSpaceDeformerMultiShortBlendEntryBlock
	{
	};

	public partial class hclObjectSpaceDeformerSixBlendEntryBlock : hclObjectSpaceDeformerMultiShortBlendEntryBlock
	{
	};

	public partial class hclObjectSpaceDeformerFiveBlendEntryBlock : hclObjectSpaceDeformerMultiShortBlendEntryBlock
	{
	};

	public partial class hclObjectSpaceDeformerFourBlendEntryBlock : hclObjectSpaceDeformerMultiByteBlendEntryBlock
	{
	};

	public partial class hclObjectSpaceDeformerThreeBlendEntryBlock : hclObjectSpaceDeformerMultiByteBlendEntryBlock
	{
	};

	public partial class hclObjectSpaceDeformerTwoBlendEntryBlock : hclObjectSpaceDeformerMultiByteBlendEntryBlock
	{
	};

	public partial class hclObjectSpaceDeformerOneBlendEntryBlock : hclObjectSpaceDeformerBlendEntryBlock
	{
	};

	public partial class hclObjectSpaceDeformer : IHavokObject
    {
        public virtual uint Signature { get => 875041761; }
        
        public enum ControlByte
        {
            FOUR_BLEND = 0,
            THREE_BLEND = 1,
            TWO_BLEND = 2,
            ONE_BLEND = 3,
            NEXT_SPU_BATCH = 4,
			EIGHT_BLEND,
			SEVEN_BLEND,
			SIX_BLEND,
			FIVE_BLEND,
		}

		public List<hclObjectSpaceDeformerEightBlendEntryBlock> m_eightBlendEntries;
		public List<hclObjectSpaceDeformerSevenBlendEntryBlock> m_sevenBlendEntries;
		public List<hclObjectSpaceDeformerSixBlendEntryBlock> m_sixBlendEntries;
		public List<hclObjectSpaceDeformerFiveBlendEntryBlock> m_fiveBlendEntries;
        public List<hclObjectSpaceDeformerFourBlendEntryBlock> m_fourBlendEntries;
        public List<hclObjectSpaceDeformerThreeBlendEntryBlock> m_threeBlendEntries;
        public List<hclObjectSpaceDeformerTwoBlendEntryBlock> m_twoBlendEntries;
        public List<hclObjectSpaceDeformerOneBlendEntryBlock> m_oneBlendEntries;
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
