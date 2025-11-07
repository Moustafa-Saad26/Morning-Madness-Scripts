using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    
    private const string GAME_SCENE = "GameScene";
    
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button settingsButton;
    
    [SerializeField] private GameObject settingsUI;
    private bool isSettingsOpen = false;

    private void Awake()
    {
        
    }

    private void Start()
    {
        Time.timeScale = 1;
        settingsUI.SetActive(false);
        playButton.onClick.AddListener(LoadMainGame);
        quitButton.onClick.AddListener(QuitGame);
        settingsButton.onClick.AddListener(SettingsButtonPressed);
    }

    private void LoadMainGame()
    {
        Loader.LoadScene(Loader.Scene.GameScene);
    }
    
    private void QuitGame()
    {
        Application.Quit();
    }
    
    private void SettingsButtonPressed()
    {
        if (!isSettingsOpen)
        {
            settingsUI.SetActive(true);
            isSettingsOpen = true;
        }
        else if (isSettingsOpen)
        {
            settingsUI.SetActive(false);
            isSettingsOpen = false;
        }
            
    }
}
