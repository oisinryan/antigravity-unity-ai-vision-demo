using UnityEngine;
using UnityEditor;
using System.Linq;

/// <summary>
/// Editor script to ensure the Interactable tag exists
/// </summary>
[InitializeOnLoad]
public class CreateInteractableTag
{
    static CreateInteractableTag()
    {
        // Check if Interactable tag exists
        if (!TagExists("Interactable"))
        {
            CreateTag("Interactable");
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
