using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PowerSounds : MonoBehaviour
{
    public AudioClip powerOnSound;
    public AudioClip powerOffSound;

    private AudioSource speaker;

    private void Awake()
    {
        speaker = GetComponent<AudioSource>();
        speaker.playOnAwake = false;
    }

    public void PlayOn()
    {
        if (powerOnSound != null)
        {
            speaker.PlayOneShot(powerOnSound);
        }
    }

    public void PlayOff()
    {
        if (powerOffSound != null)
        {
            speaker.PlayOneShot(powerOffSound);
        }
    }
}