
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    [HideInInspector]
    public float baseMoveSpeed = 5f;

    [Header("Movement Bounds")]
    public Vector2 minBounds = new Vector2(-7.5f, -4.5f);
    public Vector2 maxBounds = new Vector2(7.5f, 4.5f);

    private Rigidbody2D rb;
    private Vector2 movement;

    private int controlMode;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        baseMoveSpeed = moveSpeed;

        controlMode = PlayerPrefs.GetInt("ControlMode", 0);
    }

    void Update()
    {
        movement = Vector2.zero;

        if (controlMode == 0)
            KeyboardMovement();
        else
            MouseMovement();
    }

    void KeyboardMovement()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.wKey.isPressed ||
            Keyboard.current.upArrowKey.isPressed)
            movement.y += 1;

        if (Keyboard.current.sKey.isPressed ||
            Keyboard.current.downArrowKey.isPressed)
            movement.y -= 1;

        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
            movement.x += 1;

        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
            movement.x -= 1;

        movement = movement.normalized;
    }

    void MouseMovement()
    {
        if (Mouse.current == null || Camera.main == null || rb == null)
            return;

        Vector3 mousePosition = Mouse.current.position.ReadValue();

        Vector3 worldPosition =
            Camera.main.ScreenToWorldPoint(mousePosition);

        Vector2 direction =
            (Vector2)worldPosition - rb.position;

        movement = direction.normalized;
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        Vector2 nextPosition = rb.position +
            movement * moveSpeed * Time.fixedDeltaTime;

        nextPosition.x = Mathf.Clamp(
            nextPosition.x, minBounds.x, maxBounds.x);

        nextPosition.y = Mathf.Clamp(
            nextPosition.y, minBounds.y, maxBounds.y);

        rb.MovePosition(nextPosition);
    }
}
