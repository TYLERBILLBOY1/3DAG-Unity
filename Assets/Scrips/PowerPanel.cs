using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class PowerPanel : MonoBehaviour
{
    [Header("Power switch inside the room")]
    public BlockSlot powerSwitchSlot;

    [Header("Puzzle slots on the panel")]
    public BlockSlot powerSlot1;
    public BlockSlot powerSlot2;
    public BlockSlot powerSlot3;

    [Header("Charge lights in order")]
    public MeshRenderer[] chargeLights = new MeshRenderer[3];

    [Header("Panel Status")]
    public bool powerOn;
    [SerializeField] private int currentCharge;
    [SerializeField] private bool signalSent;

    public UnityEvent onSignalSent;

    private PowerSounds switchSounds;
    private PowerSounds panelSounds;
    private Material[] lightMaterials;
    private MaterialPropertyBlock unpoweredLamp;
    private bool tickWasOn;
    private bool usedSingleCharge;
    private bool switchWasOn;

    private void Start()
    {
        panelSounds = GetComponent<PowerSounds>();

        if (powerSwitchSlot != null)
        {
            switchSounds = powerSwitchSlot.GetComponent<PowerSounds>();
        }

        lightMaterials = new Material[chargeLights.Length];

        for (int i = 0; i < chargeLights.Length; i++)
        {
            if (chargeLights[i] != null)
            {
                lightMaterials[i] = chargeLights[i].material;
                lightMaterials[i].EnableKeyword("_EMISSION");
            }
        }

        unpoweredLamp = new MaterialPropertyBlock();
        unpoweredLamp.SetColor("_EmissionColor", Color.black);

        ResetCharge();
        UpdatePower();
    }

    private void UpdatePower()
    {
        powerOn = false;

        if (powerSwitchSlot != null && powerSwitchSlot.isOccupied)
        {
            if (powerSwitchSlot.slotCurrentState == BlockSlot.slotStates.EventTick)
            {
                powerOn = true;
            }
            else if (powerSwitchSlot.slotCurrentState == BlockSlot.slotStates.DoOnce)
            {
                // The tower gets power for the length of the switch's one flash.
                powerOn = powerSwitchSlot.TriggerLightIsOn();
            }
        }

        if (powerOn != switchWasOn && switchSounds != null)
        {
            if (powerOn)
            {
                switchSounds.PlayOn();
            }
            else
            {
                switchSounds.PlayOff();
            }
        }

        switchWasOn = powerOn;

        SetSlotLampPower(powerSlot1);
        SetSlotLampPower(powerSlot2);
        SetSlotLampPower(powerSlot3);
    }

    private void SetSlotLampPower(BlockSlot slot)
    {
        if (slot == null || slot.slotLight == null)
            return;

        if (powerOn)
        {
            slot.slotLight.SetPropertyBlock(null);
        }
        else
        {
            slot.slotLight.SetPropertyBlock(unpoweredLamp);
        }
    }

    private void LateUpdate()
    {
        UpdatePower();

        if (!powerOn)
        {
            if (currentCharge > 0)
            {
                ResetCharge();
            }

            tickWasOn = false;
            usedSingleCharge = false;
            signalSent = false;
            return;
        }

        if (powerSlot1 == null || powerSlot2 == null || powerSlot3 == null)
            return;

        if (signalSent || chargeLights.Length == 0)
            return;

        BlockSlot.slotStates trigger = powerSlot1.slotCurrentState;
        bool hasAdd1 = powerSlot2.slotCurrentState == BlockSlot.slotStates.Add1;

        bool tickIsOn = trigger == BlockSlot.slotStates.EventTick
            && powerSlot1.TriggerLightIsOn();

        bool tickJustStarted = tickIsOn && !tickWasOn;
        tickWasOn = tickIsOn;

        if (!hasAdd1 || trigger != BlockSlot.slotStates.DoOnce)
        {
            usedSingleCharge = false;
        }

        bool chargedThisFrame = false;

        if (hasAdd1 && currentCharge < chargeLights.Length)
        {
            if (tickJustStarted)
            {
                AddOneCharge();
                chargedThisFrame = true;
            }
            else if (trigger == BlockSlot.slotStates.DoOnce && !usedSingleCharge)
            {
                AddOneCharge();
                chargedThisFrame = true;
                usedSingleCharge = true;
            }
        }

        if (currentCharge == chargeLights.Length &&
            powerSlot3.slotCurrentState == BlockSlot.slotStates.DoOnce)
        {
            signalSent = true;

            if (panelSounds != null && panelSounds.powerOnSound != null)
            {
                if (chargedThisFrame)
                {
                    StartCoroutine(PlaySignalAfterCharge());
                }
                else
                {
                    panelSounds.PlayOn();
                }
            }

            Debug.Log("Power panel sent the signal.", this);
            onSignalSent.Invoke();
            StartCoroutine(FinishGame());
        }
    }

    private IEnumerator FinishGame()
    {
        yield return new WaitForSeconds(2f);
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameOver");
    }

    private void AddOneCharge()
    {
        Material nextLight = lightMaterials[currentCharge];

        if (nextLight != null)
        {
            nextLight.SetColor("_EmissionColor", Color.green * 3f);
        }

        currentCharge++;

        if (panelSounds != null)
        {
            panelSounds.PlayOn();
        }
    }

    private IEnumerator PlaySignalAfterCharge()
    {
        yield return new WaitForSeconds(panelSounds.powerOnSound.length);
        panelSounds.PlayOn();
    }

    private void ResetCharge()
    {
        for (int i = 0; i < lightMaterials.Length; i++)
        {
            if (lightMaterials[i] != null)
            {
                lightMaterials[i].SetColor("_EmissionColor", Color.black);
            }
        }

        currentCharge = 0;
        signalSent = false;
    }
}