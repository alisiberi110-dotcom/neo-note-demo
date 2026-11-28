using UnityEngine;

public abstract class Item : MonoBehaviour
{
    Animation anim;
    AudioSource sfx;
    public GameObject destEffect;
    public GameObject[] effects;
    public float effectDestTime;
    public bool isDest = false;
    Collider2D col;

    private void Awake()
    {
        anim = GetComponent<Animation>();
        col = GetComponent<Collider2D>();
        if (GetComponent<AudioSource>() != null)
            sfx = GetComponent<AudioSource>();
    }

    public void ItemEvent()
    {
        isDest = true; 
        anim.Play("Item End");
        col.enabled = false;
        if (sfx != null)
            sfx.Play();
        if (destEffect != null)
        {
            GameObject e = Instantiate(destEffect, transform.position, transform.rotation);
            Destroy(e, effectDestTime);
        }
        for (int i = 0; i < effects.Length; i++)
            effects[i].SetActive(false);
        LocalItemEvent();
    }
    public abstract void LocalItemEvent();

    public void Spawn()
    {
        isDest = false;
        anim.Play("Item Start");
        col.enabled = true;
        if (destEffect != null)
        {
            GameObject e = Instantiate(destEffect, transform.position, transform.rotation);
            Destroy(e, effectDestTime);
        }
        for (int i = 0; i < effects.Length; i++)
            effects[i].SetActive(true);
    }
}
