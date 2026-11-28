using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class LogoMotion : MonoBehaviour
{
    [SerializeField] float timer1, timer2, timer3;
    [SerializeField] VideoPlayer video;
    [SerializeField] GameObject besmelah, videoObj, suggest;


    void Start()
    {
        StartCoroutine(Event_IE());
    }

    IEnumerator Event_IE()
    {
        besmelah.SetActive(true);
        yield return new WaitForSeconds(timer1);
        besmelah.SetActive(false);
        videoObj.SetActive(true);
        video.Play();
        yield return new WaitForSeconds(timer2);
        videoObj.SetActive(false);
        suggest.SetActive(true);
        yield return new WaitForSeconds(timer3);
        SceneManager.LoadSceneAsync(1);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
            SceneManager.LoadSceneAsync(1);

    }
}
