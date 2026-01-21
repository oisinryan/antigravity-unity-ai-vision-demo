using UnityEngine;

/// <summary>
/// High-level controller for facial expressions based on character state and interactions
/// </summary>
public class FaceExpressionController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private FaceMeshController faceMeshController;
    [SerializeField] private CharacterController3D characterController;
    [SerializeField] private AIVisionSystem visionSystem;
    
    [Header("Expression Settings")]
    [SerializeField] private float expressionChangeSpeed = 2f;
    [SerializeField] private bool autoExpress = true;
    
    [Header("State-Based Expressions")]
    [SerializeField] private string idleExpression = "Neutral";
    [SerializeField] private string walkingExpression = "Neutral";
    [SerializeField] private string runningExpression = "Neutral";
    [SerializeField] private string detectingExpression = "Surprised";
    [SerializeField] private string interactingExpression = "Smile";
    
    private string currentExpression = "";
    private float lastInteractionTime = 0f;
    private float interactionExpressionDuration = 2f;
    
    void Start()
    {
        // Find components if not assigned
        if (faceMeshController == null)
        {
            faceMeshController = GetComponentInChildren<FaceMeshController>();
        }
        
        if (characterController == null)
        {
            characterController = GetComponent<CharacterController3D>();
        }
        
        if (visionSystem == null)
        {
            visionSystem = GetComponent<AIVisionSystem>();
        }
        
        if (faceMeshController == null)
        {
            Debug.LogWarning("FaceExpressionController: No FaceMeshController found. Facial expressions disabled.");
            enabled = false;
        }
        else
        {
            // Apply expression change speed to the face mesh controller
            faceMeshController.BlendShapeSpeed = expressionChangeSpeed;
        }
    }
    
    void Update()
    {
        if (!autoExpress || faceMeshController == null) return;
        
        UpdateExpressionBasedOnState();
    }
    
    void UpdateExpressionBasedOnState()
    {
        string targetExpression = idleExpression;
        
        // Check if recently interacted
        if (Time.time - lastInteractionTime < interactionExpressionDuration)
        {
            targetExpression = interactingExpression;
        }
        // Check if detecting objects
        else if (visionSystem != null)
        {
            var detectedObjects = visionSystem.GetDetectedObjects();
            if (detectedObjects.Count > 0)
            {
                targetExpression = detectingExpression;
            }
            // Check movement state
            else if (characterController != null)
            {
                // Try to get movement speed from animator or character controller
                Animator animator = characterController.GetComponent<Animator>();
                if (animator != null)
                {
                    float speed = animator.GetFloat("Speed");
                    if (speed > 0.1f)
                    {
                        targetExpression = speed > 3f ? runningExpression : walkingExpression;
                    }
                }
            }
        }
        
        // Only change expression if we have a valid expression name and it's different
        if (!string.IsNullOrEmpty(targetExpression) && targetExpression != currentExpression)
        {
            SetExpression(targetExpression);
        }
    }
    
    /// <summary>
    /// Set a facial expression
    /// </summary>
    public void SetExpression(string expressionName)
    {
        if (faceMeshController != null)
        {
            faceMeshController.SetExpression(expressionName);
            currentExpression = expressionName;
        }
    }
    
    /// <summary>
    /// Trigger an expression for a duration
    /// </summary>
    public void TriggerExpression(string expressionName, float duration)
    {
        SetExpression(expressionName);
        lastInteractionTime = Time.time;
        interactionExpressionDuration = duration;
    }
    
    /// <summary>
    /// Called when character interacts with something
    /// </summary>
    public void OnInteraction()
    {
        TriggerExpression(interactingExpression, 2f);
    }
    
    /// <summary>
    /// Called when character detects something
    /// </summary>
    public void OnDetection()
    {
        if (currentExpression != interactingExpression)
        {
            SetExpression(detectingExpression);
        }
    }
}
