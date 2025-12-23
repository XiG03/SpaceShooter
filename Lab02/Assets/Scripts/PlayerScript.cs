using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float tiltAngle = 15f;

    private Rigidbody2D rb;
    private Vector2 input;  

    private PlayerInputActions playerInputActions;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        playerInputActions.Enable();
    }

    private void OnDisable()
    {
        playerInputActions.Disable();
    }
    // Update is called once per frame
    void Update()
    {
        input = playerInputActions.Player.Move.ReadValue<Vector2>();

        if (input.magnitude > 1)
        {
            input.Normalize();
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = input * moveSpeed;
        float tiltZ = -input.x * tiltAngle;
        rb.rotation = tiltZ;
    }
}

