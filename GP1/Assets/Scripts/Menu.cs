using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public void StartButton()
    {
        SceneManager.LoadScene("Scenes/The Levels/Level 1");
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
