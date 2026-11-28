using UnityEngine;

[CreateAssetMenu(fileName = "MusicBox", menuName = "Scriptable Objects/MusicBox")]
public class MusicBox : ScriptableObject
{
    public AudioClip[] notes;
}
