using UnityEngine;

public class PlayerPickUp : MonoBehaviour
{
    public float rayDistance = 10f;
    public LayerMask hitLayers;

    public Transform handPosition;

    private Grabbable heldObject;

    void Update()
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

    void TryPickUp()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, transform.forward, out hit, rayDistance, hitLayers))
        {
            Grabbable grabbable = hit.collider.GetComponentInParent<Grabbable>();

            if (grabbable != null)
            {
                heldObject = grabbable;

                heldObject.PickUp();
            }
        }
    }
    void DropObject()
    {
        if(heldObject.CanDrop())
        {
            heldObject.Drop();
            heldObject = null;
        }
        else
        {
            Debug.Log("Cannot drop object here!");
        }
    }

    void LateUpdate()
    {
        if (heldObject != null)
        {
            heldObject.transform.position = Vector3.Lerp(heldObject.transform.position, handPosition.position, Time.deltaTime * 10f );

            heldObject.transform.rotation = Quaternion.Slerp( heldObject.transform.rotation, handPosition.rotation, Time.deltaTime * 10f);
        }
    }
}
