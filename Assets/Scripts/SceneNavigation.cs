using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigation : MonoBehaviour
{
    public void OpenBrakingScene()
    {
        LoadScene("BrakingScene");
    }

    public void OpenHomeScene()
    {
        LoadScene("HomeScene");
    }

    public void OpenFuelScene()
    {
        LoadScene("FuelScene");
    }

    public void OpenTransmissionScene()
    {
        LoadScene("TransmissionScene");
    }

    public void OpenSuspensionScene()
    {
        LoadScene("SuspensionScene");
    }
    public void OpenCoolingScene()
    {
        LoadScene("CoolingScene");
    }

    public void OpenSteeringScene()
    {
        LoadScene("SteeringScene");
    }

    private void LoadScene(string sceneName)
    {
        Debug.Log("Trying to load scene: " + sceneName);

        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError(
                "Scene not found in Build Profiles: " + sceneName
            );
        }
    }
}