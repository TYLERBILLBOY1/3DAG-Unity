using UnityEngine;
using UnityEngine.InputSystem;

public class Exp : MonoBehaviour
{
    public float rotationSpeed = 10f; // Higher number = faster rotation
    
    private int rotationCount = 0;
    private Quaternion targetRotation;
    private bool isHolding = false;

    void Start()
    {
        // Initialize the target rotation to whatever the cube starts at
        targetRotation = transform.rotation;
    }

    void Update()
    {
        // Check for your input using the New Input System syntax
        // This replaces Input.GetKeyDown(KeyCode.Space)
        if(isHolding == true)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                RotateBlockRight();
            }
            if (Keyboard.current.qKey.wasPressedThisFrame)
            {
                RotateBlockLeft();
            }

            // Smoothly rotate from our current rotation to the target rotation over time
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    public void RotateBlockLeft()
    {
        rotationCount = rotationCount + 1;
        if (rotationCount == 4)
        {
            rotationCount = 0;
        }

        // Calculate the exact target angle we want to reach
        Vector3 targetAngles = new Vector3(0f, 0f, rotationCount * 90f);
        
        // Convert that angle into a Quaternion and save it
        targetRotation = Quaternion.Euler(targetAngles);
    }

    public void RotateBlockRight()
    {
        rotationCount = rotationCount - 1;
        if (rotationCount == -1)
        {
            rotationCount = 3;
        }
        Vector3 targetAngles = new Vector3(0f, 0f, rotationCount * 90f);

        targetRotation = Quaternion.Euler(targetAngles);

        Debug.Log(rotationCount);
    }
}
