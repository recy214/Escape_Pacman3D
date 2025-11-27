using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float playerSpeed = 5f;
    public bool isInv = false;
    public float invincibilityDuration = 10f;
    private float invTimer = 0f;
    public float rotationSpeed = 10f;
    private Rigidbody playerRb;

    [Header("Rotación con mouse")]
    public float mouseSensitivity = 3f;
    private float mouseX;

    void Start()
    {
        playerRb = GetComponent<Rigidbody>();

        // Bloquear el cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleMouseRotation();
        PlayerMove();
        TimeInv();
    }

    void HandleMouseRotation()
    {
        // Solo rotar el jugador con el mouse (no con las teclas)
        mouseX += Input.GetAxis("Mouse X") * mouseSensitivity;
        transform.rotation = Quaternion.Euler(0f, mouseX, 0f);
    }

    void PlayerMove()
    {
        float mh = Input.GetAxis("Horizontal");
        float mv = Input.GetAxis("Vertical");

        // Mover al jugador en la dirección en que está mirando (rotación del jugador)
        Vector3 move = transform.forward * mv + transform.right * mh;
        move.Normalize();

        if (move.magnitude > 0.1f)
        {
            playerRb.linearVelocity = move * playerSpeed + new Vector3(0, playerRb.linearVelocity.y, 0);
        }
        else
        {
            playerRb.linearVelocity = new Vector3(0, playerRb.linearVelocity.y, 0);
        }
    }

    void TimeInv()
    {
        if (isInv)
        {
            invTimer += Time.deltaTime;

            if (invTimer >= invincibilityDuration)
            {
                isInv = false;
                invTimer = 0f;
            }
        }
    }

    public void ActivateInvincibility()
    {
        isInv = true;
        invTimer = 0f;
    }
}