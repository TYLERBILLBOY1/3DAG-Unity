using UnityEngine;

public class BlockSlot : MonoBehaviour
{
    public bool isVisible = false;
    public bool isOccupied = false;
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

    public MeshRenderer slotLight;
    public float flashTime = 0.12f;
    public float tickInterval = 0.5f;

    private MeshRenderer meshRenderer;
    private Material lightMaterial;
    private BlockSlot triggerSlot;
    private float blockInsertedTime;
    private bool lightIsOn;

    private void Awake()
    {
        meshRenderer = GetComponentInChildren<MeshRenderer>();

        if (slotLight != null)
        {
            lightMaterial = slotLight.material;
            lightMaterial.EnableKeyword("_EMISSION");
            lightMaterial.SetColor("_EmissionColor", Color.black);
        }

        blockInsertedTime = Time.time;
    }

    private void Update()
    {
        if (meshRenderer != null && meshRenderer != slotLight)
        {
            meshRenderer.enabled = isVisible;
        }

        isCorrect = isOccupied && slotWantedState == slotCurrentState;

        bool shouldLightUp = false;

        if (slotCurrentState == slotStates.InteractDoor && triggerSlot != null)
        {
            shouldLightUp = triggerSlot.TriggerLightIsOn();
        }
        else if (slotCurrentState == slotStates.Add1)
        {
            shouldLightUp = true;
        }
        else
        {
            shouldLightUp = TriggerLightIsOn();
        }

        if (shouldLightUp != lightIsOn)
        {
            SetLight(shouldLightUp);
        }
    }

    public bool TriggerLightIsOn()
    {
        float timeInSlot = Time.time - blockInsertedTime;

        if (slotCurrentState == slotStates.DoOnce)
        {
            return timeInSlot < flashTime;
        }

        if (slotCurrentState == slotStates.EventTick && tickInterval > 0f)
        {
            float timeInBlink = Mathf.Repeat(timeInSlot, tickInterval);
            return timeInBlink < flashTime;
        }

        return false;
    }

    private void SetLight(bool turnOn)
    {
        lightIsOn = turnOn;

        if (lightMaterial == null)
            return;

        if (turnOn)
        {
            lightMaterial.SetColor("_EmissionColor", Color.green * 3f);
        }
        else
        {
            lightMaterial.SetColor("_EmissionColor", Color.black);
        }
    }

    public void SetTriggerSlot(BlockSlot otherSlot)
    {
        triggerSlot = otherSlot;
    }

    // a block got put in the slot
    public void SetBlock(slotStates block)
    {
        isOccupied = true;
        slotCurrentState = block;
        blockInsertedTime = Time.time;
        Debug.Log(gameObject.name + " has " + slotCurrentState);
    }

    // the block got taken out
    public void ClearBlock()
    {
        isOccupied = false;
        slotCurrentState = slotStates.None;
        SetLight(false);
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