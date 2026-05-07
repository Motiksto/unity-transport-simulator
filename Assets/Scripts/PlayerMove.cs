using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 7f;
    public float groundDrag = 5f;

    [Header("Jumping")]
    public float jumpForce = 5f;
    public float jumpCooldown = 0.25f;
    public float airMultiplier = 0.4f;
    bool readyToJump = true;

    [Header("Ground Check")]
    public float playerHeight = 2f;
    public float groundCheckDistance = 0.3f;
    public LayerMask groundLayer;
    bool isGrounded;

    [Header("Ledge Climbing")]
    public float stepHeight = 0.5f;
    public float stepClimbSpeed = 3f;
    public float raycastLength = 1.5f;

    float horizontalInput;
    float verticalInput;
    Vector3 moveDirection;
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        rb.freezeRotation = true;
        
        
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        
        
        rb.mass = 1f;
        rb.drag = 0f;
        rb.angularDrag = 0.05f;
    }

    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
        

        RaycastHit hit;
        float rayDistance = playerHeight * 0.5f + groundCheckDistance;
        
        
        bool centerCheck = Physics.Raycast(transform.position, Vector3.down, out hit, rayDistance, groundLayer);
        
        
        Vector3 offset = new Vector3(0.2f, 0, 0);
        bool leftCheck = Physics.Raycast(transform.position - offset, Vector3.down, rayDistance, groundLayer);
        bool rightCheck = Physics.Raycast(transform.position + offset, Vector3.down, rayDistance, groundLayer);
        
        isGrounded = centerCheck || leftCheck || rightCheck;
        
        
        Debug.DrawRay(transform.position, Vector3.down * rayDistance, isGrounded ? Color.green : Color.red);
        
                
        if (Input.GetKeyDown(KeyCode.G))
        {
            Debug.Log($"=== GROUND CHECK DEBUG ===");
            Debug.Log($"Player Position: {transform.position}");
            Debug.Log($"Ray Distance: {rayDistance}");
            Debug.Log($"Ground Layer Value: {groundLayer.value}");
            Debug.Log($"isGrounded: {isGrounded}");
            
            if (isGrounded)
            {
                Debug.Log($"Hit Object: {hit.collider.gameObject.name}");
                Debug.Log($"Hit Layer: {LayerMask.LayerToName(hit.collider.gameObject.layer)}");
                Debug.Log($"Hit Distance: {hit.distance}");
            }
            else
            {

                if (Physics.Raycast(transform.position, Vector3.down, out hit, rayDistance))
                {
                    Debug.LogWarning($"Raycast hit something but not Ground layer!");
                    Debug.LogWarning($"Hit Object: {hit.collider.gameObject.name}");
                    Debug.LogWarning($"Hit Layer: {LayerMask.LayerToName(hit.collider.gameObject.layer)} (Layer {hit.collider.gameObject.layer})");
                }
                else
                {
                    Debug.LogError("Raycast didn't hit anything! Player might be too high or no colliders below.");
                }
            }
        }
        
        if (isGrounded)
        {
            rb.drag = groundDrag;
        }
        else
        {
            rb.drag = 0f;
        }
        

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log($"Space pressed! isGrounded: {isGrounded}, readyToJump: {readyToJump}");
            Jump();
        }
        
        SpeedControl();
    }

    void FixedUpdate()
    {
        MovePlayer();
    }

    void MovePlayer()
    {
        moveDirection = transform.forward * verticalInput + transform.right * horizontalInput;
        

        float multiplier = isGrounded ? 1f : airMultiplier;
        rb.AddForce(moveDirection.normalized * moveSpeed * 10f * multiplier, ForceMode.Force);
        
        
        if (moveDirection.magnitude > 0 && isGrounded)
        {
            HandleStepClimbing(moveDirection.normalized);
        }
    }

    void HandleStepClimbing(Vector3 direction)
    {

        RaycastHit obstacleHit;
        Vector3 capsuleCenter = transform.position + Vector3.up * (playerHeight * 0.5f);
        
        
        if (Physics.Raycast(capsuleCenter, direction, out obstacleHit, 0.5f))
        {

            RaycastHit topHit;
            Vector3 topCheckPos = obstacleHit.point + Vector3.up * stepHeight;
            
            
            if (Physics.Raycast(topCheckPos + direction * 0.5f, Vector3.down, out topHit, stepHeight * 2f))
            {
                float climbHeight = topHit.point.y - transform.position.y;
                
                
                if (climbHeight > 0.1f && climbHeight <= stepHeight)
                {

                    rb.velocity = new Vector3(rb.velocity.x, Mathf.Max(rb.velocity.y, stepClimbSpeed), rb.velocity.z);
                }
            }
        }
    }

    void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rb.velocity.x, 0f, rb.velocity.z);

        if (flatVel.magnitude > moveSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed;
            rb.velocity = new Vector3(limitedVel.x, rb.velocity.y, limitedVel.z);
        }
    }

    void Jump()
    {
        if (isGrounded && readyToJump)
        {
            readyToJump = false;


            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);


            float adjustedJumpForce = jumpForce;
            
            
            if (moveDirection.magnitude > 0.5f)
            {
                adjustedJumpForce *= 1.1f;
            }
            
            rb.AddForce(Vector3.up * adjustedJumpForce, ForceMode.Impulse);
            
            Debug.Log($"Jump executed! Force: {adjustedJumpForce}, Velocity: {rb.velocity}");

            
            Invoke(nameof(ResetJump), jumpCooldown);
        }
        else if (!isGrounded)
        {
            Debug.Log($"Cannot jump - not grounded");
        }
        else if (!readyToJump)
        {
            Debug.Log($"Cannot jump - cooldown active");
        }
    }

    void ResetJump()
    {
        readyToJump = true;
    }
}