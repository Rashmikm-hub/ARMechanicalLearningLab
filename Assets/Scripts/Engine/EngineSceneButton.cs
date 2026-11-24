using UnityEngine;
using UnityEngine.SceneManagement;

public class EngineSceneButton : MonoBehaviour
{
    public void OpenEngineScene()
    {
        SceneManager.LoadScene("EngineScene");
    }
}