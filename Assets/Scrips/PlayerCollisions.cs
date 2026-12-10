using UnityEngine;

public class PlayerCollisions : MonoBehaviour
{
    public Door houseDoor;

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (houseDoor == null || houseDoor.door == null) return;
        if (hit.transform != houseDoor.door && !hit.transform.IsChildOf(houseDoor.door)) return;

        bool hasPower = houseDoor.slot2.slotCurrentState == BlockSlot.slotStates.InteractDoor
            && (houseDoor.slot1.slotCurrentState == BlockSlot.slotStates.DoOnce
            || houseDoor.slot1.slotCurrentState == BlockSlot.slotStates.EventTick);

        if (!hasPower)
        {
            TextHints.message = "This door needs power to open...";
            TextHints.textOn = true;
        }
    }
}
