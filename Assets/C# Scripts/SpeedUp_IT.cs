using UnityEngine;

public class SpeedUp_IT : Item
{
    BallController ball;
    AudioSource player;
    public AudioClip clip;
    public float valum;

    private void Start()
    {
        ball = FindObjectOfType<BallController>();
        player = GetComponent<AudioSource>();
    }

    public override void LocalItemEvent()
    {
        ball.SpeedUp();
        player.volume = valum;
        player.clip = clip;
        player.Play();
    }

}
