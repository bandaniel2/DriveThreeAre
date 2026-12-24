using UnityEngine;

public class CarAudio : MonoBehaviour
{
    [SerializeField] private AudioSource gasAudioSource;
    [SerializeField] private AudioSource brakeAudioSource;

    private bool wasBraking = false;

    public void PlayCarSound(float moveInput)
    {
        bool isGassing = moveInput > 0.01f;
        bool isBraking = moveInput < -0.01f;

        if (isGassing)
        {
            if (!gasAudioSource.isPlaying)
            {
                gasAudioSource.Play();
            }
        }
        else
        {
            if (gasAudioSource.isPlaying)
            {
                gasAudioSource.Stop();
            }
        }

        if (isBraking)
        {
            if (!wasBraking) 
            {
                brakeAudioSource.Play();
            }
        }
        else
        {
            if (brakeAudioSource.isPlaying)
            {
                brakeAudioSource.Stop();
            }
        }

        wasBraking = isBraking;
    }
}
