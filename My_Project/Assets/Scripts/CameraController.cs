using UnityEngine;

public class CameraController : MonoBehaviour
{

    public GameObject player;
    private Rigidbody playerRb;
    public Vector3 cameraVerticalOffset = new Vector3(0f, 0.75f, 0f);

    public float xRotation = 0f;
    public float yRotation = 0f;
    public float mouseSense = 200f;



    void Start()
    {
        playerRb = player.GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        transform.position = player.transform.position + cameraVerticalOffset;
    }

    public void CameraMovement()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSense * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSense * Time.deltaTime;

        xRotation -= mouseY;
        yRotation += mouseX;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }
}

