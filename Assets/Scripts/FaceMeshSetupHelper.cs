using UnityEngine;

/// <summary>
/// Helper script to easily add a rigged face mesh to an existing character
/// Attach this to a character GameObject and use the context menu options
/// </summary>
public class FaceMeshSetupHelper : MonoBehaviour
{
    [Header("Face Mesh Settings")]
    [SerializeField] private Transform headBone;
    [SerializeField] private SkinnedMeshRenderer faceMeshRenderer;
    
    [ContextMenu("Setup Face Mesh on Character")]
    void SetupFaceMesh()
    {
        // Find or create head bone
        if (headBone == null)
        {
            Transform head = transform.Find("Head");
            if (head == null)
            {
                // Create head bone
                GameObject headObj = new GameObject("Head");
                headObj.transform.SetParent(transform);
                headObj.transform.localPosition = new Vector3(0, 2.2f, 0);
                headObj.transform.localRotation = Quaternion.identity;
                headObj.transform.localScale = Vector3.one;
                headBone = headObj.transform;
            }
            else
            {
                headBone = head;
            }
        }
        
        // Create face mesh GameObject
        GameObject faceMeshObj = new GameObject("FaceMesh");
        faceMeshObj.transform.SetParent(headBone);
        faceMeshObj.transform.localPosition = Vector3.zero;
        faceMeshObj.transform.localRotation = Quaternion.identity;
        faceMeshObj.transform.localScale = Vector3.one;
        
        // Add FaceMeshController
        FaceMeshController faceController = faceMeshObj.GetComponent<FaceMeshController>();
        if (faceController == null)
        {
            faceController = faceMeshObj.AddComponent<FaceMeshController>();
        }
        
        // Add FaceMeshGenerator for basic mesh
        FaceMeshGenerator faceGenerator = faceMeshObj.GetComponent<FaceMeshGenerator>();
        if (faceGenerator == null)
        {
            faceGenerator = faceMeshObj.AddComponent<FaceMeshGenerator>();
        }
        
        // Generate basic face mesh
        faceGenerator.GenerateSimpleFaceMesh();
        
        // Add FaceExpressionController to character if not present
        FaceExpressionController expressionController = GetComponent<FaceExpressionController>();
        if (expressionController == null)
        {
            expressionController = gameObject.AddComponent<FaceExpressionController>();
        }
        
        Debug.Log("Face mesh setup complete!");
    }
    
    [ContextMenu("Import Face Mesh (Manual)")]
    void ImportFaceMeshInstructions()
    {
        Debug.Log("To import a rigged face mesh:\n" +
                  "1. Import your face mesh asset (FBX, OBJ, etc.) into Unity\n" +
                  "2. Ensure it has blend shapes configured\n" +
                  "3. Drag the mesh onto the FaceMesh GameObject\n" +
                  "4. Assign it to the SkinnedMeshRenderer component\n" +
                  "5. Configure the FaceMeshController with your blend shape names");
    }
}
