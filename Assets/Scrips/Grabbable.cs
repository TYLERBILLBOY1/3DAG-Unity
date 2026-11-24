using UnityEngine;
using UnityEngine.InputSystem;

public class Grabbable : MonoBehaviour
{
    [Header("Block Type")]
    public BlockSlot.slotStates blockState = BlockSlot.slotStates.None;

    public Rigidbody rb;
    public Collider[] colliders;

    [Header("Rotation")]
    public float rotationSpeed = 10f;

    private int rotationCount = 0;
    private Quaternion targetRotation;
    private Transform holdPoint;
    private bool isHolding = false;
    private BlockSlot currentSlot;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        colliders = GetComponentsInChildren<Collider>();
    }

    private void Update()
    {
        if (!isHolding || Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            RotateBlockRight();
        }

        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            RotateBlockLeft();
        }
    }

    private void FixedUpdate()
    {
        if (!isHolding)
            return;

        if (holdPoint != null)
        {
            targetRotation = holdPoint.rotation * Quaternion.Euler(0f, 0f, rotationCount * 90f);
        }

        rb.MoveRotation(Quaternion.Slerp(
            rb.rotation,
            targetRotation,
            rotationSpeed * Time.fixedDeltaTime
        ));
    }

    public void PickUp(Transform targetHoldPoint)
    {
        // if the block was in a slot, empty the slot
        if (currentSlot != null)
        {
            currentSlot.ClearBlock();
            currentSlot = null;
        }

        holdPoint = targetHoldPoint;
        isHolding = true;

        rb.isKinematic = false;
        rb.useGravity = false;
        rb.linearDamping = 0f;
        rb.freezeRotation = true;

        rotationCount = 0;
        targetRotation = holdPoint.rotation;
    }

    public void Drop()
    {
        holdPoint = null;
        isHolding = false;

        rb.isKinematic = false;
        rb.useGravity = true;
        rb.linearDamping = 0f;
        rb.freezeRotation = false;
    }

    public void SnapToSlot(BlockSlot targetSlot)
    {
        holdPoint = null;
        isHolding = false;

        // tell the slot what block it has now
        currentSlot = targetSlot;
        currentSlot.SetBlock(blockState);

        rb.isKinematic = true;
        rb.useGravity = false;
        rb.linearDamping = 0f;
        rb.freezeRotation = false;

        transform.position = targetSlot.transform.position;
        transform.rotation = targetSlot.transform.rotation;
    }

    public void RotateBlockLeft()
    {
        rotationCount = (rotationCount + 1) % 4;
    }

    public void RotateBlockRight()
    {
        rotationCount = (rotationCount + 3) % 4;
    }

    public bool CanDrop()
    {
        foreach (Collider col in colliders)
        {
            Collider[] hits = Physics.OverlapBox(
                col.bounds.center,
                col.bounds.extents,
                col.transform.rotation,
                ~0,
                QueryTriggerInteraction.Ignore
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