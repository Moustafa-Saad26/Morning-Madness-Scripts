using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    [SerializeField] private Button backBtn;
    [SerializeField] private GameObject pauseUI;
    
    [SerializeField] private Button soundBtn;
    [SerializeField] private TextMeshProUGUI soundBtnText;

    [SerializeField] private Button moveUpBtn;
    [SerializeField] private Button moveDownBtn;
    [SerializeField] private Button moveLeftBtn;
    [SerializeField] private Button moveRightBtn;
    [SerializeField] private Button interactBtn;
    [SerializeField] private Button interactAlternateBtn;
    [SerializeField] private Button pauseBtn;
    
    [SerializeField] private TextMeshProUGUI moveUpText;
    [SerializeField] private TextMeshProUGUI moveDownText;
    [SerializeField] private TextMeshProUGUI moveLeftText;
    [SerializeField] private TextMeshProUGUI moveRightText;
    [SerializeField] private TextMeshProUGUI interactText;
    [SerializeField] private TextMeshProUGUI interactAlternateText;
    [SerializeField] private TextMeshProUGUI pauseText;

    [SerializeField] private GameObject keyListeningUI;

    private void Start()
    {
        UpdateText();
        
        backBtn?.onClick.AddListener(BackBtnPressed);
        soundBtn.onClick.AddListener(SoundBtnPressed);
        
        moveUpBtn.onClick.AddListener(() => RebindButton(GameInput.Binding.MoveUp));
        moveDownBtn.onClick.AddListener(() => RebindButton(GameInput.Binding.MoveDown));
        moveLeftBtn.onClick.AddListener(() => RebindButton(GameInput.Binding.MoveLeft));
        moveRightBtn.onClick.AddListener(() => RebindButton(GameInput.Binding.MoveRight));
        interactBtn.onClick.AddListener(() => RebindButton(GameInput.Binding.Interact));
        interactAlternateBtn.onClick.AddListener(() => RebindButton(GameInput.Binding.InteractAlternate));
        pauseBtn.onClick.AddListener(() => RebindButton(GameInput.Binding.Pause));
    }
    


    private void BackBtnPressed()
    {
        pauseUI?.SetActive(true);
        GameManager.Instance.SetUnpausable(true);
        this.gameObject.SetActive(false);
    }

    private void SoundBtnPressed()
    {
        SoundManager.Instance.ChangeVolume();
        UpdateText();
        SoundManager.Instance.UpdateVolume();
    }
    
    private void UpdateText()
    {
        soundBtnText.text = "Sound: " + SoundManager.Instance.GetVolume().ToString();
        moveUpText.text = "MoveUp: " + GameInput.Instance.GetBindingText(GameInput.Binding.MoveUp);
        moveDownText.text = "MoveDown: " + GameInput.Instance.GetBindingText(GameInput.Binding.MoveDown);
        moveLeftText.text = "MoveLeft: " + GameInput.Instance.GetBindingText(GameInput.Binding.MoveLeft);
        moveRightText.text = "MoveRight: " + GameInput.Instance.GetBindingText(GameInput.Binding.MoveRight);
        interactText.text = "Interact: " + GameInput.Instance.GetBindingText(GameInput.Binding.Interact);
        interactAlternateText.text = "InteractAlt: " + GameInput.Instance.GetBindingText(GameInput.Binding.InteractAlternate);
        pauseText.text = "Pause: " + GameInput.Instance.GetBindingText(GameInput.Binding.Pause);
    }

    private void RebindButton(GameInput.Binding binding)
    {
        keyListeningUI.SetActive(true);
        GameInput.Instance.RebindBinding(binding, () =>
        {
            UpdateText();
            keyListeningUI.SetActive(false);
        });
    }

   
}
