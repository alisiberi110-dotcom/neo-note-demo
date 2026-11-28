using UnityEngine;

[CreateAssetMenu(fileName = "MusicBoxCollection", menuName = "Scriptable Objects/MusicBoxCollection")]
public class MusicBoxCollection : ScriptableObject
{
    public MusicBox[] musicBoxes;
}
