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
    private PowerSounds sounds;

    private void Start()
    {
        sounds = GetComponent<PowerSounds>();
        closedPosition = door.position;
        slot2.SetTriggerSlot(slot1);
    }

    private void Update()
    {
        float height = openHeight;

        if (slot1.slotCurrentState == BlockSlot.slotStates.EventTick)
        {
            height = tickHeight;
        }

        Vector3 target = closedPosition;

        if (doorOpen)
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
            if (!didOnce)
            {
                FlipDoor();
                didOnce = true;
            }
        }
        else if (slot1.slotCurrentState == BlockSlot.slotStates.EventTick)
        {
            didOnce = false;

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

        door.position = Vector3.MoveTowards(
            door.position,
            target,
            speed * Time.deltaTime
        );
    }

    private void FlipDoor()
    {
        doorOpen = !doorOpen;

        if (sounds != null)
        {
            sounds.PlayOn();
        }
    }
}