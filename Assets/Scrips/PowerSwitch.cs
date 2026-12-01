using UnityEngine;

public class PowerSwitch : MonoBehaviour
{
    public PowerPanel commsPanel;

    private BlockSlot switchSlot;

    private void Awake()
    {
        switchSlot = GetComponent<BlockSlot>();
    }

    private void Update()
    {
        if (commsPanel == null || switchSlot == null)
            return;

        commsPanel.powerOn =
            switchSlot.slotCurrentState == BlockSlot.slotStates.EventTick;
    }
}