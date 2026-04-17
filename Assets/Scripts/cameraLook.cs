using UnityEngine;

public class cameraLook : MonoBehaviour
{
    [Header("Settings")]
    public float mouseSensitivity = 100f;
    public Transform playerBody; 

    private float xRotation = 0f;
    private GameManager gameManager;

    void Start()
    {
        gameManager = GameManager.Instance;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if(gameManager.isGameActive)
        {
            // Get mouse input multiplied by sensitivity and time
            float mouseX = Input.GetAxisRaw("Mouse X") * mouseSensitivity * Time.deltaTime;
            float mouseY = Input.GetAxisRaw("Mouse Y") * mouseSensitivity * Time.deltaTime;

            // Decrease xRotation based on vertical mouse movement (inverted logic)
            xRotation -= mouseY;
            // Clamp the rotation so the player can't flip their head upside down
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);

            // Apply local rotation for looking up and down
            transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

            if(playerBody != null )
                playerBody.Rotate(Vector3.up * mouseX);
        }
    }
}
