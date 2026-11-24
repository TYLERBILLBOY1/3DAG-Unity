using UnityEngine;

public class BlockSlot : MonoBehaviour
{
    public bool isVisible = false;
    public bool isOccupied = false;
    private MeshRenderer meshRenderer;
    public bool isCorrect = false;
    public enum slotStates
    {
        None,
        EventTick,
        DoOnce,
        Add1,
        InteractDoor
    }
    public slotStates slotWantedState;
    public slotStates slotCurrentState;

    private void Awake()
    {
        meshRenderer = GetComponentInChildren<MeshRenderer>();
        if (meshRenderer != null)
        {
            meshRenderer.enabled = isVisible;
        }
    }

    private void Update()
    {
        if (meshRenderer != null)
        {
            meshRenderer.enabled = isVisible;
        }
        if (isOccupied == true && slotWantedState == slotCurrentState)
        {
            isCorrect = true;
        }
        else
        {
            isCorrect = false;
        }
    }

    // a block got put in the slot
    public void SetBlock(slotStates block)
    {
        isOccupied = true;
        slotCurrentState = block;
        Debug.Log(gameObject.name + " has " + slotCurrentState);
    }

    // the block got taken out
    public void ClearBlock()
    {
        isOccupied = false;
        slotCurrentState = slotStates.None;
        Debug.Log(gameObject.name + " is empty");
    }

    public void Visibile()
    {
        isVisible = true;
    }

    public void Invisible()
    {
        isVisible = false;
    }
}