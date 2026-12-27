using Havoc.Objects;
using SoulsFormats;
using System.Collections.Generic;
using System.Numerics;
using static SoulsAssetPipeline.Animation.HKX;

namespace HKX2
{
    public partial class hclStateDependencyGraphBranch : HavokObject
    {
        public int m_branchId;
        public List<int> m_stateOperatorIndices;
        public List<int> m_parentBranches;
        public List<int> m_childBranches;
    };

    public partial class hclStateDependencyGraph : hkReferencedObject
    {
        public override uint Signature { get => 2063781147; }

		public List<hclStateDependencyGraphBranch> m_branches;

		// Indices of branches that don't have parents.
		public List<int> m_rootBranchIds;

		// Each operator's children i.e., operators that are directly related.
		public List<List<int>> m_children;

		// Each operator's parent operators (there cane be multiple parents).
		public List<List<int>> m_parents;

		// Whether the state can be multi-threaded
		public bool m_multiThreadable;
	}
}
