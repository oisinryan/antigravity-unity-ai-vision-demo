using UnityEngine;

/// <summary>
/// Helper script to automatically set up the scene with character and interactable objects
/// </summary>
public class SceneSetup : MonoBehaviour
{
    [ContextMenu("Setup Scene")]
    public void SetupScene()
    {
        // Create ground plane
        CreateGround();
        
        // Create character
        CreateCharacter();
        
        // Create some interactable objects
        CreateInteractableObjects();
        
        // Create lighting
        SetupLighting();
        
        Debug.Log("Scene setup complete!");
    }
    
    void CreateGround()
    {
        GameObject ground = GameObject.Find("Ground");
        if (ground == null)
        {
            ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = Vector3.one * 10f;
            
            // Set ground layer
            ground.layer = LayerMask.NameToLayer("Default");
            
            // Add collider if not present
            if (ground.GetComponent<Collider>() == null)
            {
                ground.AddComponent<MeshCollider>();
            }
        }
    }
    
    void CreateCharacter()
    {
        GameObject character = GameObject.Find("AICharacter");
        if (character == null)
        {
            // Create character GameObject
            character = new GameObject("AICharacter");
            character.transform.position = new Vector3(0, 1, 0);
            
            // Add CharacterController component
            CharacterController controller = character.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.5f;
            controller.center = new Vector3(0, 1, 0);
            
            // Add character controller script
            character.AddComponent<CharacterController3D>();
            
            // Add AI vision system
            AIVisionSystem vision = character.AddComponent<AIVisionSystem>();
            
            // Create simple visual representation (capsule)
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            body.transform.SetParent(character.transform);
            body.transform.localPosition = new Vector3(0, 1, 0);
            body.transform.localScale = new Vector3(0.8f, 1f, 0.8f);
            
            // Remove collider from visual (we use CharacterController)
            Destroy(body.GetComponent<Collider>());
            
            // Create head
            GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Head";
            head.transform.SetParent(character.transform);
            head.transform.localPosition = new Vector3(0, 2.2f, 0);
            head.transform.localScale = Vector3.one * 0.6f;
            Destroy(head.GetComponent<Collider>());
            
            // Create face mesh setup
            CreateFaceMesh(character, head.transform);
            
            // Add simple animator
            SimpleCharacterAnimator animator = character.AddComponent<SimpleCharacterAnimator>();
            
            Debug.Log("Character created at position (0, 1, 0)");
        }
    }
    
    void CreateInteractableObjects()
    {
        // Create a few interactable objects
        Vector3[] positions = new Vector3[]
        {
            new Vector3(5, 0.5f, 5),
            new Vector3(-5, 0.5f, 5),
            new Vector3(5, 0.5f, -5),
            new Vector3(-5, 0.5f, -5),
            new Vector3(0, 0.5f, 8)
        };
        
        for (int i = 0; i < positions.Length; i++)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = $"InteractableObject_{i + 1}";
            obj.transform.position = positions[i];
            obj.transform.localScale = new Vector3(1, 1, 1);
            
            // Tag as interactable
            obj.tag = "Interactable";
            
            // Add interactable component
            obj.AddComponent<InteractableObject>();
            
            // Make it colorful
            Renderer renderer = obj.GetComponent<Renderer>();
            if (renderer != null)
            {
                Material mat = new Material(Shader.Find("Standard"));
                mat.color = new Color(
                    Random.Range(0.3f, 1f),
                    Random.Range(0.3f, 1f),
                    Random.Range(0.3f, 1f)
                );
                renderer.material = mat;
            }
        }
        
        Debug.Log($"Created {positions.Length} interactable objects");
    }
    
    void SetupLighting()
    {
        // Create directional light if not present
        Light mainLight = FindObjectOfType<Light>();
        if (mainLight == null || mainLight.type != LightType.Directional)
        {
            GameObject lightObj = new GameObject("Directional Light");
            Light light = lightObj.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1f;
            light.color = Color.white;
            lightObj.transform.rotation = Quaternion.Euler(50, -30, 0);
        }
        
        // Set ambient light
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.5f, 0.5f, 0.6f);
        RenderSettings.ambientEquatorColor = new Color(0.4f, 0.4f, 0.4f);
        RenderSettings.ambientGroundColor = new Color(0.2f, 0.2f, 0.2f);
    }
    
    void CreateFaceMesh(GameObject character, Transform headTransform)
    {
        // Create face mesh GameObject as child of head
        GameObject faceMeshObj = new GameObject("FaceMesh");
        faceMeshObj.transform.SetParent(headTransform);
        faceMeshObj.transform.localPosition = Vector3.zero;
        faceMeshObj.transform.localRotation = Quaternion.identity;
        faceMeshObj.transform.localScale = Vector3.one;
        
        // Add FaceMeshController component
        FaceMeshController faceController = faceMeshObj.AddComponent<FaceMeshController>();
        
        // Add FaceMeshGenerator for basic mesh (user can replace with imported mesh)
        FaceMeshGenerator faceGenerator = faceMeshObj.AddComponent<FaceMeshGenerator>();
        
        // Generate basic face mesh
        faceGenerator.GenerateSimpleFaceMesh();
        
        // Add FaceExpressionController to character
        FaceExpressionController expressionController = character.AddComponent<FaceExpressionController>();
        
        Debug.Log("Face mesh setup created. You can replace the generated mesh with an imported rigged face mesh.");
    }
}
