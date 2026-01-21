using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using System.Linq;

/// <summary>
/// Editor menu for quick demo setup
/// </summary>
public class DemoSetupMenu : EditorWindow
{
    [MenuItem("AI Vision Demo/Setup Demo Scene")]
    public static void SetupDemoScene()
    {
        // Ensure we're in a scene
        if (UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene().name == "")
        {
            Debug.LogWarning("Please save your scene first!");
            return;
        }
        
        // Ensure tags exist first
        SetupRequiredTags();
        
        // Use QuickDemoSetup for simpler setup
        QuickDemoSetup setup = FindObjectOfType<QuickDemoSetup>();
        if (setup == null)
        {
            GameObject setupObj = new GameObject("QuickDemoSetup");
            setup = setupObj.AddComponent<QuickDemoSetup>();
        }
        
        // Create demo
        setup.CreateFullDemo();
        
        Debug.Log("Demo scene setup complete! Press Play to start the demo.");
        EditorUtility.DisplayDialog("Demo Setup Complete!", 
            "Demo scene has been set up!\n\n" +
            "✓ Ground plane\n" +
            "✓ AI Character with vision\n" +
            "✓ 8 Interactable objects\n" +
            "✓ Camera and lighting\n\n" +
            "Press Play (▶️) to launch!\n\n" +
            "Controls:\n" +
            "• WASD - Move\n" +
            "• Space - Jump\n" +
            "• Right-click - Rotate camera", 
            "OK");
    }
    
    static void SetupRequiredTags()
    {
        // Create Interactable tag if it doesn't exist
        if (!UnityEditorInternal.InternalEditorUtility.tags.Contains("Interactable"))
        {
            UnityEditorInternal.InternalEditorUtility.AddTag("Interactable");
            Debug.Log("Created 'Interactable' tag");
        }
    }
    
    [MenuItem("AI Vision Demo/Create New Demo Scene")]
    public static void CreateNewDemoScene()
    {
        // Create new scene
        var scene = UnityEditor.SceneManagement.EditorSceneManager.NewScene(
            UnityEditor.SceneManagement.NewSceneSetup.DefaultGameObjects);
        
        // Setup demo
        SetupDemoScene();
        
        // Save scene
        string path = "Assets/AIVisionDemo.unity";
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene, path);
        Debug.Log($"Demo scene saved to {path}");
    }
    
    [MenuItem("AI Vision Demo/Quick Start Guide")]
    public static void ShowQuickStart()
    {
        string message = 
            "AI VISION CHARACTER DEMO - QUICK START\n\n" +
            "1. Use 'AI Vision Demo > Setup Demo Scene' to setup\n" +
            "2. Press Play (▶️) to launch\n\n" +
            "CONTROLS:\n" +
            "• WASD - Move character\n" +
            "• Space - Jump\n" +
            "• Right-click + Drag - Rotate camera\n" +
            "• Scroll - Zoom camera\n" +
            "• H - Toggle instructions\n\n" +
            "The character will automatically:\n" +
            "• Detect objects with AI vision\n" +
            "• Move towards detected objects\n" +
            "• Interact when close\n" +
            "• Show facial expressions";
        
        EditorUtility.DisplayDialog("Quick Start Guide", message, "Got it!");
    }
    
    [MenuItem("AI Vision Demo/Create HtmlTracker Scene")]
    public static void CreateHtmlTrackerScene()
    {
        // Create new scene
        var scene = UnityEditor.SceneManagement.EditorSceneManager.NewScene(
            UnityEditor.SceneManagement.NewSceneSetup.DefaultGameObjects);
        UnityEditor.SceneManagement.EditorSceneManager.SetActiveScene(scene);
        
        // Create main camera
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            cam = camObj.AddComponent<Camera>();
            camObj.tag = "MainCamera";
            camObj.AddComponent<AudioListener>();
        }
        cam.transform.position = new Vector3(0, 0, -10);
        cam.backgroundColor = new Color(0.05f, 0.05f, 0.1f);
        
        // Create Canvas for UI
        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
        canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        
        // Create HTML5 Face Pipe bridge
        GameObject bridgeObj = new GameObject("Html5FacePipe");
        bridgeObj.AddComponent<Html5FacePipe>();
        
        // Create smiley face
        GameObject setupObj = new GameObject("SmileySetup");
        SmileyFaceSetup setup = setupObj.AddComponent<SmileyFaceSetup>();
        setup.CreateEnhancedSmileyFace();
        
        // Wire up the HTML5 pipe to the smiley face
        EnhancedSmileyFace smiley = FindFirstObjectByType<EnhancedSmileyFace>();
        Html5FacePipe pipe = bridgeObj.GetComponent<Html5FacePipe>();
        if (smiley != null && pipe != null)
        {
            pipe.smiley = smiley;
        }
        
        // Add lighting
        GameObject lightObj = new GameObject("Directional Light");
        Light light = lightObj.AddComponent<Light>();
        light.type = LightType.Directional;
        lightObj.transform.rotation = Quaternion.Euler(50, -30, 0);
        
        // Save scene
        string path = "Assets/HtmlTracker.unity";
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene, path);
        
        Debug.Log($"HtmlTracker scene created and saved to {path}");
        EditorUtility.DisplayDialog("HtmlTracker Scene Created", 
            $"Scene saved to: {path}\n\n" +
            "Components added:\n" +
            "• Main Camera\n" +
            "• Canvas (UI)\n" +
            "• Html5FacePipe (WebSocket bridge)\n" +
            "• EnhancedSmileyFace\n" +
            "• Directional Light\n\n" +
            "Press Play to test!", "OK");
    }
}
