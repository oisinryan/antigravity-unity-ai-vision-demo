using UnityEngine;

/// <summary>
/// Utility script to generate a simple face mesh with basic blend shapes for testing
/// This creates a basic face mesh that can be used if no external face mesh is available
/// </summary>
public class FaceMeshGenerator : MonoBehaviour
{
    [ContextMenu("Generate Simple Face Mesh")]
    public void GenerateSimpleFaceMesh()
    {
        // Create a simple face mesh
        Mesh faceMesh = new Mesh();
        faceMesh.name = "SimpleFaceMesh";
        
        // Create vertices for a simple face (simplified sphere-like shape)
        int segments = 16;
        int rings = 12;
        Vector3[] vertices = new Vector3[segments * rings];
        Vector2[] uv = new Vector2[segments * rings];
        int[] triangles = new int[segments * rings * 6];
        
        // Generate vertices
        for (int ring = 0; ring < rings; ring++)
        {
            float v = (float)ring / (rings - 1);
            float theta = v * Mathf.PI;
            
            for (int seg = 0; seg < segments; seg++)
            {
                float u = (float)seg / segments;
                float phi = u * 2f * Mathf.PI;
                
                float radius = 0.5f;
                int index = ring * segments + seg;
                
                vertices[index] = new Vector3(
                    radius * Mathf.Sin(theta) * Mathf.Cos(phi),
                    radius * Mathf.Cos(theta) + 0.5f, // Offset up
                    radius * Mathf.Sin(theta) * Mathf.Sin(phi)
                );
                
                uv[index] = new Vector2(u, v);
            }
        }
        
        // Generate triangles
        int triIndex = 0;
        for (int ring = 0; ring < rings - 1; ring++)
        {
            for (int seg = 0; seg < segments; seg++)
            {
                int current = ring * segments + seg;
                int next = ring * segments + ((seg + 1) % segments);
                int below = (ring + 1) * segments + seg;
                int belowNext = (ring + 1) * segments + ((seg + 1) % segments);
                
                triangles[triIndex++] = current;
                triangles[triIndex++] = below;
                triangles[triIndex++] = next;
                
                triangles[triIndex++] = next;
                triangles[triIndex++] = below;
                triangles[triIndex++] = belowNext;
            }
        }
        
        faceMesh.vertices = vertices;
        faceMesh.uv = uv;
        faceMesh.triangles = triangles;
        faceMesh.RecalculateNormals();
        faceMesh.RecalculateBounds();
        
        // Create SkinnedMeshRenderer
        SkinnedMeshRenderer smr = GetComponent<SkinnedMeshRenderer>();
        if (smr == null)
        {
            smr = gameObject.AddComponent<SkinnedMeshRenderer>();
        }
        
        // Create a simple bone structure
        Transform rootBone = new GameObject("RootBone").transform;
        rootBone.SetParent(transform);
        rootBone.localPosition = Vector3.zero;
        rootBone.localRotation = Quaternion.identity;
        rootBone.localScale = Vector3.one;
        
        Transform headBone = new GameObject("HeadBone").transform;
        headBone.SetParent(rootBone);
        headBone.localPosition = new Vector3(0, 0.5f, 0);
        headBone.localRotation = Quaternion.identity;
        headBone.localScale = Vector3.one;
        
        // Create bone weights (simple - all vertices weighted to head bone)
        BoneWeight[] boneWeights = new BoneWeight[vertices.Length];
        for (int i = 0; i < boneWeights.Length; i++)
        {
            boneWeights[i].boneIndex0 = 1; // Head bone
            boneWeights[i].weight0 = 1f;
        }
        
        faceMesh.boneWeights = boneWeights;
        faceMesh.bindposes = new Matrix4x4[]
        {
            Matrix4x4.identity,
            headBone.worldToLocalMatrix * transform.localToWorldMatrix
        };
        
        // Create material
        Material faceMaterial = new Material(Shader.Find("Standard"));
        faceMaterial.color = new Color(1f, 0.9f, 0.8f); // Skin tone
        
        smr.sharedMesh = faceMesh;
        smr.bones = new Transform[] { rootBone, headBone };
        smr.rootBone = rootBone;
        smr.material = faceMaterial;
        
        // Add blend shapes to the mesh
        AddBlendShapes(faceMesh);
        
        Debug.Log("Simple face mesh generated with blend shapes! For better results, import a proper face mesh with blend shapes.");
    }
    
    void AddBlendShapes(Mesh mesh)
    {
        Vector3[] baseVertices = mesh.vertices;
        Vector3[] baseNormals = mesh.normals;
        
        // Mouth Smile
        Vector3[] smileVertices = new Vector3[baseVertices.Length];
        Vector3[] smileNormals = new Vector3[baseNormals.Length];
        for (int i = 0; i < baseVertices.Length; i++)
        {
            smileVertices[i] = baseVertices[i];
            smileNormals[i] = baseNormals[i];
            
            // Create smile by moving mouth area vertices
            float mouthY = 0.4f; // Approximate mouth Y position
            float distanceFromMouth = Mathf.Abs(baseVertices[i].y - mouthY);
            if (distanceFromMouth < 0.15f && baseVertices[i].z > 0.3f) // Front of face, mouth area
            {
                // Move corners of mouth up and out
                smileVertices[i] += new Vector3(
                    baseVertices[i].x * 0.1f,
                    0.05f * (1f - distanceFromMouth / 0.15f),
                    0
                );
            }
        }
        mesh.AddBlendShapeFrame("mouthSmile", 100f, smileVertices, smileNormals, null);
        
        // Mouth Frown
        Vector3[] frownVertices = new Vector3[baseVertices.Length];
        Vector3[] frownNormals = new Vector3[baseNormals.Length];
        for (int i = 0; i < baseVertices.Length; i++)
        {
            frownVertices[i] = baseVertices[i];
            frownNormals[i] = baseNormals[i];
            
            float mouthY = 0.4f;
            float distanceFromMouth = Mathf.Abs(baseVertices[i].y - mouthY);
            if (distanceFromMouth < 0.15f && baseVertices[i].z > 0.3f)
            {
                // Move corners of mouth down
                frownVertices[i] += new Vector3(
                    -baseVertices[i].x * 0.1f,
                    -0.05f * (1f - distanceFromMouth / 0.15f),
                    0
                );
            }
        }
        mesh.AddBlendShapeFrame("mouthFrown", 100f, frownVertices, frownNormals, null);
        
        // Mouth Open
        Vector3[] openVertices = new Vector3[baseVertices.Length];
        Vector3[] openNormals = new Vector3[baseNormals.Length];
        for (int i = 0; i < baseVertices.Length; i++)
        {
            openVertices[i] = baseVertices[i];
            openNormals[i] = baseNormals[i];
            
            float mouthY = 0.4f;
            float distanceFromMouth = Mathf.Abs(baseVertices[i].y - mouthY);
            if (distanceFromMouth < 0.1f && baseVertices[i].z > 0.3f && Mathf.Abs(baseVertices[i].x) < 0.1f)
            {
                // Open mouth by moving vertices down
                openVertices[i] += new Vector3(0, -0.1f, 0);
            }
        }
        mesh.AddBlendShapeFrame("mouthOpen", 100f, openVertices, openNormals, null);
        
        // Eye Squint
        Vector3[] squintVertices = new Vector3[baseVertices.Length];
        Vector3[] squintNormals = new Vector3[baseNormals.Length];
        for (int i = 0; i < baseVertices.Length; i++)
        {
            squintVertices[i] = baseVertices[i];
            squintNormals[i] = baseNormals[i];
            
            float eyeY = 0.6f; // Approximate eye Y position
            float distanceFromEye = Mathf.Abs(baseVertices[i].y - eyeY);
            if (distanceFromEye < 0.1f && baseVertices[i].z > 0.35f)
            {
                // Squint by moving eye area vertices slightly down
                squintVertices[i] += new Vector3(0, -0.02f, 0);
            }
        }
        mesh.AddBlendShapeFrame("eyeSquint", 100f, squintVertices, squintNormals, null);
        
        // Eye Wide
        Vector3[] wideVertices = new Vector3[baseVertices.Length];
        Vector3[] wideNormals = new Vector3[baseNormals.Length];
        for (int i = 0; i < baseVertices.Length; i++)
        {
            wideVertices[i] = baseVertices[i];
            wideNormals[i] = baseNormals[i];
            
            float eyeY = 0.6f;
            float distanceFromEye = Mathf.Abs(baseVertices[i].y - eyeY);
            if (distanceFromEye < 0.1f && baseVertices[i].z > 0.35f)
            {
                // Widen eyes by moving vertices up and out
                wideVertices[i] += new Vector3(
                    baseVertices[i].x * 0.05f,
                    0.03f,
                    0
                );
            }
        }
        mesh.AddBlendShapeFrame("eyeWide", 100f, wideVertices, wideNormals, null);
        
        // Brow Up
        Vector3[] browUpVertices = new Vector3[baseVertices.Length];
        Vector3[] browUpNormals = new Vector3[baseNormals.Length];
        for (int i = 0; i < baseVertices.Length; i++)
        {
            browUpVertices[i] = baseVertices[i];
            browUpNormals[i] = baseNormals[i];
            
            float browY = 0.7f; // Approximate brow Y position
            float distanceFromBrow = Mathf.Abs(baseVertices[i].y - browY);
            if (distanceFromBrow < 0.1f && baseVertices[i].z > 0.3f)
            {
                // Raise brows
                browUpVertices[i] += new Vector3(0, 0.05f, 0);
            }
        }
        mesh.AddBlendShapeFrame("browUp", 100f, browUpVertices, browUpNormals, null);
        
        // Brow Down
        Vector3[] browDownVertices = new Vector3[baseVertices.Length];
        Vector3[] browDownNormals = new Vector3[baseNormals.Length];
        for (int i = 0; i < baseVertices.Length; i++)
        {
            browDownVertices[i] = baseVertices[i];
            browDownNormals[i] = baseNormals[i];
            
            float browY = 0.7f;
            float distanceFromBrow = Mathf.Abs(baseVertices[i].y - browY);
            if (distanceFromBrow < 0.1f && baseVertices[i].z > 0.3f)
            {
                // Lower brows
                browDownVertices[i] += new Vector3(0, -0.05f, 0);
            }
        }
        mesh.AddBlendShapeFrame("browDown", 100f, browDownVertices, browDownNormals, null);
        
        // Cheek Puff
        Vector3[] cheekVertices = new Vector3[baseVertices.Length];
        Vector3[] cheekNormals = new Vector3[baseNormals.Length];
        for (int i = 0; i < baseVertices.Length; i++)
        {
            cheekVertices[i] = baseVertices[i];
            cheekNormals[i] = baseNormals[i];
            
            float cheekY = 0.5f;
            float distanceFromCheek = Mathf.Abs(baseVertices[i].y - cheekY);
            if (distanceFromCheek < 0.15f && Mathf.Abs(baseVertices[i].x) > 0.2f && baseVertices[i].z > 0.2f)
            {
                // Puff cheeks outward
                Vector3 direction = baseVertices[i].normalized;
                cheekVertices[i] += direction * 0.05f;
            }
        }
        mesh.AddBlendShapeFrame("cheekPuff", 100f, cheekVertices, cheekNormals, null);
        
        Debug.Log("Added 8 blend shapes: mouthSmile, mouthFrown, mouthOpen, eyeSquint, eyeWide, browUp, browDown, cheekPuff");
    }
}
