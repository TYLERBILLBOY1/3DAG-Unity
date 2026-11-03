using UnityEngine;

public class PlayerRaycast : MonoBehaviour
{
    public float rayDistance = 10f;
    public LayerMask hitLayers;

   void Update()
    {
        RaycastHit hit;
        if(Input.GetKeyDown(KeyCode.E))
        {
            if (Physics.Raycast(transform.position, transform.forward, out hit, rayDistance, hitLayers))
            {
                Debug.Log("Player raycast hit");
            }
            Debug.DrawRay(transform.position, transform.forward * rayDistance, Color.yellow);
        }
    }
}
