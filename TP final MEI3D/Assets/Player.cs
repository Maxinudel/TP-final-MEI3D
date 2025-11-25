using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 6f;
    public float jumpForce = 5f;
    public float mouseSensitivity = 200f;

    private Rigidbody rb;
    public Transform cam;

    float verticalRotation = 0f;
    bool jumpRequest = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // ------------------------------
        // ROTACIÓN DEL MOUSE (SUAVE)
        // ------------------------------

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        transform.Rotate(Vector3.up * mouseX);

        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -89f, 89f);
        cam.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);

        // ------------------------------
        // MOVIMIENTO (EN UPDATE = SUAVE)
        // ------------------------------

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 dir = (transform.forward * v + transform.right * h).normalized;
        Vector3 targetVel = new Vector3(dir.x * speed, rb.velocity.y, dir.z * speed);
        rb.velocity = targetVel;

        // ------------------------------
        // SALTO (PEDIMOS EL SALTO)
        // ------------------------------
        if (Input.GetButtonDown("Jump") && Mathf.Abs(rb.velocity.y) < 0.05f)
            jumpRequest = true;
    }

    void FixedUpdate()
    {
        // EJECUTAR SALTO EN FIXEDUPDATE
        if (jumpRequest)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpRequest = false;
        }
    }
}
