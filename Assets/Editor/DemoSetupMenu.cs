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
}
