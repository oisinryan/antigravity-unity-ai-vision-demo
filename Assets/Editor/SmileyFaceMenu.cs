using UnityEngine;
using UnityEditor;

/// <summary>
/// Editor menu for smiley face tracker setup
/// </summary>
public class SmileyFaceMenu
{
    [MenuItem("AI Vision Demo/Setup Smiley Face Tracker")]
    public static void SetupSmileyFaceTracker()
    {
        // Find or create setup script
        SmileyFaceSetup setup = Object.FindObjectOfType<SmileyFaceSetup>();
        if (setup == null)
        {
            GameObject setupObj = new GameObject("SmileyFaceSetup");
            setup = setupObj.AddComponent<SmileyFaceSetup>();
        }
        
        // Run setup
        setup.SetupSmileyFaceTracker();
        
        EditorUtility.DisplayDialog("Smiley Face Tracker Setup", 
            "Smiley face tracker has been set up!\n\n" +
            "✓ Webcam display\n" +
            "✓ Face tracker\n" +
            "✓ Animated smiley face\n\n" +
            "Press Play to start tracking!\n\n" +
            "Note: You may need to grant webcam permissions.",
            "OK");
    }
}
