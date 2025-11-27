using UnityEngine;

public class mover2d : MonoBehaviour
{
    public float velocidad = 5f;
    public float mouseSensitivity = 3f;
    private float mouseX;

    void Start()
    {
        
    }

    void Update()
    {
        HandleMouseRotation();
        PlayerMove();
    }

    void HandleMouseRotation()
    {
        // Rotar con el mouse
        mouseX += Input.GetAxis("Mouse X") * mouseSensitivity;
        transform.rotation = Quaternion.Euler(0f, mouseX, 0f);
    }

    void PlayerMove()
    {
        float movimiento = 0;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            movimiento = -1;
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            movimiento = 1;
        }

        transform.Translate(movimiento * velocidad * Time.deltaTime, 0, 0, Space.World);
    }
}