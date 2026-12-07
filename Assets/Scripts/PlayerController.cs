using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Transform cam;
    public float speed = 5f;
    public float runSpeed = 9f;
    public float mouseSensitivity = 2f;
    public float jumpHeight = 1.2f;

    CharacterController cc;
    float xRot;
    float yVel;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // Olhar com o rato
        float mx = Input.GetAxis("Mouse X") * mouseSensitivity;
        float my = Input.GetAxis("Mouse Y") * mouseSensitivity;
        transform.Rotate(0, mx, 0);
        xRot = Mathf.Clamp(xRot - my, -80f, 80f);
        cam.localRotation = Quaternion.Euler(xRot, 0, 0);

        // Andar com WASD (Ctrl esquerdo para correr)
        bool correr = Input.GetKey(KeyCode.LeftShift);
        float vel = correr ? runSpeed : speed;

        Vector3 move = transform.right * Input.GetAxis("Horizontal")
                     + transform.forward * Input.GetAxis("Vertical");

        // Gravidade e salto
        if (cc.isGrounded)
        {
            yVel = -1f;
            if (Input.GetKeyDown(KeyCode.Space))
                yVel = Mathf.Sqrt(jumpHeight * 2f * 9.81f);
        }
        else yVel -= 9.81f * Time.deltaTime;

        cc.Move((move * vel + Vector3.up * yVel) * Time.deltaTime);

        // Esc liberta o rato
        if (Input.GetKeyDown(KeyCode.Escape))
            Cursor.lockState = CursorLockMode.None;
    }
}