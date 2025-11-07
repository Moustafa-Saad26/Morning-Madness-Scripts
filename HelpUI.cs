using System;
using TMPro;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class HelpUI : MonoBehaviour
{
 

    private enum Interactable
    {
        Microwave,
        CuttingCounter,
        Stove,
        PlateNeeded,
        StartUI,
        FinishChair,
    }
    
    [SerializeField] private Interactable interactable;
    
    
    
    [SerializeField] private TextMeshProUGUI helpText;
    
    private void Start()
    {
       UpdateText();
       GameInput.Instance.OnKeysRebinded += GameInput_OnKeysRebinded;
    }

    private void GameInput_OnKeysRebinded(object sender, EventArgs e)
    {
        UpdateText();
    }

    private void UpdateText()
    {
        switch (interactable)
        {
            default:
            case Interactable.Microwave:
                helpText.text = "Turn On: " + GameInput.Instance.GetBindingText(GameInput.Binding.InteractAlternate);
                break;
            case Interactable.StartUI:
                helpText.text = "Press " + GameInput.Instance.GetBindingText(GameInput.Binding.Interact) + " to start the game immediately.";
                break;
            case Interactable.CuttingCounter:
                helpText.text = "Cut: " + GameInput.Instance.GetBindingText(GameInput.Binding.InteractAlternate);
                break;
            case Interactable.PlateNeeded:
                helpText.text = "Plate Needed";
                break;
            case Interactable.FinishChair:
                helpText.text = "Finish Game: " + GameInput.Instance.GetBindingText(GameInput.Binding.Interact);
                break;
            case Interactable.Stove:
                helpText.text = "Turn On: " + GameInput.Instance.GetBindingText(GameInput.Binding.InteractAlternate);
                break;
                
        }
    }

    private void OnDestroy()
    {
        GameInput.Instance.OnKeysRebinded -= GameInput_OnKeysRebinded;
    }
}
