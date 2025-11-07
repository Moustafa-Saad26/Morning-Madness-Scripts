using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FridgeInventoryUI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Button cheeseButton;
    [SerializeField] private Button breadButton;
    [SerializeField] private Button tomatoButton;
    [SerializeField] private Button eggButton;
    [SerializeField] private Button lettuceButton;
    
    [SerializeField] private TextMeshProUGUI eggCountText;
    [SerializeField] private TextMeshProUGUI breadCountText;
    [SerializeField] private TextMeshProUGUI cheeseCountText;
    [SerializeField] private TextMeshProUGUI tomatoCountText;
    [SerializeField] private TextMeshProUGUI lettuceCountText;

    [SerializeField] private TextMeshProUGUI closeText;
    [SerializeField] private TextMeshProUGUI selectText;
    
    
    public event EventHandler OnFridgeClosed;

    public event EventHandler OnCheeseSelected;
    public event EventHandler OnBreadSelected;
    public event EventHandler OnTomatoSelected;
    public event EventHandler OnEggSelected;
    public event EventHandler OnLettuceSelected;
    
    private void Start()
    {
        Hide();
        UpdateVisual();
        Fridge.Instance.OnFridgeOpened += Fridge_OnFridgeOpened; // listens to the event of the fridge opening in Fridge.cs
        GameInput.Instance.OnUICancelPerformed += GameInput_OnUICancel; // listens to the event of the cancel button in GameInput.cs
        GameInput.Instance.OnUISubmitPerformed += GameInput_OnUISubmit;
        Fridge.Instance.OnPlayerPickedUpItem += Fridge_OnPlayerPickedUpItem;
        GameInput.Instance.OnKeysRebinded += GameInput_OnKeysRebinded;
        
    }

    private void Fridge_OnFridgeOpened(object sender, EventArgs e)
    {
        Show();
       
    }
    
    private void GameInput_OnKeysRebinded(object sender, EventArgs e)
    {
        UpdateVisual();
    }
    
    private void Fridge_OnPlayerPickedUpItem(object sender, EventArgs e)
    {
        UpdateVisual();
    }

    private void GameInput_OnUISubmit(object sender, EventArgs e)
    {
        GameObject selected = EventSystem.current.currentSelectedGameObject;
        if (selected == null) return;
        if(selected == cheeseButton.gameObject) OnCheeseSelected?.Invoke(this, EventArgs.Empty);
        else if(selected == breadButton.gameObject) OnBreadSelected?.Invoke(this, EventArgs.Empty);
        else if(selected == tomatoButton.gameObject) OnTomatoSelected?.Invoke(this, EventArgs.Empty);
        else if(selected == eggButton.gameObject) OnEggSelected?.Invoke(this, EventArgs.Empty);
        else if(selected == lettuceButton.gameObject) OnLettuceSelected?.Invoke(this, EventArgs.Empty);
        
    }

    
    private void GameInput_OnUICancel(object sender, EventArgs e)
    {
        OnFridgeClosed?.Invoke(this, EventArgs.Empty);
        Player.Instance.StopSearchingAnimation();
        Hide();
    }
    
    private void Hide()
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(false);
        }
        EventSystem.current.SetSelectedGameObject(null);
        GameInput.Instance.DisableUIInput();
        GameInput.Instance.EnablePlayerInput();
    }

    private void Show()
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(true);
        }
        GameInput.Instance.DisablePlayerInput();
        GameInput.Instance.EnableUIInput();
        EventSystem.current.SetSelectedGameObject(null); 
        StartCoroutine(HighlightButton(cheeseButton));
        UpdateVisual();

    }

    private void UpdateVisual()
    {
        eggCountText.text = Fridge.Instance.GetEggCount().ToString();
        breadCountText.text = Fridge.Instance.GetBreadCount().ToString();
        cheeseCountText.text = Fridge.Instance.GetCheeseCount().ToString();
        tomatoCountText.text = Fridge.Instance.GetTomatoCount().ToString();
        lettuceCountText.text = Fridge.Instance.GetLettuceCount().ToString();
        
        closeText.text = "Close: " + GameInput.Instance.GetBindingText(GameInput.Binding.Cancel);
        selectText.text = "Select: " + GameInput.Instance.GetBindingText(GameInput.Binding.Submit);
        
        

    }

    private System.Collections.IEnumerator HighlightButton(Button button)
    {
        yield return null;
        EventSystem.current.SetSelectedGameObject(button.gameObject);
    }

    private void OnDestroy()
    {
        Fridge.Instance.OnFridgeOpened -= Fridge_OnFridgeOpened; // listens to the event of the fridge opening in Fridge.cs
        GameInput.Instance.OnUICancelPerformed -= GameInput_OnUICancel; // listens to the event of the cancel button in GameInput.cs
        Fridge.Instance.OnPlayerPickedUpItem -= Fridge_OnPlayerPickedUpItem;
        GameInput.Instance.OnKeysRebinded -= GameInput_OnKeysRebinded;
        GameInput.Instance.OnUISubmitPerformed -= GameInput_OnUISubmit;
    }
}
