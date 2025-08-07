using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;

    private bool isGrounded;

    [SerializeField] private GameObject weapon;
    [SerializeField] private GameObject fpCamera;

    private CameraController CameraController;

    public float speed = 2.0f;
    public float jumpForce = 5.0f;
    public float hitPoints = 100.0f;

    private void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        CameraController = GameObject.Find("Main Camera").GetComponent<CameraController>();
    }

    private void Update()
    {
        Jump();
    }

    private void LateUpdate()
    {
        CameraController.CameraMovement();
    }

    private void FixedUpdate()
    {
        PlayerMovement();
    }

    void PlayerMovement()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        playerRb.AddForce(fpCamera.transform.forward * speed * verticalInput, ForceMode.Acceleration);
        playerRb.AddForce(fpCamera.transform.right * speed * horizontalInput, ForceMode.Acceleration);
    }

    private void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
            Debug.Log("Spacebar was pressed.");
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}
