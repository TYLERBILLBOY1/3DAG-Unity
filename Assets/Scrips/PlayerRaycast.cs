using UnityEngine;

public class PlayerRaycast : MonoBehaviour
{
    public float rayDistance = 10f;
    public LayerMask hitLayers;
    public PlayerPickUp playerPickUp;

    private BlockSlot bslot;
    public BlockSlot CurrentSlot => bslot;

    private void Awake()
    {
        if (playerPickUp == null)
        {
            playerPickUp = GetComponent<PlayerPickUp>();
        }
        if (playerPickUp == null)
        {
            playerPickUp = GetComponentInParent<PlayerPickUp>();
        }
        if (playerPickUp == null)
        {
            playerPickUp = GetComponentInChildren<PlayerPickUp>();
        }
    }

    private void Update()
    {
        Debug.DrawRay(transform.position, transform.forward * rayDistance, Color.yellow);

        if (playerPickUp != null && playerPickUp.isHoldingObject)
        {
            RaycastHit[] hits = Physics.RaycastAll(transform.position, transform.forward, rayDistance, hitLayers, QueryTriggerInteraction.Collide);

            foreach (RaycastHit hit in hits)
            {
                BlockSlot slot = hit.collider.GetComponentInParent<BlockSlot>();

                if (slot != null && !slot.isOccupied)
                {
                    if (bslot != null && bslot != slot)
                    {
                        bslot.Invisible();
                    }

                    bslot = slot;
                    bslot.Visibile();
                    return;
                }
            }
        }

        if (bslot != null)
        {
            bslot.Invisible();
            bslot = null;
        }
    }
}
