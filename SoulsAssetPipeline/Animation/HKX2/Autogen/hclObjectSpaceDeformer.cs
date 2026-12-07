using SoulsFormats;
using System.Collections.Generic;
using System.Numerics;

namespace HKX2
{
	public partial class hclObjectSpaceDeformerBlendEntryBlock
	{
		public List<ushort> m_vertexIndices;
		public List<ushort> m_boneIndices;
		public List<ushort> m_boneWeights;
	};

	public partial class hclObjectSpaceDeformerEightBlendEntryBlock : hclObjectSpaceDeformerBlendEntryBlock
	{
	};

	public partial class hclObjectSpaceDeformerSevenBlendEntryBlock : hclObjectSpaceDeformerBlendEntryBlock
	{
	};

	public partial class hclObjectSpaceDeformerSixBlendEntryBlock : hclObjectSpaceDeformerBlendEntryBlock
	{
	};

	public partial class hclObjectSpaceDeformerFiveBlendEntryBlock : hclObjectSpaceDeformerBlendEntryBlock
	{
	};

	public partial class hclObjectSpaceDeformerFourBlendEntryBlock : hclObjectSpaceDeformerBlendEntryBlock
	{
	};

	public partial class hclObjectSpaceDeformerThreeBlendEntryBlock : hclObjectSpaceDeformerBlendEntryBlock
	{
	};

	public partial class hclObjectSpaceDeformerTwoBlendEntryBlock : hclObjectSpaceDeformerBlendEntryBlock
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
