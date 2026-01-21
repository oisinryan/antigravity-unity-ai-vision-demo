using UnityEngine;
using UnityEditor;
using System.Linq;

/// <summary>
/// Menu item to manually set up required tags
/// </summary>
public class SetupTags
{
    [MenuItem("AI Vision Demo/Setup Required Tags")]
    public static void SetupRequiredTags()
    {
        bool created = false;
        
        // Create Interactable tag
        if (!TagExists("Interactable"))
        {
            CreateTag("Interactable");
            created = true;
        }
        
        // Create Player tag (optional)
        if (!TagExists("Player"))
        {
            CreateTag("Player");
            created = true;
        }
        
        if (created)
        {
            Debug.Log("Required tags have been created!");
            EditorUtility.DisplayDialog("Tags Setup", 
                "Required tags have been created:\n" +
                "✓ Interactable\n" +
                "✓ Player (optional)\n\n" +
                "You can now run the demo setup.", 
                "OK");
        }
        else
        {
            EditorUtility.DisplayDialog("Tags Setup", 
                "All required tags already exist!", 
                "OK");
        }
    }
    
    static bool TagExists(string tag)
    {
        try
        {
            GameObject.FindGameObjectsWithTag(tag);
            return true;
        }
        catch
        {
            return false;
        }
    }
    
    static void CreateTag(string tag)
    {
        #if UNITY_EDITOR
        if (!UnityEditorInternal.InternalEditorUtility.tags.Contains(tag))
        {
            UnityEditorInternal.InternalEditorUtility.AddTag(tag);
            Debug.Log($"Created tag: {tag}");
        }
        #endif
    }
}
