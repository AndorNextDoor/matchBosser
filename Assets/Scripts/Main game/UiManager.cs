using UnityEngine;
using UnityEngine.SceneManagement;

public class UiManager : MonoBehaviour
{
    public static UiManager instance;

    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject settingsMenu;
    [SerializeField] private GameObject gameModeMenu;
    [SerializeField] private GameObject menuEventSystems;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(this);
        }

        instance = this;
    }

    public void ExitGame()
    {
        Application.Quit(); 
    }

    public void OpenMainMenu()
    {
        CloseMenus();
        mainMenu.SetActive(true);
    }

    public void OpenSettingsMenu()
    {
        CloseMenus();
        settingsMenu.SetActive(true);
    }

    public void OpenGameModeMenu()
    {
        CloseMenus();
        gameModeMenu.SetActive(true);
    }

    public void CloseMenus()
    {
        mainMenu?.SetActive(false);
        settingsMenu?.SetActive(false);
        gameModeMenu?.SetActive(false);

        menuEventSystems.SetActive(true);
    }

    public void StartGameButton()
    {
        if (GameState.GameIsRunning)
        {
            GameObject.FindGameObjectWithTag("GameParentObject").transform.GetChild(0).gameObject.SetActive(true);

            // On menu closing close the event system too to not double them on the scene
            CloseMenus();
            menuEventSystems.SetActive(false);
            // Resume
            return;
        }
        SceneManager.LoadScene(1);
    }

    public void ShowMenuUI()
    {
        GameObject.FindGameObjectWithTag("GameParentObject").transform.GetChild(0).gameObject.SetActive(false);
        OpenMainMenu();
    }
}
