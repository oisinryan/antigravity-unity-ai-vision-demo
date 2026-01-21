using UnityEngine;

/// <summary>
/// Example interactable object that responds to AI character interactions
/// </summary>
public class InteractableObject : MonoBehaviour, IInteractable
{
    [Header("Interaction Settings")]
    [SerializeField] private string interactionMessage = "Object interacted!";
    [SerializeField] private Color highlightColor = Color.yellow;
    [SerializeField] private float highlightDuration = 1f;
    
    [Header("Effects")]
    [SerializeField] private bool rotateOnInteract = true;
    [SerializeField] private bool changeColorOnInteract = true;
    
    private Renderer objectRenderer;
    private Color originalColor;
    private bool isHighlighted = false;
    
    void Start()
    {
        objectRenderer = GetComponent<Renderer>();
        if (objectRenderer != null)
        {
            originalColor = objectRenderer.material.color;
        }
        
        // Ensure object has the Interactable tag
        if (!gameObject.CompareTag("Interactable"))
        {
            Debug.LogWarning($"{gameObject.name} should have 'Interactable' tag for AI vision detection");
        }
    }
    
    public void OnInteract(GameObject interactor)
    {
        Debug.Log($"{interactor.name} interacted with {gameObject.name}: {interactionMessage}");
        
        // Trigger facial expression on character
        FaceExpressionController faceController = interactor.GetComponent<FaceExpressionController>();
        if (faceController != null)
        {
            faceController.OnInteraction();
        }
        
        // Visual feedback
        if (changeColorOnInteract && objectRenderer != null)
        {
            StartCoroutine(HighlightObject());
        }
        
        // Rotation effect
        if (rotateOnInteract)
        {
            StartCoroutine(RotateObject());
        }
        
        // Play sound if available
        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.Play();
        }
    }
    
    private System.Collections.IEnumerator HighlightObject()
    {
        if (isHighlighted) yield break;
        isHighlighted = true;
        
        if (objectRenderer != null)
        {
            objectRenderer.material.color = highlightColor;
            yield return new WaitForSeconds(highlightDuration);
            objectRenderer.material.color = originalColor;
        }
        
        isHighlighted = false;
    }
    
    private System.Collections.IEnumerator RotateObject()
    {
        float rotationSpeed = 360f;
        float duration = 1f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
            elapsed += Time.deltaTime;
            yield return null;
        }
    }
    
    void OnMouseEnter()
    {
        // Optional: Highlight on mouse hover for testing
        if (objectRenderer != null && !isHighlighted)
        {
            objectRenderer.material.color = Color.Lerp(originalColor, highlightColor, 0.5f);
        }
    }
    
    void OnMouseExit()
    {
        // Restore original color
        if (objectRenderer != null && !isHighlighted)
        {
            objectRenderer.material.color = originalColor;
        }
    }
}
