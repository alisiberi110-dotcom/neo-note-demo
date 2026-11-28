using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadScene : MonoBehaviour
{
    
    public void Ev()
    {
        SceneManager.LoadSceneAsync(1); 
    }
}
