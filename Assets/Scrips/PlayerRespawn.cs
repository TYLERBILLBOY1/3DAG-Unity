using UnityEngine;
using StarterAssets;

public class PlayerRespawn : MonoBehaviour
{
    public float fallLimit = -850f;
    public Transform spawnPoint;

    private Vector3 startPosition;
    private CharacterController controller;
    private FirstPersonController movement;
    private PlayerPickUp pickUp;

    void Start()
    {
        startPosition = transform.position;
        controller = GetComponent<CharacterController>();
        movement = GetComponent<FirstPersonController>();
        pickUp = Camera.main.GetComponent<PlayerPickUp>();
    }

    void LateUpdate()
    {
        if (transform.position.y >= fallLimit)
            return;

        Vector3 destination = spawnPoint != null ? spawnPoint.position : startPosition;
        Vector3 offset = destination - transform.position;

        controller.enabled = false;
        transform.position = destination;
        controller.enabled = true;
        movement.Grounded = true;

        Camera.main.transform.position += offset;
        if (pickUp != null)
            pickUp.MoveHeldObject(offset);
    }
}
