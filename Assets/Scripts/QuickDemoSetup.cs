using UnityEngine;
using System.Linq;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditorInternal;
#endif

/// <summary>
/// Simple standalone demo setup - just add this to any GameObject and it will create everything
/// </summary>
public class QuickDemoSetup : MonoBehaviour
{
    [ContextMenu("Create Full Demo")]
    public void CreateFullDemo()
    {
        Debug.Log("=== Creating AI Vision Character Demo ===");
        
        // Ensure tags exist first
        EnsureTagsExist();
        
        // Create ground
        CreateGround();
        
        // Create character with all components
        CreateCharacter();
        
        // Create interactable objects
        CreateInteractables();
        
        // Setup camera
        SetupCamera();
        
        // Setup lighting
        SetupLighting();
        
        Debug.Log("=== Demo Created Successfully! ===");
        Debug.Log("Press Play to see the character in action!");
    }
    
    void EnsureTagsExist()
    {
        #if UNITY_EDITOR
        if (!InternalEditorUtility.tags.Contains("Interactable"))
        {
            InternalEditorUtility.AddTag("Interactable");
            Debug.Log("Created 'Interactable' tag");
        }
        #endif
    }
    
    void CreateGround()
    {
        if (GameObject.Find("Ground") != null) return;
        
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = Vector3.one * 10f;
        
        Material groundMat = new Material(Shader.Find("Standard"));
        groundMat.color = new Color(0.3f, 0.5f, 0.3f);
        ground.GetComponent<Renderer>().material = groundMat;
        
        Debug.Log("✓ Ground created");
    }
    
    void CreateCharacter()
    {
        if (GameObject.Find("AICharacter") != null) return;
        
        // Main character object
        GameObject character = new GameObject("AICharacter");
        character.transform.position = new Vector3(0, 1, 0);
        
        // Character Controller
        CharacterController cc = character.AddComponent<CharacterController>();
        cc.height = 2f;
        cc.radius = 0.5f;
        cc.center = new Vector3(0, 1, 0);
        
        // Scripts
        character.AddComponent<CharacterController3D>();
        character.AddComponent<AIVisionSystem>();
        character.AddComponent<SimpleCharacterAnimator>();
        character.AddComponent<FaceExpressionController>();
        
        // Visual - Body
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Body";
        body.transform.SetParent(character.transform);
        body.transform.localPosition = new Vector3(0, 1, 0);
        body.transform.localScale = new Vector3(0.8f, 1f, 0.8f);
        if (Application.isPlaying)
            Destroy(body.GetComponent<Collider>());
        else
            DestroyImmediate(body.GetComponent<Collider>());
        Material bodyMat = new Material(Shader.Find("Standard"));
        bodyMat.color = new Color(0.2f, 0.4f, 0.8f);
        body.GetComponent<Renderer>().material = bodyMat;
        
        // Visual - Head
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "Head";
        head.transform.SetParent(character.transform);
        head.transform.localPosition = new Vector3(0, 2.2f, 0);
        head.transform.localScale = Vector3.one * 0.6f;
        if (Application.isPlaying)
            Destroy(head.GetComponent<Collider>());
        else
            DestroyImmediate(head.GetComponent<Collider>());
        Material headMat = new Material(Shader.Find("Standard"));
        headMat.color = new Color(1f, 0.9f, 0.8f);
        head.GetComponent<Renderer>().material = headMat;
        
        // Face mesh
        GameObject faceObj = new GameObject("FaceMesh");
        faceObj.transform.SetParent(head.transform);
        faceObj.transform.localPosition = Vector3.zero;
        faceObj.transform.localScale = Vector3.one;
        
        FaceMeshGenerator generator = faceObj.AddComponent<FaceMeshGenerator>();
        generator.GenerateSimpleFaceMesh();
        
        // Ensure FaceMeshController is added after mesh generation
        FaceMeshController faceController = faceObj.GetComponent<FaceMeshController>();
        if (faceController == null)
        {
            faceController = faceObj.AddComponent<FaceMeshController>();
        }
        
        Debug.Log("✓ Character created with AI vision system");
    }
    
    void CreateInteractables()
    {
        // Ensure tag exists before doing anything
        #if UNITY_EDITOR
        if (!InternalEditorUtility.tags.Contains("Interactable"))
        {
            InternalEditorUtility.AddTag("Interactable");
            Debug.Log("Created 'Interactable' tag");
        }
        #endif
        
        // Remove existing interactables (only if tag exists)
        try
        {
            GameObject[] existing = GameObject.FindGameObjectsWithTag("Interactable");
            foreach (GameObject obj in existing)
            {
                if (Application.isPlaying)
                    Destroy(obj);
                else
                    DestroyImmediate(obj);
            }
        }
        catch
        {
            // Tag doesn't exist yet, that's okay - we'll create it above
        }
        
        // Create 8 objects in a circle
        int count = 8;
        float radius = 7f;
        
        for (int i = 0; i < count; i++)
        {
            float angle = (i / (float)count) * 360f * Mathf.Deg2Rad;
            Vector3 pos = new Vector3(
                Mathf.Cos(angle) * radius,
                0.5f,
                Mathf.Sin(angle) * radius
            );
            
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = $"Interactable_{i + 1}";
            obj.transform.position = pos;
            
            // Set tag - should exist now
            try
            {
                obj.tag = "Interactable";
            }
            catch (UnityException ex)
            {
                Debug.LogError($"Could not set Interactable tag: {ex.Message}");
                Debug.LogError("Please add 'Interactable' tag manually in Edit > Project Settings > Tags and Layers");
            }
            
            obj.AddComponent<InteractableObject>();
            
            // Colorful material
            Material mat = new Material(Shader.Find("Standard"));
            float hue = i / (float)count;
            mat.color = Color.HSVToRGB(hue, 0.8f, 0.9f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", mat.color * 0.5f);
            obj.GetComponent<Renderer>().material = mat;
            
            // Glow light
            Light light = obj.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = mat.color;
            light.intensity = 1f;
            light.range = 3f;
        }
        
        Debug.Log($"✓ Created {count} interactable objects");
    }
    
    void SetupCamera()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            cam = camObj.AddComponent<Camera>();
            camObj.tag = "MainCamera";
            camObj.AddComponent<AudioListener>();
        }
        
        cam.transform.position = new Vector3(0, 8, -10);
        cam.transform.rotation = Quaternion.Euler(30, 0, 0);
        
        if (cam.GetComponent<DemoCameraController>() == null)
        {
            cam.gameObject.AddComponent<DemoCameraController>();
        }
        
        Debug.Log("✓ Camera setup complete");
    }
    
    void SetupLighting()
    {
        Light mainLight = FindObjectOfType<Light>();
        if (mainLight == null || mainLight.type != LightType.Directional)
        {
            GameObject lightObj = new GameObject("Directional Light");
            Light light = lightObj.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            light.color = Color.white;
            lightObj.transform.rotation = Quaternion.Euler(50, -30, 0);
        }
        
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.5f, 0.5f, 0.6f);
        RenderSettings.ambientEquatorColor = new Color(0.4f, 0.4f, 0.4f);
        RenderSettings.ambientGroundColor = new Color(0.2f, 0.2f, 0.2f);
        
        Debug.Log("✓ Lighting setup complete");
    }
}
