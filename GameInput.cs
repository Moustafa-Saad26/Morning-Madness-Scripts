using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }
    
    private const string KEY_BINDINGS = "KeyBindings";
    
    private InputSystem_Actions playerInputActions;
    public event EventHandler OnInteractPerformed;
    public event EventHandler OnUICancelPerformed;
    public event EventHandler OnUISubmitPerformed;
    public event EventHandler OnInteractAlternatePerformed;
    public event EventHandler OnPausePerformed;
    public event EventHandler OnUnpausePerformed;
    public event EventHandler OnKeysRebinded;



    public enum Binding
    {
        MoveUp,
        MoveDown,
        MoveLeft,
        MoveRight,
        Interact,
        InteractAlternate,
        Pause,
        Cancel,
        Submit,
        Unpause
    }
   
    private void Awake()
    {
        Instance = this;
        playerInputActions = new InputSystem_Actions();
        if (PlayerPrefs.HasKey(KEY_BINDINGS))
        {
            playerInputActions.LoadBindingOverridesFromJson(PlayerPrefs.GetString(KEY_BINDINGS));
        }
        playerInputActions.Player.Enable();
        playerInputActions.Player.Interact.performed += Interact_Performed;
        playerInputActions.Player.InteractAlternate.performed += InteractAlternate_Performed;
        playerInputActions.Player.Pause.performed += Pause_Performed;
        
        playerInputActions.UI.Cancel.performed += UI_CancelPerformed;
        playerInputActions.UI.Submit.performed += UI_SubmitPerformed;
        playerInputActions.UI.Unpause.performed += UI_UnpausePerformed;
        
    }

    private void Start()
    {
        
    }

    private void UI_UnpausePerformed(InputAction.CallbackContext obj)
    {
        OnUnpausePerformed?.Invoke(this, EventArgs.Empty);
    }

    private void Pause_Performed(InputAction.CallbackContext obj)
    {
        OnPausePerformed?.Invoke(this, EventArgs.Empty);
    }

    private void InteractAlternate_Performed(InputAction.CallbackContext obj)
    {
        OnInteractAlternatePerformed?.Invoke(this, EventArgs.Empty);
    }
    private void UI_SubmitPerformed(InputAction.CallbackContext obj)
    {
        OnUISubmitPerformed?.Invoke(this, EventArgs.Empty);
    }

    private void UI_CancelPerformed(InputAction.CallbackContext obj)
    {
        OnUICancelPerformed?.Invoke(this, EventArgs.Empty);
    }


    private void Interact_Performed(InputAction.CallbackContext obj)
    {
        OnInteractPerformed?.Invoke(this, EventArgs.Empty); // Publishes OnInteractButton event
    }
    
    public Vector2 GetMovementVectorNormalized()
    {
        return playerInputActions.Player.Move.ReadValue<Vector2>().normalized;
    }

    public void EnablePlayerInput()
    {
        playerInputActions.Player.Enable();
    }
    public void DisablePlayerInput()
    {
        playerInputActions.Player.Disable();
    }

    public void EnableUIInput()
    {
        playerInputActions.UI.Enable();
    }
    public void DisableUIInput()
    {
        playerInputActions.UI.Disable();
    }
    
    public string GetBindingText(Binding binding)
    {
        switch (binding)
        { 
            default:
            case Binding.Interact:
                return playerInputActions.Player.Interact.bindings[0].ToDisplayString();
            case Binding.InteractAlternate:
                return playerInputActions.Player.InteractAlternate.bindings[0].ToDisplayString();
            case Binding.Pause:
                return playerInputActions.Player.Pause.bindings[0].ToDisplayString();
            case Binding.MoveUp:
                return playerInputActions.Player.Move.bindings[2].ToDisplayString();
            case Binding.MoveDown:
                return playerInputActions.Player.Move.bindings[4].ToDisplayString();
            case Binding.MoveLeft:
                return playerInputActions.Player.Move.bindings[6].ToDisplayString();
            case Binding.MoveRight:
                return playerInputActions.Player.Move.bindings[8].ToDisplayString();
            case Binding.Cancel:
                return playerInputActions.UI.Cancel.bindings[1].ToDisplayString();
            case Binding.Submit:
                return playerInputActions.UI.Submit.bindings[1].ToDisplayString();
            case Binding.Unpause:
                return playerInputActions.UI.Unpause.bindings[0].ToDisplayString();
            
        }
    }

    public void RebindBinding(Binding binding, Action onActionRebound)
    {
        playerInputActions.Player.Disable();
        playerInputActions.UI.Disable();
        InputAction playerInputAction;
        InputAction uiInputAction;
        int playerIndex;
        int uiIndex;

        switch (binding)
        {
            default:
            case Binding.MoveUp:
                playerIndex = 2;
                playerInputAction = playerInputActions.Player.Move;
                uiIndex = 17;
                uiInputAction = playerInputActions.UI.Navigate;
                break;
            case Binding.MoveDown:
                playerIndex = 4;
                playerInputAction = playerInputActions.Player.Move;
                uiIndex = 19;
                uiInputAction = playerInputActions.UI.Navigate;
                break;
            case Binding.MoveLeft:
                playerIndex = 6;
                playerInputAction = playerInputActions.Player.Move;
                uiIndex = 21;
                uiInputAction = playerInputActions.UI.Navigate;
                break;
            case Binding.MoveRight:
                playerIndex = 8;
                playerInputAction = playerInputActions.Player.Move;
                uiIndex = 23;
                uiInputAction = playerInputActions.UI.Navigate;
                break;
            case Binding.Interact:
                playerIndex = 0;
                playerInputAction = playerInputActions.Player.Interact;
                uiIndex = 1;
                uiInputAction = playerInputActions.UI.Submit;
                break;
            case Binding.InteractAlternate:
                playerIndex = 0;
                playerInputAction = playerInputActions.Player.InteractAlternate;
                uiIndex = 1;
                uiInputAction = playerInputActions.UI.Cancel;
                break;
            case Binding.Pause:
                playerIndex = 0;
                playerInputAction = playerInputActions.Player.Pause;
                uiIndex = 0;
                uiInputAction = playerInputActions.UI.Unpause;
                break;
        }
        
        playerInputAction.PerformInteractiveRebinding(playerIndex).OnComplete(callback =>
        {
            
            string bindingPath = playerInputAction.bindings[playerIndex].effectivePath;
            uiInputAction.RemoveBindingOverride(uiIndex);
            uiInputAction.ApplyBindingOverride(uiIndex, bindingPath);
            OnKeysRebinded?.Invoke(this, EventArgs.Empty);
            callback.Dispose();
            playerInputActions.Player.Enable();
            playerInputActions.UI.Enable();
            onActionRebound?.Invoke();
            PlayerPrefs.SetString(KEY_BINDINGS, playerInputActions.SaveBindingOverridesAsJson());
            PlayerPrefs.Save();
            Debug.Log("Saved :" + bindingPath);
        }).Start();
    }

    

}
