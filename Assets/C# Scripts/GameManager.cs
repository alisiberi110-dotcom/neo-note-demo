using UnityEngine.UI;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class GameManager : MonoBehaviour
{
    [Header("Level Data System")]
    public LevelDataCollection levelCollection;
    LevelData levelData;

    [Header("Wall Generation")]
    public GameObject walls; // has PolygonCollider2D and LineRenderer collider.
    public Material outlineMaterial;
    public float lineWith;

    [Header("Other")]
    public BallController ball;
    public AudioSource music;

    [Header("Note Pattern Settings")]
    public Image[] noteImages;
    public Animation[] noteImageAnim;
    public int[] patternIndexes;
    int noteScrollIndex = 0;

    [Header("Stop Menu")]
    [HideInInspector]public bool isActiveStopMenu = false;
    public GameObject stopMenuObj;

    bool hasDiamond = false;
    bool isDead = false;

    Item[] items;
    //public VideoPlayer video;

    public MusicBoxCollection musicBoxCollection;
    MusicBox musicBox;
    SFXPlayer sfxPlayer;
    public Animator bgAnim;
    public SpriteRenderer ballSpr;

    [Header("Bg Effect Settings")]
    public float maxTimerOfBgEffect;
    public float minTimerOfBgEffect;
    public Transform bgEffectLimUpRight;
    public Transform bgEffectLimLeftDown;
    public GameObject bgEffect;

    public GameObject winPage;
    public GameObject winEffect;

    string saveKey = "LVL";

    public void RestartLevel()
    {
        SceneManager.LoadSceneAsync(2);
    }

    public void NextLevel()
    {
        if (levelCollection.currentLevelIndex >= levelCollection.lastLevelIndex)
        {
            SceneManager.LoadSceneAsync(3);
        }
        else
        {
            levelCollection.currentLevelIndex++;
            SceneManager.LoadSceneAsync(2);
        }

    }


    IEnumerator SpawnBgEffect_IE()
    {
        while (true)
        {
            float timer = Random.Range(minTimerOfBgEffect, maxTimerOfBgEffect);
            if (timer == 0)
                timer = 1f;
            yield return new WaitForSeconds(timer);
            GameObject g = Instantiate(bgEffect, new Vector2(Random.Range(bgEffectLimLeftDown.position.x, bgEffectLimUpRight.position.x), Random.Range(bgEffectLimLeftDown.position.y, bgEffectLimUpRight.position.y)), Quaternion.identity);
            Destroy(g, 3f);
        }
    }

    void LoadLevelData() {
        if (levelCollection.MusicSilentMode)
            music.volume = 0f;
        if (levelCollection.SFXSilentMode)
            sfxPlayer.activeSound = false;

        levelData = levelCollection.levelDatas[levelCollection.currentLevelIndex];
        patternIndexes = levelData.notePatters;

        musicBox = musicBoxCollection.musicBoxes[levelData.musicBoxIndex];
        //patternImages = levelData.
    }
    private void LevelGeneration()
    {
        // Load Pattern
        int c = levelData.notePatters.Length;

        for (int i = 0; i < noteImages.Length; i++)
        {
            if (i < c)
            {
                noteImages[i].sprite = levelCollection.noteSpriteColorBlock[levelData.notePatters[i]].sprite;
                noteImages[i].color = levelCollection.noteSpriteColorBlock[levelData.notePatters[i]].color;
            }
            else
                noteImages[i].color = Color.clear;
        }

        // Set Ball Transform
        ball = FindObjectOfType<BallController>();
        ball.spawnPoint = levelData.ballPoint;
        ball.transform.position = levelData.ballPoint;


        // Generate The Wall
        Vector2[] inPoints = levelData.wallPoints;
        //Vector2[] outPoint = GetOutPoint(inPoints);
        Vector2[] outPoint = {new Vector2(-8, -8), new Vector2 (-8, 8), new Vector2 (8, 8), new Vector2 (8, -8) };

        PolygonCollider2D poly = walls.GetComponent<PolygonCollider2D>();
        poly.pathCount = 2;
        poly.SetPath(0, inPoints);
        poly.SetPath(1, outPoint);

        LineRenderer lr = walls.GetComponent<LineRenderer>();
        lr.material = outlineMaterial;
        lr.startWidth = lineWith;
        lr.endWidth = lineWith;

        lr.positionCount = inPoints.Length + 1;
        lr.useWorldSpace = true;

        for (int i = 0; i < inPoints.Length; i++)
            lr.SetPosition(i, inPoints[i]);
        lr.SetPosition(inPoints.Length, inPoints[0]);


        // Generate Items & Prefabs
        for (int i = 0; i < levelData.itemSpawns.Length; i++)
        {
            Instantiate(levelCollection.itemPrefabs[levelData.itemSpawns[i].itemId], levelData.itemSpawns[i].spawnLocation, levelData.itemSpawns[i].spawnRot);
        }
        for (int i = 0; i < levelData.notePatters.Length; i++)
        {
            //Instantiate(levelCollection.notePrefabs[levelData.noteBlocks[i].itemId], levelData.noteBlocks[i].spawnLocation, levelData.noteBlocks[i].spawnRot);
            Instantiate(levelCollection.notePrefabs[levelData.noteBlocks[i].itemId], levelData.noteBlocks[i].spawnLocation, levelData.noteBlocks[i].spawnRot);
        }
        for (int i = 0; i < levelData.prefabSpawns.Length; i++)
        {
            Instantiate(levelData.prefabSpawns[i].prefab, levelData.prefabSpawns[i].spawnLocation, levelData.prefabSpawns[i].spawnRot);
        }

        // Music Play
        music.clip = levelCollection.musics[Random.Range(0, levelCollection.musics.Length)];
        music.Play();
    }

    public void GetDiamond()
    {
        hasDiamond = true;
    }
    public void GiveNote (int index)
    {
        if (isDead)
            return;

        sfxPlayer.PlaySFX(musicBox.notes[index]);

        if (index == patternIndexes[noteScrollIndex])
        {
            noteImageAnim[noteScrollIndex].Play("Note Image Give");
            bgAnim.SetInteger("Index", index);
            noteScrollIndex++;
            if (noteScrollIndex == patternIndexes.Length)
                Win();
        }
        else
        {
            for (int i = 0; i <= noteScrollIndex; i++)
                noteImageAnim[i].Play("Note Image Lose");
            isDead = true;
            bgAnim.SetInteger("Index", levelData.firstColorBg);
            Dead();
        }
    }


    private void Win()
    {
        winPage.SetActive(true);
        winEffect.SetActive(true);
        //Time.timeScale = 0;
        ball.enabled = false;
        if (PlayerPrefs.GetInt(saveKey, 1) <= levelCollection.currentLevelIndex + 1 && levelCollection.currentLevelIndex < levelCollection.lastLevelIndex)
            PlayerPrefs.SetInt(saveKey, levelCollection.currentLevelIndex + 2);
    }

    public IEnumerator Dead_IE()
    {
        isDead = true;
        yield return new WaitForSeconds(0.3f);
        Dead();
    }
    public void Dead()
    {
        isDead = true;
        noteScrollIndex = 0;
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i].isDest)
            {
                items[i].Spawn();
            }
        }
        ball.DeadEvent();
        isDead = false;
    }

    private void Awake()
    {
        sfxPlayer = GetComponent<SFXPlayer>();
    }

    private void Start()
    {
        Time.timeScale = 1;
        Application.targetFrameRate = 60;

        LoadLevelData();
        ballSpr.sprite = levelCollection.ballSkins[PlayerPrefs.GetInt("SKIN", 0)];
        bgAnim.SetBool("Starting", true);
        bgAnim.SetInteger("Index", levelData.firstColorBg);
        LevelGeneration();
        items = FindObjectsOfType<Item>();
        //StartCoroutine(SpawnBgEffect_IE());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            StopMenu();
        }
    }

    public void StopMenu()
    {
        if (isActiveStopMenu)
        {
            //video.Play();
            stopMenuObj.SetActive(false);
            Time.timeScale = 1f;
            if (!levelCollection.MusicSilentMode)
                music.UnPause();
        }
        else
        {
            //video.Pause();
            stopMenuObj.SetActive(true);
            Time.timeScale = 0f;
            if (!levelCollection.MusicSilentMode)
                music.Pause();
        }
        isActiveStopMenu = !isActiveStopMenu;
    }

    /*Vector2[] GetOutPoint(Vector2[] inp)
    {
        const float w = 5f;
        Vector2 centerPoint = GetCenterPoint(inp);
        Vector2[] output = new Vector2[inp.Length];

        for (int i = 0; i < inp.Length; i++)
        {
            Vector2 addp = (inp[i] - centerPoint).normalized * w;
            output[i] = inp[i] + addp;
        }
        return output;
    }

    Vector2 GetCenterPoint(Vector2[] points)
    {
        Vector2 s = new Vector2();
        for (int i = 0; i < points.Length; i++)
            s += points[i];
        return s / points.Length;
    }*/

    public void LoadScene(int index)
    {
        SceneManager.LoadScene(index);
    }

}