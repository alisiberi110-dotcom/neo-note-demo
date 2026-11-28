using UnityEngine;

public class SFXSender : MonoBehaviour
{
    [SerializeField] bool firstPlay;
    [SerializeField] AudioClip clip;
    [SerializeField] float volume;
    SFXPlayer player;
    void Start()
    {
        player = FindObjectOfType<SFXPlayer>();
        if (firstPlay)
            Send();
    }


    void Send()
    {
        player.PlaySFX(clip, volume);
    }
}
