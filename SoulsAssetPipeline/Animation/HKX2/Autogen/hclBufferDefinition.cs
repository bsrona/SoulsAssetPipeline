using SoulsFormats;
using System.Collections.Generic;
using System.Numerics;

namespace HKX2
{
    public enum hclBufferType
    {
            /// Invalid
        Invalid = 0,

            /// A buffer into the current positions of a simulation cloth. Buffers of this type can be instantiated
            /// by calling hclSimClothInstance::createCurrentPositionsPlug(). The index of the simcloth instance is stored in "m_subtype".
        ClothCurrentPositions = 1,

            /// A buffer into the previous positions of a simulation cloth. Buffers of this type can be instantiated
            /// by calling hclSimClothInstance::createPreviousPositionsPlug(). The index of the simcloth instance is stored in "m_subtype".
        clothPreviousPositions,

            /// Not used currently.
        ClothdataPose,

            /// A buffer into a display buffer. In Havok demos, a vertex set of a Havok HKG display object.
            /// The name can be used to identify the display object; "m_subtype" specifies the vertex set (section).
        Display,

            /// A buffer into a static display buffer (a skin bind-pose mesh). In Havok demos, a mesh section of a Havok hkxMesh/hkxNode.
            /// The name can be used to identify the mesh; "m_subtype" specifies the section index.
        StaticDisplay,

            /// A temporary buffer used to store positions at runtime.
        ScratchBuffer,

            /// A temporary buffer used to shadow user buffers.
        Shadow,

            /// A temporary buffer used to shadow user static buffers.
        StaticShadow,

            /// User-specific buffers should use indices >= to HCL_BUFFER_TYPE_USER_0.
        User0 = 100,

        User1,
    };

    public partial class hclBufferDefinition : hkReferencedObject
    {
        public override uint Signature { get => 2135579644; }
        
        public string m_name;
        public int m_type;
        public int m_subType;
        public uint m_numVertices;
        public uint m_numTriangles;
        public hclBufferLayout m_bufferLayout;
        
        public override void Read(PackFileDeserializer des, BinaryReaderEx br)
        {
            base.Read(des, br);
            m_name = des.ReadStringPointer(br);
            m_type = br.ReadInt32();
            m_subType = br.ReadInt32();
            m_numVertices = br.ReadUInt32();
            m_numTriangles = br.ReadUInt32();
            m_bufferLayout = new hclBufferLayout();
            m_bufferLayout.Read(des, br);
            br.ReadUInt32();
            br.ReadUInt16();
        }
        
        public override void Write(PackFileSerializer s, BinaryWriterEx bw)
        {
            base.Write(s, bw);
            s.WriteStringPointer(bw, m_name);
            bw.WriteInt32(m_type);
            bw.WriteInt32(m_subType);
            bw.WriteUInt32(m_numVertices);
            bw.WriteUInt32(m_numTriangles);
            m_bufferLayout.Write(s, bw);
            bw.WriteUInt32(0);
            bw.WriteUInt16(0);
        }
    }
}
