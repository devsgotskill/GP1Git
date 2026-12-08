using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [SerializeField] private GameObject main_menu;
    [SerializeField] private GameObject settings;

    public void StartButton()
    {
        SceneManager.LoadScene("Scenes/New Levels/LevelOne");
    }
    public void SettingsButton()
    {
        settings.SetActive(true);
        main_menu.SetActive(false);
    }
    public void ExitButton()
    {
        Application.Quit();
    }
    public void BackButton()
    {
        settings.SetActive(false);
        main_menu.SetActive(true);
    }
}
