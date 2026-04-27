using UnityEngine;

public class PlayerLocomotionManager : MonoBehaviour
{
    [SerializeField] Transform playerTransform;
    [Header("Debug")]
    public float velocityMagnitude;

    public void Awake()
    {
        if (playerTransform == null) playerTransform = GetComponent<Transform>();
    }

    public void FixedUpdate()
    {
        HandleMovement();
    }

    [Header("Moving Properties")]
    public int verticalInput;
    public int horizontalInput;
    public bool allowToMove = true;
    public float speed;
    public void HandleMovement()
    {
        if (!allowToMove)
        {
            Debug.Log("Velocity magnitude: 0.000");
            return;
        }

        float x = horizontalInput;
        float y = verticalInput;
        float moveSpeed = speed;

        if (x != 0f && y != 0f)
        {
            moveSpeed *= 0.70710678f; // 1 / sqrt(2)
        }

        Vector3 velocity = new Vector3(x, y, 0) * moveSpeed;
        velocityMagnitude = velocity.magnitude;

        playerTransform.localPosition += velocity * Time.fixedDeltaTime;
    }


    
}