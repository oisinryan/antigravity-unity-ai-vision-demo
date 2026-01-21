using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;
using System.IO;

/// <summary>
/// Comprehensive CLI tools for Unity batch mode operations.
/// Run from command line with: Unity.exe -batchmode -quit -projectPath "path" -executeMethod UnityCliTools.MethodName
/// </summary>
public static class UnityCliTools
{
    // ============================================
    // SCENE SETUP COMMANDS
    // ============================================
    
    /// <summary>
    /// Creates the full AI Vision demo scene and saves it.
    /// CLI: -executeMethod UnityCliTools.SetupDemoScene
    /// </summary>
    public static void SetupDemoScene()
    {
        Log("=== CLI: Setting up Demo Scene ===");
        
        try
        {
            // Create new scene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
            EditorSceneManager.SetActiveScene(scene);
            
            // Ensure required tags exist
            EnsureTagExists("Interactable");
            
            // Create setup object and run
            var go = new GameObject("Setup");
            var setup = go.AddComponent<QuickDemoSetup>();
            setup.CreateFullDemo();
            
            // Save scene
            string scenePath = "Assets/AIVisionDemo.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            AssetDatabase.SaveAssets();
            
            Log($"Demo scene saved to: {scenePath}");
            Log("=== CLI: Demo Scene Setup Complete ===");
        }
        catch (Exception ex)
        {
            LogError($"Failed to setup demo scene: {ex.Message}");
            EditorApplication.Exit(1);
        }
    }
    
    /// <summary>
    /// Creates the smiley face tracking demo scene.
    /// CLI: -executeMethod UnityCliTools.SetupSmileyFaceScene
    /// </summary>
    public static void SetupSmileyFaceScene()
    {
        Log("=== CLI: Setting up Smiley Face Scene ===");
        
        try
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
            EditorSceneManager.SetActiveScene(scene);
            
            // Create setup object
            var go = new GameObject("SmileyFaceSetup");
            var setup = go.AddComponent<SmileyFaceSetup>();
            setup.CreateEnhancedSmileyFace();
            
            string scenePath = "Assets/SmileyFaceDemo.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            AssetDatabase.SaveAssets();
            
            Log($"Smiley face scene saved to: {scenePath}");
            Log("=== CLI: Smiley Face Scene Setup Complete ===");
        }
        catch (Exception ex)
        {
            LogError($"Failed to setup smiley face scene: {ex.Message}");
            EditorApplication.Exit(1);
        }
    }
    
    /// <summary>
    /// Creates the HTML5 face tracking demo scene with WebSocket bridge.
    /// CLI: -executeMethod UnityCliTools.SetupHtml5FaceTrackingScene
    /// </summary>
    public static void SetupHtml5FaceTrackingScene()
    {
        Log("=== CLI: Setting up HTML5 Face Tracking Scene ===");
        
        try
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
            EditorSceneManager.SetActiveScene(scene);
            
            // Create main camera
            Camera cam = Camera.main;
            if (cam == null)
            {
                var camObj = new GameObject("Main Camera");
                cam = camObj.AddComponent<Camera>();
                camObj.tag = "MainCamera";
                camObj.AddComponent<AudioListener>();
            }
            cam.transform.position = new Vector3(0, 0, -10);
            cam.backgroundColor = new Color(0.1f, 0.1f, 0.15f);
            
            // Create Canvas
            var canvasObj = new GameObject("Canvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
            canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            
            // Create HTML5 Face Pipe bridge
            var bridgeObj = new GameObject("Html5FacePipe");
            bridgeObj.AddComponent<Html5FacePipe>();
            
            // Create smiley face setup
            var setupObj = new GameObject("SmileySetup");
            var setup = setupObj.AddComponent<SmileyFaceSetup>();
            setup.CreateEnhancedSmileyFace();
            
            // Wire up the HTML5 pipe to the smiley face
            var smiley = GameObject.FindObjectOfType<EnhancedSmileyFace>();
            var pipe = bridgeObj.GetComponent<Html5FacePipe>();
            if (smiley != null && pipe != null)
            {
                pipe.smiley = smiley;
            }
            
            string scenePath = "Assets/Html5FaceTrackingDemo.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            AssetDatabase.SaveAssets();
            
            Log($"HTML5 face tracking scene saved to: {scenePath}");
            Log("=== CLI: HTML5 Face Tracking Scene Setup Complete ===");
        }
        catch (Exception ex)
        {
            LogError($"Failed to setup HTML5 face tracking scene: {ex.Message}");
            EditorApplication.Exit(1);
        }
    }
    
    /// <summary>
    /// Creates the HtmlTracker scene - a clean HTML5 face tracking scene.
    /// CLI: -executeMethod UnityCliTools.SetupHtmlTrackerScene
    /// </summary>
    public static void SetupHtmlTrackerScene()
    {
        Log("=== CLI: Setting up HtmlTracker Scene ===");
        
        try
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
            EditorSceneManager.SetActiveScene(scene);
            
            // Create main camera
            Camera cam = Camera.main;
            if (cam == null)
            {
                var camObj = new GameObject("Main Camera");
                cam = camObj.AddComponent<Camera>();
                camObj.tag = "MainCamera";
                camObj.AddComponent<AudioListener>();
            }
            cam.transform.position = new Vector3(0, 0, -10);
            cam.backgroundColor = new Color(0.05f, 0.05f, 0.1f);
            
            // Create Canvas for UI
            var canvasObj = new GameObject("Canvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
            canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            
            // Create HTML5 Face Pipe bridge
            var bridgeObj = new GameObject("Html5FacePipe");
            bridgeObj.AddComponent<Html5FacePipe>();
            
            // Create smiley face
            var setupObj = new GameObject("SmileySetup");
            var setup = setupObj.AddComponent<SmileyFaceSetup>();
            setup.CreateEnhancedSmileyFace();
            
            // Wire up the HTML5 pipe to the smiley face
            var smiley = GameObject.FindFirstObjectByType<EnhancedSmileyFace>();
            var pipe = bridgeObj.GetComponent<Html5FacePipe>();
            if (smiley != null && pipe != null)
            {
                pipe.smiley = smiley;
            }
            
            // Add lighting
            var lightObj = new GameObject("Directional Light");
            var light = lightObj.AddComponent<Light>();
            light.type = LightType.Directional;
            lightObj.transform.rotation = Quaternion.Euler(50, -30, 0);
            
            string scenePath = "Assets/HtmlTracker.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            AssetDatabase.SaveAssets();
            
            Log($"HtmlTracker scene saved to: {scenePath}");
            Log("=== CLI: HtmlTracker Scene Setup Complete ===");
        }
        catch (Exception ex)
        {
            LogError($"Failed to setup HtmlTracker scene: {ex.Message}");
            EditorApplication.Exit(1);
        }
    }
    
    // ============================================
    // BUILD COMMANDS
    // ============================================
    
    /// <summary>
    /// Builds the project for Windows.
    /// CLI: -executeMethod UnityCliTools.BuildWindows
    /// </summary>
    public static void BuildWindows()
    {
        Log("=== CLI: Building for Windows ===");
        
        try
        {
            string[] scenes = GetBuildScenes();
            string buildPath = "Builds/Windows/AIVisionDemo.exe";
            
            // Ensure build directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(buildPath));
            
            var report = BuildPipeline.BuildPlayer(scenes, buildPath, BuildTarget.StandaloneWindows64, BuildOptions.None);
            
            if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                Log($"Build succeeded: {buildPath}");
            }
            else
            {
                LogError($"Build failed with {report.summary.totalErrors} errors");
                EditorApplication.Exit(1);
            }
        }
        catch (Exception ex)
        {
            LogError($"Build failed: {ex.Message}");
            EditorApplication.Exit(1);
        }
    }
    
    // ============================================
    // TEST COMMANDS
    // ============================================
    
    /// <summary>
    /// Runs all EditMode tests.
    /// CLI: -executeMethod UnityCliTools.RunTests
    /// </summary>
    public static void RunTests()
    {
        Log("=== CLI: Running EditMode Tests ===");
        
        // Unity Test Framework handles this via -runTests flag
        // This method is for custom test orchestration if needed
        Log("Use: Unity.exe -runTests -testPlatform EditMode -projectPath \"path\"");
    }
    
    // ============================================
    // UTILITY COMMANDS
    // ============================================
    
    /// <summary>
    /// Refreshes the asset database.
    /// CLI: -executeMethod UnityCliTools.RefreshAssets
    /// </summary>
    public static void RefreshAssets()
    {
        Log("=== CLI: Refreshing Assets ===");
        AssetDatabase.Refresh();
        Log("Asset refresh complete.");
    }
    
    /// <summary>
    /// Clears all PlayerPrefs.
    /// CLI: -executeMethod UnityCliTools.ClearPlayerPrefs
    /// </summary>
    public static void ClearPlayerPrefs()
    {
        Log("=== CLI: Clearing PlayerPrefs ===");
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Log("PlayerPrefs cleared.");
    }
    
    /// <summary>
    /// Prints project info.
    /// CLI: -executeMethod UnityCliTools.PrintProjectInfo
    /// </summary>
    public static void PrintProjectInfo()
    {
        Log("=== Project Info ===");
        Log($"Unity Version: {Application.unityVersion}");
        Log($"Project Path: {Application.dataPath}");
        Log($"Platform: {Application.platform}");
        Log($"Product Name: {Application.productName}");
        Log("====================");
    }
    
    // ============================================
    // HELPERS
    // ============================================
    
    private static void EnsureTagExists(string tagName)
    {
        if (System.Array.IndexOf(UnityEditorInternal.InternalEditorUtility.tags, tagName) < 0)
        {
            UnityEditorInternal.InternalEditorUtility.AddTag(tagName);
            Log($"Created tag: {tagName}");
        }
    }
    
    private static string[] GetBuildScenes()
    {
        var scenes = new System.Collections.Generic.List<string>();
        foreach (var scene in EditorBuildSettings.scenes)
        {
            if (scene.enabled)
            {
                scenes.Add(scene.path);
            }
        }
        
        // Fallback to demo scene if no scenes configured
        if (scenes.Count == 0)
        {
            if (File.Exists("Assets/AIVisionDemo.unity"))
            {
                scenes.Add("Assets/AIVisionDemo.unity");
            }
        }
        
        return scenes.ToArray();
    }
    
    private static void Log(string message)
    {
        Debug.Log($"[CLI] {message}");
        Console.WriteLine($"[CLI] {message}");
    }
    
    private static void LogError(string message)
    {
        Debug.LogError($"[CLI ERROR] {message}");
        Console.Error.WriteLine($"[CLI ERROR] {message}");
    }
}
