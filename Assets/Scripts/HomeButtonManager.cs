using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeButtonManager : MonoBehaviour
{
    public void GoToHome()
    {
        SceneManager.LoadScene("HomeScene");
    }
}