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
        // remember where the door sits closed
        closedPosition = door.position;
    }

    private void Update()
    {
        // how far up does the door go? event tick only opens it a little
        float height = openHeight;
        if (slot1.slotCurrentState == BlockSlot.slotStates.EventTick)
        {
            height = tickHeight;
        }

        // where is the door trying to go right now?
        Vector3 target = closedPosition;
        if (doorOpen == true)
        {
            target = closedPosition + new Vector3(0f, height, 0f);
        }

        // slot 2 has to be the door block or nothing happens
        if (slot2.slotCurrentState != BlockSlot.slotStates.InteractDoor)
        {
            doorOpen = false;
            didOnce = false;
        }
        // do once flips the door one time
        else if (slot1.slotCurrentState == BlockSlot.slotStates.DoOnce)
        {
            if (didOnce == false)
            {
                FlipDoor();
                didOnce = true;
            }
        }
        // event tick flips the door every time it finishes moving
        else if (slot1.slotCurrentState == BlockSlot.slotStates.EventTick)
        {
            if (door.position == target)
            {
                FlipDoor();
            }
        }
        // slot 1 is empty or has the wrong block
        else
        {
            doorOpen = false;
            didOnce = false;
        }

        // move the door toward where it should be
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