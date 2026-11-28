using TMPro;
using UnityEngine;

public class LogDebug : MonoBehaviour
{
    [SerializeField] TMP_Text text;

    void Start()
    {
        InvokeRepeating("ev", 0.5f, 0.5f);
    }

    // Update is called once per frame
    void ev()
    {
        Resolution res = Screen.currentResolution;
        text.text = "R: " + res.width + "X" + res.height + "\n" + "FPS: " + (int)(1 / Time.deltaTime);
    }
}
