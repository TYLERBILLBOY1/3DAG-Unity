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
        Add1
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

    public void Visibile()
    {
        isVisible = true;
    }

    public void Invisible()
    {
        isVisible = false;
    }
}
