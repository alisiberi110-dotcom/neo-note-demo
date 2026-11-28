using System.Collections;
using UnityEngine;

public class BallController : MonoBehaviour
{
    [HideInInspector] public Vector2 spawnPoint;
    SpriteRenderer spr;
    Vector2 firstPos = Vector2.zero, lastPos = Vector2.zero;
    public float maxRange, speedZarib, kahesh;
    float currentSpeed = 0;
    Vector2 direction = Vector2.zero;
    public LayerMask wallLayer;
    bool isMove = false, loadBall = false;
    GameManager manager;
    public float touchRange;
    bool isDead = false;
    //public float maxTimer;
    Collider2D coll;
    bool isLimited = false;
    //SFXPlayer sfxPlayer;
    AudioSource ads;
    public AudioClip[] barkhordSounds;
    public float barkhordVolum;

    private void Start()
    {
        manager = FindObjectOfType<GameManager>();
        spr = GetComponent<SpriteRenderer>();
        coll = GetComponent<Collider2D>();
        ads = GetComponent<AudioSource>();
        ads.volume = barkhordVolum;
    }
    public Transform arrow;
    public float arrowZarib;
    void Update()
    {
        if (!manager.isActiveStopMenu)
        {

            if (!isMove && !manager.isActiveStopMenu)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    firstPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                    if (Vector2.Distance(firstPos, transform.position) < touchRange)
                        isLimited = true;
                    loadBall = true;
                }
                else if (Input.GetMouseButtonUp(0))
                {
                    lastPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                    if (isLimited)
                        Moveing();
                    isLimited = false;
                    loadBall = false;
                }

                if (loadBall && isLimited)
                {
                    Vector2 mp = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                    Vector2 vec = new Vector2(transform.position.x, transform.position.y) - mp;
                    float angle = Mathf.Atan2(vec.y, vec.x) * Mathf.Rad2Deg - 90;
                    arrow.localRotation = Quaternion.Euler(0, 0, angle);
                    float a = Mathf.Clamp(vec.sqrMagnitude, 0f, maxRange) * arrowZarib;
                    arrow.localScale = new Vector3(1, a, 1);
                }
                else
                {
                    arrow.localScale = Vector3.zero;
                }
            }

            if (!isDead)
                transform.Translate(direction * currentSpeed * Time.deltaTime);
            if (currentSpeed > 0)
            {
                currentSpeed -= Time.deltaTime * kahesh;
                if (currentSpeed < 0)
                {
                    currentSpeed = 0;
                    //Invoke("DeadEvent", 0.3f);
                    StartCoroutine(manager.Dead_IE());
                }
            }
            else
            {
                isMove = false;
            }
        }
    }

    public void SpeedUp()
    {
        currentSpeed = speedZarib * maxRange;
    }

    void Moveing()
    {
        isMove = true;
        //Vector2 vec = firstPos - lastPos;
        Vector2 vec = new Vector2 (transform.position.x, transform.position.y) - lastPos;
        direction = vec.normalized;
        currentSpeed = speedZarib * Mathf.Clamp(vec.sqrMagnitude, 0f, maxRange);
        firstPos = Vector2.zero;
        lastPos = Vector2.zero;
    }

    public GameObject deadEffect, spawnEffect;
    public void DeadEvent()
    {
        isDead = true;
        StartCoroutine(DeadEvent_IE());
    }

    IEnumerator DeadEvent_IE()
    {
        isDead = true;
        coll.enabled = false;
        const float TIME = 2f;
        GameObject d = Instantiate(deadEffect, transform.position, Quaternion.identity);
        spr.enabled = false;
        Destroy(d, TIME);
        yield return new WaitForSeconds(0.5f);
        isMove = false;
        transform.position = spawnPoint;
        direction = Vector2.zero;
        currentSpeed = 0f;
        GameObject s = Instantiate(spawnEffect, transform.position, Quaternion.identity);
        spr.enabled = true;
        Destroy(s, TIME);
        coll.enabled = true;
        isDead = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Trap"))
            manager.Dead();

        if ((wallLayer & (1 << collision.gameObject.layer)) == 0 && !collision.gameObject.CompareTag("Item"))
            return;

        ads.clip = barkhordSounds[Random.Range(0, barkhordSounds.Length)];
        ads.Play();
        Vector2 normal = collision.contacts[0].normal;
        direction = Vector2.Reflect(direction, normal);
        // Effect

        if (collision.gameObject.CompareTag("Item"))
        {
            collision.gameObject.GetComponent<Item>().ItemEvent();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Item"))
        {
            collision.GetComponent<Item>().ItemEvent();
        }
        else if (collision.CompareTag("Trap"))
        {
            manager.Dead();
        }
    }
}