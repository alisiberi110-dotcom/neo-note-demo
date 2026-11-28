using UnityEngine;

public class SFXPlayer : MonoBehaviour
{
    AudioSource audioSource;
    [HideInInspector] public bool activeSound = true;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlaySFX (AudioClip clip, float volume = 1f)
    {
        if (!activeSound)
            return;

        audioSource.volume = volume;
        audioSource.clip = clip;
        audioSource.Play();
    }
}
