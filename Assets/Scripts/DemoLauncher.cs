using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Demo launcher that sets up a complete demo scene with all features
/// </summary>
public class DemoLauncher : MonoBehaviour
{
    [Header("Demo Settings")]
    [SerializeField] private bool autoSetupOnStart = true;
    [SerializeField] private bool showInstructions = true;
    
    [Header("UI References")]
    [SerializeField] private GameObject instructionPanel;
    [SerializeField] private UnityEngine.UI.Text instructionText;
    
    void Start()
    {
        if (autoSetupOnStart)
        {
            SetupDemo();
        }
        
        if (showInstructions)
        {
            ShowInstructions();
        }
    }
    
    [ContextMenu("Setup Demo Scene")]
    public void SetupDemo()
    {
        Debug.Log("=== AI Vision Character Demo Setup ===");
        
        // Setup scene using SceneSetup
        SceneSetup sceneSetup = FindObjectOfType<SceneSetup>();
        if (sceneSetup == null)
        {
            GameObject setupObj = new GameObject("SceneSetup");
            sceneSetup = setupObj.AddComponent<SceneSetup>();
        }
        
        // Call setup
        sceneSetup.SetupScene();
        
        // Setup UI
        SetupDemoUI();
        
        // Setup camera
        SetupDemoCamera();
        
        Debug.Log("Demo setup complete! Press Play to start.");
    }
    
    void ManualDemoSetup()
    {
        // Create ground
        GameObject ground = GameObject.Find("Ground");
        if (ground == null)
        {
            ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = Vector3.one * 10f;
            ground.GetComponent<Renderer>().material.color = new Color(0.3f, 0.5f, 0.3f);
        }
        
        // Create character
        GameObject character = GameObject.Find("AICharacter");
        if (character == null)
        {
            CreateDemoCharacter();
        }
        
        // Create interactable objects
        CreateDemoInteractables();
        
        // Setup lighting
        SetupDemoLighting();
    }
    
    void CreateDemoCharacter()
    {
        GameObject character = new GameObject("AICharacter");
        character.transform.position = new Vector3(0, 1, 0);
        
        // Character Controller
        CharacterController controller = character.AddComponent<CharacterController>();
        controller.height = 2f;
        controller.radius = 0.5f;
        controller.center = new Vector3(0, 1, 0);
        
        // Character scripts
        character.AddComponent<CharacterController3D>();
        character.AddComponent<AIVisionSystem>();
        character.AddComponent<SimpleCharacterAnimator>();
        
        // Visual representation
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Body";
        body.transform.SetParent(character.transform);
        body.transform.localPosition = new Vector3(0, 1, 0);
        body.transform.localScale = new Vector3(0.8f, 1f, 0.8f);
        Destroy(body.GetComponent<Collider>());
        body.GetComponent<Renderer>().material.color = new Color(0.2f, 0.4f, 0.8f);
        
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "Head";
        head.transform.SetParent(character.transform);
        head.transform.localPosition = new Vector3(0, 2.2f, 0);
        head.transform.localScale = Vector3.one * 0.6f;
        Destroy(head.GetComponent<Collider>());
        head.GetComponent<Renderer>().material.color = new Color(1f, 0.9f, 0.8f);
        
        // Face mesh
        GameObject faceMeshObj = new GameObject("FaceMesh");
        faceMeshObj.transform.SetParent(head.transform);
        faceMeshObj.transform.localPosition = Vector3.zero;
        faceMeshObj.transform.localScale = Vector3.one;
        
        FaceMeshGenerator faceGenerator = faceMeshObj.AddComponent<FaceMeshGenerator>();
        faceGenerator.GenerateSimpleFaceMesh();
        
        FaceMeshController faceController = faceMeshObj.GetComponent<FaceMeshController>();
        if (faceController == null)
        {
            faceController = faceMeshObj.AddComponent<FaceMeshController>();
        }
        
        character.AddComponent<FaceExpressionController>();
        
        Debug.Log("Demo character created!");
    }
    
    void CreateDemoInteractables()
    {
        // Create colorful interactable objects in a circle
        int count = 8;
        float radius = 7f;
        
        for (int i = 0; i < count; i++)
        {
            float angle = (i / (float)count) * 360f * Mathf.Deg2Rad;
            Vector3 position = new Vector3(
                Mathf.Cos(angle) * radius,
                0.5f,
                Mathf.Sin(angle) * radius
            );
            
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = $"InteractableObject_{i + 1}";
            obj.transform.position = position;
            obj.transform.localScale = new Vector3(1, 1, 1);
            obj.tag = "Interactable";
            
            InteractableObject interactable = obj.AddComponent<InteractableObject>();
            
            // Colorful materials
            Renderer renderer = obj.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Standard"));
            float hue = i / (float)count;
            mat.color = Color.HSVToRGB(hue, 0.8f, 0.9f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", mat.color * 0.5f);
            renderer.material = mat;
            
            // Add glow effect
            Light light = obj.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = mat.color;
            light.intensity = 1f;
            light.range = 3f;
        }
        
        Debug.Log($"Created {count} interactable objects in a circle");
    }
    
    void SetupDemoLighting()
    {
        // Main directional light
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
        
        // Ambient lighting
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.5f, 0.5f, 0.6f);
        RenderSettings.ambientEquatorColor = new Color(0.4f, 0.4f, 0.4f);
        RenderSettings.ambientGroundColor = new Color(0.2f, 0.2f, 0.2f);
    }
    
    void SetupDemoCamera()
    {
        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            mainCam = camObj.AddComponent<Camera>();
            camObj.tag = "MainCamera";
            camObj.AddComponent<AudioListener>();
        }
        
        // Position camera for good view
        mainCam.transform.position = new Vector3(0, 8, -10);
        mainCam.transform.rotation = Quaternion.Euler(30, 0, 0);
        mainCam.fieldOfView = 60f;
        
        // Add camera controller for demo
        if (mainCam.GetComponent<DemoCameraController>() == null)
        {
            mainCam.gameObject.AddComponent<DemoCameraController>();
        }
    }
    
    void SetupDemoUI()
    {
        // Create canvas if it doesn't exist
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("Canvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
            canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        }
        
        // Create instruction panel
        if (instructionPanel == null)
        {
            GameObject panelObj = new GameObject("InstructionPanel");
            panelObj.transform.SetParent(canvas.transform, false);
            
            RectTransform rect = panelObj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.02f, 0.7f);
            rect.anchorMax = new Vector2(0.4f, 0.98f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            UnityEngine.UI.Image bg = panelObj.AddComponent<UnityEngine.UI.Image>();
            bg.color = new Color(0, 0, 0, 0.7f);
            
            // Instruction text
            GameObject textObj = new GameObject("InstructionText");
            textObj.transform.SetParent(panelObj.transform, false);
            
            RectTransform textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(10, 10);
            textRect.offsetMax = new Vector2(-10, -10);
            
            instructionText = textObj.AddComponent<UnityEngine.UI.Text>();
            instructionText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            instructionText.fontSize = 14;
            instructionText.color = Color.white;
            instructionText.alignment = TextAnchor.UpperLeft;
            
            instructionPanel = panelObj;
        }
    }
    
    void ShowInstructions()
    {
        if (instructionText != null)
        {
            instructionText.text = 
                "AI VISION CHARACTER DEMO\n\n" +
                "CONTROLS:\n" +
                "• WASD / Arrow Keys - Move Character\n" +
                "• Space - Jump\n" +
                "• Mouse - Rotate Camera (hold right-click)\n" +
                "• Scroll - Zoom Camera\n\n" +
                "FEATURES:\n" +
                "• Character automatically detects objects\n" +
                "• Moves towards detected objects\n" +
                "• Interacts when close\n" +
                "• Facial expressions change based on state\n\n" +
                "Watch the character explore and interact!";
        }
    }
    
    void Update()
    {
        // Hide instructions with H key
        if (Input.GetKeyDown(KeyCode.H) && instructionPanel != null)
        {
            instructionPanel.SetActive(!instructionPanel.activeSelf);
        }
    }
}
