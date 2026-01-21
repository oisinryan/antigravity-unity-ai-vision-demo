using UnityEngine;

/// <summary>
/// Simple animator controller for the 3D character (works without Animator component)
/// </summary>
public class SimpleCharacterAnimator : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private float rotationSpeed = 5f;
    
    [Header("Body Parts (Optional)")]
    [SerializeField] private Transform head;
    [SerializeField] private Transform leftArm;
    [SerializeField] private Transform rightArm;
    [SerializeField] private Transform body;
    
    private Vector3 lastPosition;
    private float currentSpeed;
    
    void Start()
    {
        lastPosition = transform.position;
    }
    
    void Update()
    {
        // Calculate current speed
        currentSpeed = Vector3.Distance(transform.position, lastPosition) / Time.deltaTime;
        lastPosition = transform.position;
        
        // Determine if running or walking based on speed
        bool isRunning = currentSpeed > (walkSpeed + runSpeed) / 2f;
        float animationSpeed = isRunning ? runSpeed : walkSpeed;
        
        // Simple walking/running animation (bobbing)
        if (currentSpeed > 0.1f && body != null)
        {
            float bobAmount = Mathf.Sin(Time.time * animationSpeed * 2f) * (isRunning ? 0.15f : 0.1f);
            body.localPosition = new Vector3(0, bobAmount, 0);
        }
        
        // Arm swing animation
        if (currentSpeed > 0.1f)
        {
            float swingAmount = isRunning ? 40f : 30f;
            if (leftArm != null)
            {
                leftArm.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.time * animationSpeed) * swingAmount);
            }
            if (rightArm != null)
            {
                rightArm.localRotation = Quaternion.Euler(0, 0, -Mathf.Sin(Time.time * animationSpeed) * swingAmount);
            }
        }
        else
        {
            // Reset arms to default position
            if (leftArm != null)
            {
                leftArm.localRotation = Quaternion.Lerp(leftArm.localRotation, Quaternion.identity, Time.deltaTime * rotationSpeed);
            }
            if (rightArm != null)
            {
                rightArm.localRotation = Quaternion.Lerp(rightArm.localRotation, Quaternion.identity, Time.deltaTime * rotationSpeed);
            }
        }
    }
    
    /// <summary>
    /// Trigger a wave animation
    /// </summary>
    public void Wave()
    {
        if (rightArm != null)
        {
            StartCoroutine(WaveAnimation());
        }
    }
    
    private System.Collections.IEnumerator WaveAnimation()
    {
        float duration = 1f;
        float elapsed = 0f;
        Quaternion startRotation = rightArm.localRotation;
        
        while (elapsed < duration)
        {
            float wave = Mathf.Sin(elapsed * Mathf.PI * 4f) * 45f;
            rightArm.localRotation = startRotation * Quaternion.Euler(0, 0, wave);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        rightArm.localRotation = startRotation;
    }
}
