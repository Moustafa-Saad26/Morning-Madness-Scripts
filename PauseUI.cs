using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseUI : MonoBehaviour
{
    [SerializeField] private Button settingsBtn;
    [SerializeField] private Button quitBtn;
    [SerializeField] private TextMeshProUGUI pauseText;
    
    [SerializeField] private GameObject settingsUI;

   

    private void OnEnable()
    {
        settingsBtn.onClick.AddListener(SettingsPressed);
        quitBtn.onClick.AddListener(Quit);
        pauseText.text = "Press " + GameInput.Instance.GetBindingText(GameInput.Binding.Unpause) + " to unpause";
        
    }
    

    private void SettingsPressed()
    {
        settingsUI.SetActive(true);
        GameManager.Instance.SetUnpausable(false);
        this.gameObject.SetActive(false);
    }
    
    private void Quit()
    {
        Loader.LoadScene(Loader.Scene.MainMenuScene);
    }

   

   
}
