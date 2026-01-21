using UnityEngine;

/// <summary>
/// Helper script to regenerate face mesh with blend shapes
/// Attach to FaceMesh GameObject and use context menu
/// </summary>
public class RegenerateFaceMesh : MonoBehaviour
{
    [ContextMenu("Regenerate Face Mesh with Blend Shapes")]
    public void RegenerateMesh()
    {
        FaceMeshGenerator generator = GetComponent<FaceMeshGenerator>();
        if (generator == null)
        {
            generator = gameObject.AddComponent<FaceMeshGenerator>();
        }
        
        // Remove old mesh if exists
        SkinnedMeshRenderer smr = GetComponent<SkinnedMeshRenderer>();
        if (smr != null && smr.sharedMesh != null)
        {
            if (Application.isPlaying)
            {
                Destroy(smr.sharedMesh);
            }
            else
            {
                DestroyImmediate(smr.sharedMesh);
            }
        }
        
        // Generate new mesh with blend shapes
        generator.GenerateSimpleFaceMesh();
        
        // Refresh FaceMeshController
        FaceMeshController controller = GetComponent<FaceMeshController>();
        if (controller != null)
        {
            // Force rebuild of blend shape map
            controller.enabled = false;
            controller.enabled = true;
        }
        
        Debug.Log("Face mesh regenerated with blend shapes!");
    }
}
