using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    [SerializeField] private AudioClip teleportSound;
    [SerializeField] private AudioClip boomSound;
    
    public void PlaySound(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }

    private void OnEnable()
    {
        Car.CarFell += PlayTeleport;
        TimeManager.GameOver += PlayBoom;
    }

    private void OnDisable()
    {
        Car.CarFell -= PlayTeleport;
        TimeManager.GameOver -= PlayBoom;
    }

    private void PlayTeleport()
    {
        PlaySound(teleportSound);
    }

    private void PlayBoom(float _)
    {
        audioSource.PlayOneShot(boomSound);
    }
}
