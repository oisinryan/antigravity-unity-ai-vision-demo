using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// AI Vision System that uses camera input to detect objects and interact with them
/// </summary>
public class AIVisionSystem : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private Camera visionCamera;
    [SerializeField] private int textureWidth = 640;
    [SerializeField] private int textureHeight = 480;
    
    [Header("Detection Settings")]
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float fieldOfView = 60f;
    [SerializeField] private LayerMask detectableLayers;
    
    [Header("Target Detection")]
    [SerializeField] private string[] targetTags = { "Interactable", "Player", "Enemy" };
    [SerializeField] private Color detectionColor = Color.green;
    
    [Header("References")]
    [SerializeField] private CharacterController3D characterController;
    
    private RenderTexture renderTexture;
    private Texture2D cameraTexture;
    private List<DetectedObject> detectedObjects = new List<DetectedObject>();
    
    public class DetectedObject
    {
        public GameObject obj;
        public Vector3 position;
        public float distance;
        public string tag;
        public float detectionTime;
    }
    
    void Start()
    {
        // Get or create vision camera
        if (visionCamera == null)
        {
            GameObject camObj = new GameObject("VisionCamera");
            camObj.transform.SetParent(transform);
            camObj.transform.localPosition = new Vector3(0, 1.6f, 0); // Eye level
            visionCamera = camObj.AddComponent<Camera>();
            visionCamera.fieldOfView = fieldOfView;
            visionCamera.nearClipPlane = 0.1f;
            visionCamera.farClipPlane = detectionRange;
            visionCamera.cullingMask = detectableLayers;
        }
        
        // Create render texture for vision processing
        renderTexture = new RenderTexture(textureWidth, textureHeight, 24);
        visionCamera.targetTexture = renderTexture;
        cameraTexture = new Texture2D(textureWidth, textureHeight, TextureFormat.RGB24, false);
        
        // Get character controller if not assigned
        if (characterController == null)
        {
            characterController = GetComponent<CharacterController3D>();
        }
        
        // Start continuous detection
        InvokeRepeating(nameof(ProcessVision), 0.1f, 0.1f);
    }
    
    void Update()
    {
        // Manual detection trigger (for testing)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            DetectObjects();
        }
    }
    
    /// <summary>
    /// Process vision input and detect objects
    /// </summary>
    void ProcessVision()
    {
        DetectObjects();
        ReactToDetections();
    }
    
    /// <summary>
    /// Detect objects in the vision field
    /// </summary>
    void DetectObjects()
    {
        detectedObjects.Clear();
        
        // Get all objects in range
        Collider[] colliders = Physics.OverlapSphere(transform.position, detectionRange, detectableLayers);
        
        foreach (Collider col in colliders)
        {
            // Check if object is in field of view
            Vector3 directionToObject = (col.transform.position - visionCamera.transform.position).normalized;
            float angle = Vector3.Angle(visionCamera.transform.forward, directionToObject);
            
            if (angle <= fieldOfView / 2f)
            {
                // Check if object has a target tag
                foreach (string tag in targetTags)
                {
                    if (col.CompareTag(tag))
                    {
                        // Check line of sight
                        RaycastHit hit;
                        if (Physics.Raycast(visionCamera.transform.position, directionToObject, out hit, detectionRange))
                        {
                            if (hit.collider == col)
                            {
                                DetectedObject detected = new DetectedObject
                                {
                                    obj = col.gameObject,
                                    position = col.transform.position,
                                    distance = hit.distance,
                                    tag = tag,
                                    detectionTime = Time.time
                                };
                                detectedObjects.Add(detected);
                                
                                // Visual feedback
                                Debug.DrawLine(visionCamera.transform.position, col.transform.position, detectionColor, 0.1f);
                            }
                        }
                    }
                }
            }
        }
    }
    
    /// <summary>
    /// React to detected objects
    /// </summary>
    void ReactToDetections()
    {
        if (detectedObjects.Count == 0)
        {
            characterController?.StopMovement();
            return;
        }
        
        // Find closest detected object
        DetectedObject closest = null;
        float minDistance = float.MaxValue;
        
        foreach (DetectedObject obj in detectedObjects)
        {
            if (obj.distance < minDistance)
            {
                minDistance = obj.distance;
                closest = obj;
            }
        }
        
        if (closest != null)
        {
            // Move towards the detected object
            if (closest.distance > 2f)
            {
                characterController?.MoveTowards(closest.position);
            }
            else
            {
                // Close enough to interact
                characterController?.StopMovement();
                InteractWithObject(closest.obj);
            }
        }
    }
    
    /// <summary>
    /// Interact with a detected object
    /// </summary>
    void InteractWithObject(GameObject obj)
    {
        IInteractable interactable = obj.GetComponent<IInteractable>();
        if (interactable != null)
        {
            interactable.OnInteract(gameObject);
            characterController?.PerformAction("Interact");
        }
        else
        {
            Debug.Log($"Detected object: {obj.name} (Tag: {obj.tag})");
            characterController?.PerformAction("Wave");
        }
    }
    
    /// <summary>
    /// Get current camera feed as texture
    /// </summary>
    public Texture2D GetCameraTexture()
    {
        RenderTexture.active = renderTexture;
        cameraTexture.ReadPixels(new Rect(0, 0, textureWidth, textureHeight), 0, 0);
        cameraTexture.Apply();
        RenderTexture.active = null;
        return cameraTexture;
    }
    
    /// <summary>
    /// Get all currently detected objects
    /// </summary>
    public List<DetectedObject> GetDetectedObjects()
    {
        return new List<DetectedObject>(detectedObjects);
    }
    
    void OnDrawGizmosSelected()
    {
        if (visionCamera != null)
        {
            // Draw vision cone
            Gizmos.color = Color.yellow;
            Vector3 forward = visionCamera.transform.forward * detectionRange;
            Vector3 right = visionCamera.transform.right * Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad) * detectionRange;
            Vector3 up = visionCamera.transform.up * Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad) * detectionRange;
            
            Gizmos.DrawLine(visionCamera.transform.position, visionCamera.transform.position + forward);
            Gizmos.DrawLine(visionCamera.transform.position, visionCamera.transform.position + forward + right + up);
            Gizmos.DrawLine(visionCamera.transform.position, visionCamera.transform.position + forward - right + up);
            Gizmos.DrawLine(visionCamera.transform.position, visionCamera.transform.position + forward + right - up);
            Gizmos.DrawLine(visionCamera.transform.position, visionCamera.transform.position + forward - right - up);
        }
    }
    
    void OnDestroy()
    {
        if (renderTexture != null)
        {
            renderTexture.Release();
        }
        if (cameraTexture != null)
        {
            Destroy(cameraTexture);
        }
    }
}
