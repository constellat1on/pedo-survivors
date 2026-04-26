using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    // Singleton pattern
    public static Player instance;

    // Movement stats
    [SerializeField] private float speed = 5f;

    // Object components
    private Rigidbody2D rb;

    // Global values
    private Vector2 moveInput;

    // Ensure only one player instance
    private void Awake()
    {
        if (instance !=  null && instance != this)
        {
            Destroy(gameObject); 
        }
        instance = this;
    }

    private void Start()
    {
        // Get Rigidbody
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        // Set player velocity
        rb.velocity = moveInput * speed;
    }

    private void OnMovement(InputValue inputValue)
    {
        // Get Movement Input
        moveInput = inputValue.Get<Vector2>();
    }

    // Send player position
    public Vector3 getPosition()
    {
        return transform.position;
    }
}
