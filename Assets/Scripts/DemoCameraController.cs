using UnityEngine;

/// <summary>
/// Simple camera controller for the demo
/// </summary>
public class DemoCameraController : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private float rotationSpeed = 2f;
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private float minDistance = 5f;
    [SerializeField] private float maxDistance = 20f;
    [SerializeField] private Vector3 targetOffset = new Vector3(0, 1, 0);
    
    private float currentDistance = 10f;
    private float currentRotationX = 30f;
    private float currentRotationY = 0f;
    private Vector3 targetPosition = Vector3.zero;
    
    void Start()
    {
        // Find character as target
        GameObject character = GameObject.Find("AICharacter");
        if (character != null)
        {
            targetPosition = character.transform.position;
        }
        
        // Initialize camera position
        currentDistance = Vector3.Distance(transform.position, targetPosition);
        Vector3 direction = (transform.position - targetPosition).normalized;
        currentRotationY = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        currentRotationX = Vector3.Angle(Vector3.up, -direction) - 90f;
    }
    
    void LateUpdate()
    {
        // Update target position (follow character)
        GameObject character = GameObject.Find("AICharacter");
        if (character != null)
        {
            targetPosition = character.transform.position + targetOffset;
        }
        
        // Mouse rotation (right mouse button)
        if (Input.GetMouseButton(1))
        {
            currentRotationY += Input.GetAxis("Mouse X") * rotationSpeed;
            currentRotationX -= Input.GetAxis("Mouse Y") * rotationSpeed;
            currentRotationX = Mathf.Clamp(currentRotationX, 10f, 80f);
        }
        
        // Mouse scroll zoom
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0f)
        {
            currentDistance -= scroll * zoomSpeed;
            currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
        }
        
        // Calculate camera position
        float radX = currentRotationX * Mathf.Deg2Rad;
        float radY = currentRotationY * Mathf.Deg2Rad;
        
        Vector3 direction = new Vector3(
            Mathf.Sin(radY) * Mathf.Cos(radX),
            Mathf.Sin(radX),
            Mathf.Cos(radY) * Mathf.Cos(radX)
        );
        
        Vector3 desiredPosition = targetPosition - direction * currentDistance;
        
        // Smooth camera movement
        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * 5f);
        transform.LookAt(targetPosition);
    }
}
