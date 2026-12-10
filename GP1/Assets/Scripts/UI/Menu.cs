using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [SerializeField] private GameObject main_menu;
    [SerializeField] private GameObject settings;

    public void StartButton()
    {
        SceneManager.LoadScene("Scenes/The Levels/StartingFacility (Pierre)");
        //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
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
