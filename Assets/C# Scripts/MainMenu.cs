using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Buttons Settings")]
    public MenuBtnBlock[] buttonsSettings;

    [Header("Main Settings")]
    public LevelDataCollection levelCollections;
    public Button[] levelButtons;
    public GameObject[] locks;
    public TMP_Text[] levelNums;


    [Header("Fade Effect Settings")]
    public Animation fadeInEffect;
    string fadeInAnimName = "Fade In";


    [Header("Level Loading")]
    string saveKey = "LVL";
    public string levelsSceneName;


    bool musicIsActive = true, soundIsActive = true;

    [Header("Skin Settings")]
    public GameObject[] skinObjs;
    public GameObject[] tickObjs;
    int skinIndex, choosesSkin;

    public AudioClip onSound, offSound;
    public AudioSource sound;

    const string soundActivateKey = "SOUND_KEY", musicActivateKey = "MUSIC_KEY";
    SFXPlayer _SFXPlayer;

    public Animation firstPageAnim, buttonsAnim;

    bool activeExitMenu = false, canExit = false;
    public UnityEvent activeStopMenuEv, unactiveStopMenuEv;

    public void SkinScroll (bool goNext)
    {
        int temp = skinIndex;

        if (goNext)
        {
            skinIndex++;
            if (skinIndex == skinObjs.Length)
                skinIndex = 0;
        }
        else
        {
            skinIndex--;
            if (skinIndex == -1)
                skinIndex = skinObjs.Length - 1;
        }

        skinObjs[temp].SetActive(false);
        skinObjs[skinIndex].SetActive(true);
    }

    public void ChooseSkin()
    {
        PlayerPrefs.SetInt("SKIN", skinIndex);
        tickObjs[choosesSkin].SetActive(false);
        choosesSkin = skinIndex;
        tickObjs[choosesSkin].SetActive(true);
    }

    void LoadSkinPage()
    {
        choosesSkin = PlayerPrefs.GetInt("SKIN", 0);
        skinIndex = choosesSkin;

        for (int i = 0; i < skinObjs.Length; i++)
        {
                skinObjs[i].SetActive(i == choosesSkin);
                tickObjs[i].SetActive(i == choosesSkin);
        }
    }

    public void FirstPage()
    {
        StartCoroutine(FirstPage_IE());
    }
    public void LoadScene(int number)
    {
        SceneManager.LoadSceneAsync(number);
    }
    IEnumerator FirstPage_IE()
    {
        firstPageAnim.Play("End First Page");
        yield return new WaitForSeconds(0.5f);
        buttonsAnim.Play();
        yield return new WaitForSeconds(2.1f);
        canExit = true;
    }

    public void ActivateCanExit ()
    {
        activeExitMenu = !activeExitMenu;
    }

    public void ShowPopup (GameObject p)
    {
        p.SetActive (true);
    }
    public void HidePopup(GameObject p)
    {
        p.SetActive (false);
    }
    public void ExitGame()
    {
        Application.Quit ();
    }
    public void LoadLevel (int level)
    {
        StartCoroutine(LoadLevel_IE(level));
    }
    IEnumerator LoadLevel_IE (int level)
    {
        if (level >= 0)
        {
            levelCollections.currentLevelIndex = level;
            fadeInEffect.Play(fadeInAnimName);
            yield return new WaitForSeconds(fadeInEffect.GetClip(fadeInAnimName).length);
            SceneManager.LoadSceneAsync(2);
        }
    }
    public void StartGame()
    {
        PlayerPrefs.DeleteKey(saveKey);
        LoadLevel(0);
    }


    void Start()
    {
        Time.timeScale = 1f;
        Application.targetFrameRate = 60;

        if (!levelCollections.MusicSilentMode)
            music.Play();
        else
        {
            musicImg.sprite = musicOffSpr;
            musicIsActive = false;
        }

        LoadSkinPage();
        _SFXPlayer = GetComponent<SFXPlayer>();
        /*if (PlayerPrefs.GetInt(musicActivateKey, 1) == 0)
        {
            musicIsActive = false;
            music.Pause();
            musicImg.sprite = musicOffSpr;
        }
        if (PlayerPrefs.GetInt(soundActivateKey, 1) == 0)
        {
            soundIsActive = false;
            _SFXPlayer.activeSound = false;
            soundImg.sprite = soundOffSpr;
        }*/
        ActivateLevels();
        LoadButtons();
    }

    void ActivateLevels()
    {
        levelCollections.currentLevelIndex = 0;

        int saveIndex = PlayerPrefs.GetInt(saveKey, 1);
        // Lock All Level Buttons
        for (int i = 0; i < saveIndex; i++)
        {
            levelButtons[i].interactable = true;
            locks[i].SetActive(false);
            levelNums[i].text = (i + 1).ToString();
            levelNums[i].gameObject.SetActive(true);
        }
    }


    private void Update()
    {
        if (canExit && Input.GetKeyDown(KeyCode.Escape))
        {
            if (!activeExitMenu)
                activeStopMenuEv.Invoke();
        }// Rename
        activeExitMenu = !activeExitMenu;
    }

    void LoadButtons()
    {
        foreach (MenuBtnBlock button in buttonsSettings)
        {
            button.iconImg.sprite = button.icon;
            button.colorImage.color = button.imgColor;
            button.englishTitleTxt.color = button.entextColor;

            button.persianTitleTxt.text = button.persianTitle;
            button.englishTitleTxt.text = button.englishTitle;
            button.comp.onClick.AddListener(button.btnEvent.Invoke);
        }
    }

    [SerializeField] AudioSource music;
    public Image soundImg, musicImg;
    public Sprite soundOnSpr, musicOnSpr, soundOffSpr, musicOffSpr;
    public void SetMusicMode()
    {
        musicIsActive = !musicIsActive;

        if (musicIsActive)
        {
            if (!music.isPlaying)
                music.Play();
            else
                music.UnPause();
            musicImg.sprite = musicOnSpr;
            levelCollections.MusicSilentMode = false;
            sound.clip = onSound;
            //PlayerPrefs.SetInt(musicActivateKey, 1);
        }
        else
        {
            music.Pause();
            musicImg.sprite = musicOffSpr;
            levelCollections.MusicSilentMode = true;
            sound.clip = offSound;
            //PlayerPrefs.SetInt(musicActivateKey, 0);
        }
        sound.Play();
    }

    public void SetSoundMode()
    {
        soundIsActive = !soundIsActive;

        if (soundIsActive)
        {
            _SFXPlayer.activeSound = true;
            soundImg.sprite = soundOnSpr;
            PlayerPrefs.SetInt(soundActivateKey, 1);
        }
        else
        {
            _SFXPlayer.activeSound = false;
            soundImg.sprite = soundOffSpr;
            PlayerPrefs.SetInt(soundActivateKey, 1);
        }
    }
}

[Serializable]
public class MenuBtnBlock
{
    public string englishTitle, persianTitle;
    public Sprite icon;
    public Image iconImg;
    public Button comp;
    public Color imgColor, entextColor;
    public TMP_Text englishTitleTxt, persianTitleTxt;
    public Image colorImage;
    public UnityEvent btnEvent;
}
