using Havoc.Objects;
using SoulsFormats;
using System.Collections.Generic;
using System.Numerics;
using static SoulsAssetPipeline.Animation.HKX;

namespace HKX2
{
    public partial class hclVirtualCollisionPointsDataBlock : HavokObject
    {
        public float m_safeDisplacementRadius;
        public ushort m_startingVCPIndex;
        public byte m_numVCPs;
    };

    // Structure for access to linearized dictionary of unique barycentric configurations
    public partial class hclVirtualCollisionPointsDataBarycentricDictionaryEntry : HavokObject
    {
        public ushort m_startingBarycentricIndex;
        public byte m_numBarycentrics;
    };


    // A fan section that stores barycentrics that lie on a single triangle connected to a real particle
    public partial class hclVirtualCollisionPointsDataTriangleFanSection : HavokObject
    {
        public List<ushort> m_oppositeRealParticleIndices;
        public ushort m_barycentricDictionaryIndex;
    };


    // Fan of triangles around a real particle - this describes how to build a block of virtual collision points at run time
    public partial class hclVirtualCollisionPointsDataTriangleFan : HavokObject
    {
        public ushort m_realParticleIndex;
        public ushort m_vcpStartIndex;
        public byte m_numTriangles;
    };


    // Fan of triangles around a real particle - this describes how to build a block of virtual collision points at run time
    public partial class hclVirtualCollisionPointsDataTriangleFanLandscape : HavokObject
    {
        public ushort m_realParticleIndex;
        public ushort m_triangleStartIndex;
        public ushort m_vcpStartIndex;
        public byte m_numTriangles;
    };


    // A fan section that stores barycentrics that lie on a single edge connected to a real particle
    public partial class hclVirtualCollisionPointsDataEdgeFanSection : HavokObject
    {
        public ushort m_oppositeRealParticleIndex;
        public ushort m_barycentricDictionaryIndex;
    };


    // Fan of edges around a real particle - this describes how to build a block of virtual collision points at run time
    public partial class hclVirtualCollisionPointsDataEdgeFan : HavokObject
    {
        public ushort m_realParticleIndex;
        public ushort m_edgeStartIndex;
        public byte m_numEdges;
    };


    // Fan of edges around a real particle - this describes how to build a block of virtual collision points at run time
    public partial class hclVirtualCollisionPointsDataEdgeFanLandscape : HavokObject
	{
        public ushort m_realParticleIndex;
        public ushort m_edgeStartIndex;
        public ushort m_vcpStartIndex;
        public byte m_numEdges;
    };


    // A pair of parametric co-ordinates that serves to position a point on the triangle basis,
    // (the basis is defined by two edges of the triangle)
    public partial class hclVirtualCollisionPointsDataBarycentricPair : HavokObject
    {
        public float m_u;
        public float m_v;
    };

    public partial class hclVirtualCollisionPointsData : HavokObject
    {
		// Virtual Collision Points blocks - this is laid out for fast look-up at collision query time
		public List<hclVirtualCollisionPointsDataBlock> m_blocks;
		public ushort m_numVCPoints;
		public List<ushort> m_landscapeParticlesBlockIndex;
		public ushort m_numLandscapeVCPoints;

		// Virtual Collision Points update information - this is laid out for non-redundant fetching of position data
		public List<float> m_edgeBarycentricsDictionary;
		public List<hclVirtualCollisionPointsDataBarycentricDictionaryEntry> m_edgeDictionaryEntries;
		public List<hclVirtualCollisionPointsDataBarycentricPair> m_triangleBarycentricsDictionary;
		public List<hclVirtualCollisionPointsDataBarycentricDictionaryEntry> m_triangleDictionaryEntries;

		public List<hclVirtualCollisionPointsDataEdgeFanSection> m_edges;
		public List<hclVirtualCollisionPointsDataEdgeFan> m_edgeFans;
		public List<hclVirtualCollisionPointsDataTriangleFanSection> m_triangles;
		public List<hclVirtualCollisionPointsDataTriangleFan> m_triangleFans;

		public List<hclVirtualCollisionPointsDataEdgeFanSection> m_edgesLandscape;
		public List<hclVirtualCollisionPointsDataEdgeFanLandscape> m_edgeFansLandscape;
		public List<hclVirtualCollisionPointsDataTriangleFanSection> m_trianglesLandscape;
		public List<hclVirtualCollisionPointsDataTriangleFanLandscape> m_triangleFansLandscape;

		// Fan indexation for the on-the-fly collision lookups
		// (where the particle handler needs to perform random access to fans by the real particle index).
		public List<ushort> m_edgeFanIndices;
		public List<ushort> m_triangleFanIndices;
		public List<ushort> m_edgeFanIndicesLandscape;
		public List<ushort> m_triangleFanIndicesLandscape;
	}
}
