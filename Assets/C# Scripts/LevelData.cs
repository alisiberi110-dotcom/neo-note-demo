using System;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Scriptable Objects/LevelData")]
public class LevelData : ScriptableObject
{
    [Header("Building Level")]
    public Vector2 ballPoint;
    public Vector2[] wallPoints;
    public ItemSpawnBlock[] itemSpawns;
    public PrefabSpawnBlock[] prefabSpawns;
    public int[] notePatters;
    public ItemSpawnBlock[] noteBlocks;
    public int musicBoxIndex;
    public int firstColorBg;
}

[Serializable]
public class ItemSpawnBlock
{
    public int itemId;
    public Vector2 spawnLocation;
    public Quaternion spawnRot;
}


[Serializable]
public class PrefabSpawnBlock
{
    public GameObject prefab;
    public Vector2 spawnLocation;
    public Quaternion spawnRot;
}