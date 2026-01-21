using UnityEngine;

/// <summary>
/// 3D Character Controller for interactive character movement and basic actions
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class CharacterController3D : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float gravity = -9.81f;
    
    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.4f;
    [SerializeField] private LayerMask groundMask;
    
    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private Animator animator;
    
    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        
        // Create ground check if not assigned
        if (groundCheck == null)
        {
            GameObject groundCheckObj = new GameObject("GroundCheck");
            groundCheckObj.transform.SetParent(transform);
            groundCheckObj.transform.localPosition = new Vector3(0, -1f, 0);
            groundCheck = groundCheckObj.transform;
        }
    }
    
    void Update()
    {
        // Ground check
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        
        // Get input
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        
        // Calculate movement direction
        Vector3 move = transform.right * horizontal + transform.forward * vertical;
        controller.Move(move * moveSpeed * Time.deltaTime);
        
        // Jump
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        
        // Apply gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
        
        // Update animator
        if (animator != null)
        {
            animator.SetFloat("Speed", move.magnitude);
            animator.SetBool("IsGrounded", isGrounded);
        }
    }
    
    /// <summary>
    /// Move character towards a target position (used by AI vision system)
    /// </summary>
    public void MoveTowards(Vector3 targetPosition)
    {
        Vector3 direction = (targetPosition - transform.position).normalized;
        direction.y = 0; // Keep movement on horizontal plane
        
        if (direction.magnitude > 0.1f)
        {
            // Rotate towards target
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            
            // Move towards target
            controller.Move(direction * moveSpeed * Time.deltaTime);
            
            if (animator != null)
            {
                animator.SetFloat("Speed", moveSpeed);
            }
        }
    }
    
    /// <summary>
    /// Stop character movement
    /// </summary>
    public void StopMovement()
    {
        if (animator != null)
        {
            animator.SetFloat("Speed", 0);
        }
    }
    
    /// <summary>
    /// Perform an interaction action (wave, point, etc.)
    /// </summary>
    public void PerformAction(string actionName)
    {
        if (animator != null)
        {
            animator.SetTrigger(actionName);
        }
        Debug.Log($"Character performing action: {actionName}");
    }
}
