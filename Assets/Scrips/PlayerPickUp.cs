using UnityEngine;

public class PlayerPickUp : MonoBehaviour
{
    public float rayDistance = 10f;
    public LayerMask hitLayers;
    public Transform handPosition;
    public PlayerRaycast playerRaycast;

    private Grabbable heldObject;
    public bool isHoldingObject => heldObject != null;

    private void Awake()
    {
        if (playerRaycast == null)
        {
            playerRaycast = GetComponent<PlayerRaycast>();
        }
        if (playerRaycast == null)
        {
            playerRaycast = GetComponentInChildren<PlayerRaycast>();
        }
        if (playerRaycast == null)
        {
            playerRaycast = GetComponentInParent<PlayerRaycast>();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (heldObject == null)
            {
                TryPickUp();
            }
            else
            {
                DropObject();
            }
        }
    }

    private void FixedUpdate()
    {
        if (heldObject != null)
        {
            Vector3 directionToHand = handPosition.position - heldObject.transform.position;
            Vector3 targetVelocity = directionToHand * 15f;

            heldObject.rb.linearVelocity = Vector3.ClampMagnitude(targetVelocity, 15f);
        }
    }

    public void MoveHeldObject(Vector3 offset)
    {
        if (heldObject == null)
            return;

        heldObject.rb.position += offset;
        heldObject.rb.linearVelocity = Vector3.zero;
        heldObject.rb.angularVelocity = Vector3.zero;
    }

    private void TryPickUp()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, transform.forward, out hit, rayDistance, hitLayers, QueryTriggerInteraction.Ignore))
        {
            Grabbable grabbable = hit.collider.GetComponentInParent<Grabbable>();

            if (grabbable != null)
            {
                heldObject = grabbable;
                heldObject.PickUp(handPosition);
            }
        }
    }

    private void DropObject()
    {
        if (playerRaycast != null && playerRaycast.CurrentSlot != null && !playerRaycast.CurrentSlot.isOccupied)
        {
            BlockSlot targetSlot = playerRaycast.CurrentSlot;

            heldObject.SnapToSlot(targetSlot);
            targetSlot.Invisible();
            heldObject = null;
        }
        else if (heldObject.CanDrop())
        {
            heldObject.Drop();
            heldObject = null;
        }
        else
        {
            Debug.Log("Cannot Drop Object Here!");
        }
    }
}
