using UnityEngine;

/// <summary>
/// Debug tool to visualize AI vision system in real-time
/// </summary>
public class VisionDebugger : MonoBehaviour
{
    [Header("Debug Settings")]
    [SerializeField] private bool showVisionCone = true;
    [SerializeField] private bool showDetectionRays = true;
    [SerializeField] private bool showDetectedObjects = true;
    [SerializeField] private Color visionConeColor = new Color(1f, 1f, 0f, 0.3f);
    [SerializeField] private Color detectionRayColor = Color.green;
    [SerializeField] private Color detectedObjectColor = Color.red;
    
    private AIVisionSystem visionSystem;
    
    void Start()
    {
        visionSystem = FindObjectOfType<AIVisionSystem>();
        if (visionSystem == null)
        {
            Debug.LogWarning("VisionDebugger: AIVisionSystem not found in scene");
            enabled = false;
        }
    }
    
    void OnDrawGizmos()
    {
        if (visionSystem == null || !Application.isPlaying) return;
        
        var detectedObjects = visionSystem.GetDetectedObjects();
        Camera visionCam = visionSystem.GetComponentInChildren<Camera>();
        
        // Draw vision cone
        if (showVisionCone && visionCam != null)
        {
            Gizmos.color = visionConeColor;
            float detectionRange = 10f; // Default, could be retrieved from AIVisionSystem if made public
            float fieldOfView = visionCam.fieldOfView;
            
            Vector3 forward = visionCam.transform.forward * detectionRange;
            Vector3 right = visionCam.transform.right * Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad) * detectionRange;
            Vector3 up = visionCam.transform.up * Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad) * detectionRange;
            
            // Draw vision cone edges
            Gizmos.DrawLine(visionCam.transform.position, visionCam.transform.position + forward);
            Gizmos.DrawLine(visionCam.transform.position, visionCam.transform.position + forward + right + up);
            Gizmos.DrawLine(visionCam.transform.position, visionCam.transform.position + forward - right + up);
            Gizmos.DrawLine(visionCam.transform.position, visionCam.transform.position + forward + right - up);
            Gizmos.DrawLine(visionCam.transform.position, visionCam.transform.position + forward - right - up);
            
            // Draw cone base
            Gizmos.DrawLine(visionCam.transform.position + forward + right + up, visionCam.transform.position + forward - right + up);
            Gizmos.DrawLine(visionCam.transform.position + forward - right + up, visionCam.transform.position + forward - right - up);
            Gizmos.DrawLine(visionCam.transform.position + forward - right - up, visionCam.transform.position + forward + right - up);
            Gizmos.DrawLine(visionCam.transform.position + forward + right - up, visionCam.transform.position + forward + right + up);
        }
        
        // Draw detection rays
        if (showDetectionRays && visionCam != null)
        {
            Gizmos.color = detectionRayColor;
            foreach (var obj in detectedObjects)
            {
                Gizmos.DrawLine(visionCam.transform.position, obj.position);
            }
        }
        
        // Draw detected objects
        if (showDetectedObjects)
        {
            Gizmos.color = detectedObjectColor;
            foreach (var obj in detectedObjects)
            {
                Gizmos.DrawWireSphere(obj.position, 0.5f);
            }
        }
    }
    
    void OnGUI()
    {
        if (visionSystem == null) return;
        
        var detectedObjects = visionSystem.GetDetectedObjects();
        
        // Display debug info
        GUIStyle style = new GUIStyle();
        style.fontSize = 16;
        style.normal.textColor = Color.white;
        style.fontStyle = FontStyle.Bold;
        
        GUI.Label(new Rect(10, 10, 300, 30), $"AI Vision Debug", style);
        GUI.Label(new Rect(10, 40, 300, 30), $"Detected Objects: {detectedObjects.Count}");
        
        if (detectedObjects.Count > 0)
        {
            GUI.Label(new Rect(10, 70, 300, 30), $"Closest: {detectedObjects[0].obj.name}");
            GUI.Label(new Rect(10, 100, 300, 30), $"Distance: {detectedObjects[0].distance:F2}m");
        }
    }
}
