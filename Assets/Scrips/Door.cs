using UnityEngine;

public class Door : MonoBehaviour
{
    public BlockSlot slot1;
    public BlockSlot slot2;
    public Transform door;
    public float openHeight = 3f;
    public float tickHeight = 0.5f;
    public float speed = 2f;

    private Vector3 closedPosition;
    private bool doorOpen = false;
    private bool didOnce = false;

    private void Start()
    {
        closedPosition = door.position;
    }

    private void Update()
    {
        float height = openHeight;
        if (slot1.slotCurrentState == BlockSlot.slotStates.EventTick)
        {
            height = tickHeight;
        }

        Vector3 target = closedPosition;
        if (doorOpen == true)
        {
            target = closedPosition + new Vector3(0f, height, 0f);
        }

        if (slot2.slotCurrentState != BlockSlot.slotStates.InteractDoor)
        {
            doorOpen = false;
            didOnce = false;
        }
        else if (slot1.slotCurrentState == BlockSlot.slotStates.DoOnce)
        {
            if (didOnce == false)
            {
                FlipDoor();
                didOnce = true;
            }
        }
        else if (slot1.slotCurrentState == BlockSlot.slotStates.EventTick)
        {
            if (door.position == target)
            {
                FlipDoor();
            }
        }
        else
        {
            doorOpen = false;
            didOnce = false;
        }

        door.position = Vector3.MoveTowards(door.position, target, speed * Time.deltaTime);
    }

    private void FlipDoor()
    {
        if (doorOpen == true)
        {
            doorOpen = false;
        }
        else
        {
            doorOpen = true;
        }
    }
}