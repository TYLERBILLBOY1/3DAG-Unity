
using UnityEngine;
using UnityEngine.InputSystem;

public class Grabbable : MonoBehaviour
{
    public Rigidbody rb;
    public Collider[] colliders;

    [Header("Rotation")]
    public float rotationSpeed = 10f;

    private int rotationCount = 0;
    private Quaternion targetRotation;
    private Quaternion startingRotation;
    private bool isHolding = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        colliders = GetComponentsInChildren<Collider>();

        startingRotation = transform.rotation;
        targetRotation = startingRotation;
    }

    private void Update()
    {
        if (!isHolding)
            return;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            RotateBlockRight();
        }

        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            RotateBlockLeft();
        }

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    public void PickUp()
    {
        isHolding = true;

        rb.isKinematic = true;

        foreach (Collider col in colliders)
        {
            col.enabled = false;
        }

        startingRotation = transform.rotation;
        rotationCount = 0;
        targetRotation = startingRotation;
    }

    public void Drop()
    {
        isHolding = false;

        rb.isKinematic = false;

        foreach (Collider col in colliders)
        {
            col.enabled = true;
        }
    }

    public void RotateBlockLeft()
    {
        rotationCount++;

        if (rotationCount >= 4)
        {
            rotationCount = 0;
        }

        targetRotation = startingRotation *
            Quaternion.Euler(0f, 0f, rotationCount * 90f);
    }

    public void RotateBlockRight()
    {
        rotationCount--;

        if (rotationCount < 0)
        {
            rotationCount = 3;
        }

        targetRotation = startingRotation *
            Quaternion.Euler(0f, 0f, rotationCount * 90f);
    }

    public bool CanDrop()
    {
        foreach (Collider col in colliders)
        {
            Collider[] hits = Physics.OverlapBox(
                col.bounds.center,
                col.bounds.extents,
                col.transform.rotation
            );

            foreach (Collider hit in hits)
            {
                if (hit.transform.root != transform.root)
                {
                    return false;
                }
            }
        }

        return true;
    }
}
