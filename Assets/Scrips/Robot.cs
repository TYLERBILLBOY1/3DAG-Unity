using UnityEngine;

public class Robot : MonoBehaviour
{
    public BlockSlot slot;
    public MeshRenderer lightMesh;
    public MeshRenderer faceScreen;
    public RobotTalk robotTalk;

    public Texture deadFace;
    public Texture aliveFace;
    public Color glowColor = Color.green;
    public float glowStrength = 3f;
    public float deadFaceStrength = 0.5f;
    public float aliveFaceStrength = 2f;
    public float doOnceTime = 1f;

    private Material lightMaterial;
    private Material faceMaterial;
    private PowerSounds sounds;
    private BlockSlot.slotStates lastBlock;
    private float timer = 0f;
    private bool powered = false;

    private void Start()
    {
        sounds = GetComponent<PowerSounds>();

        // get the materials and make sure emission is on
        if (lightMesh != null)
        {
            lightMaterial = lightMesh.material;
            lightMaterial.EnableKeyword("_EMISSION");
        }

        if (faceScreen != null)
        {
            faceMaterial = faceScreen.material;
            faceMaterial.EnableKeyword("_EMISSION");
        }

        RobotOff();
    }

    private void Update()
    {
        if (slot == null)
            return;

        // did the block in the slot change?
        if (slot.slotCurrentState != lastBlock)
        {
            lastBlock = slot.slotCurrentState;

            if (lastBlock == BlockSlot.slotStates.EventTick)
            {
                RobotOn();
            }
            else if (lastBlock == BlockSlot.slotStates.DoOnce)
            {
                RobotOn();
                timer = doOnceTime;
            }
            else
            {
                RobotOff();
            }
        }

        // do once turns off after the timer runs out
        if (lastBlock == BlockSlot.slotStates.DoOnce && powered && timer > 0f)
        {
            timer -= Time.deltaTime;

            if (timer <= 0f)
            {
                RobotOff();
            }
        }
    }

    private void RobotOn()
    {
        if (!powered && sounds != null)
        {
            sounds.PlayOn();
        }

        powered = true;

        if (lightMaterial != null)
        {
            lightMaterial.SetColor("_EmissionColor", glowColor * glowStrength);
        }

        // alive face, bright
        if (faceMaterial != null)
        {
            faceMaterial.SetTexture("_EmissionMap", aliveFace);
            faceMaterial.SetColor("_EmissionColor", Color.white * aliveFaceStrength);
        }

        if (robotTalk != null)
        {
            robotTalk.StartTalking();
        }
    }

    private void RobotOff()
    {
        if (powered && sounds != null)
        {
            sounds.PlayOff();
        }

        powered = false;

        if (lightMaterial != null)
        {
            lightMaterial.SetColor("_EmissionColor", Color.black);
        }

        // dead face, dim
        if (faceMaterial != null)
        {
            faceMaterial.SetTexture("_EmissionMap", deadFace);
            faceMaterial.SetColor("_EmissionColor", Color.white * deadFaceStrength);
        }

        if (robotTalk != null)
        {
            robotTalk.StopTalking();
        }
    }
}