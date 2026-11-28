using System;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelDataCollection", menuName = "Scriptable Objects/LevelDataCollection")]
public class LevelDataCollection : ScriptableObject
{
    public LevelData[] levelDatas;
    public int currentLevelIndex;
    public int lastLevelIndex;
    public GameObject[] itemPrefabs;
    public AudioClip[] musics;
    public GameObject[] notePrefabs;
    //public Sprite[] noteSprites;
    //public Color[] noteColors;
    public NoteSpriteColorBlock[] noteSpriteColorBlock;
    public Sprite[] ballSkins;
    public bool SFXSilentMode;
    public bool MusicSilentMode;
}

[Serializable]
public class NoteSpriteColorBlock
{
    public Color color;
    public Sprite sprite;
}
