using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public void StartButton()
    {
        SceneManager.LoadScene("Scenes/TestLevelOne");
    }
    public void SettingsButton()
    {
        SceneManager.LoadScene("Scenes/Settings");
    }
    public void ExitButton()
    {
        Application.Quit();
    }
    public void BackButton()
    {
        SceneManager.LoadScene("Scenes/Menu");
    }
}
