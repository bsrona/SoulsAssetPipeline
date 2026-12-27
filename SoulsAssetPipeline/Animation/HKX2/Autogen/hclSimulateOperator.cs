using SoulsFormats;
using System.Collections.Generic;
using System.Numerics;

namespace HKX2
{
	public partial class hclSimulateOperatorConfig : HavokObject
	{
		/// Name of the config.
		public string m_name;

		/// Optionally, the execution order of constraints. If this array is empty, all constraints will be executed.
		public List<int> m_constraintExecution;

		/// Which instance collidables are used.
		public List<bool> m_instanceCollidablesUsed;

		/// Number of substeps (number of times we do integrate/collide/solve on each execution).
		public byte m_subSteps;

		/// Number of iterations done during constraint solving.
		public byte m_numberOfSolveIterations;

		/// Whether to use all instance collidables.
		public bool m_useAllInstanceCollidables;

		/// Adapts the per-constraint stiffness based on the number of substeps and the sim-cloth instances slow-motion factor.
		public bool m_adaptConstraintStiffness;
	};


	public partial class hclSimulateOperator : hclOperator
    {
        public override uint Signature { get => 1975987983; }
        
        public uint m_simClothIndex;
        public List<hclSimulateOperatorConfig> m_simulateOpConfigs;
        
        public override void Read(PackFileDeserializer des, BinaryReaderEx br)
        {
            base.Read(des, br);
            m_simClothIndex = br.ReadUInt32();
            br.ReadUInt32();
            br.ReadUInt32();
            br.ReadUInt16();
            br.ReadByte();
        }
        
        public override void Write(PackFileSerializer s, BinaryWriterEx bw)
        {
            base.Write(s, bw);
            bw.WriteUInt32(m_simClothIndex);
            bw.WriteUInt32(0);
            bw.WriteUInt32(0);
            bw.WriteUInt16(0);
            bw.WriteByte(0);
        }
    }
}
