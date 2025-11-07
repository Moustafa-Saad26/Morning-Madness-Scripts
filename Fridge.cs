using System;
using Unity.VisualScripting;
using UnityEngine;

public class Fridge : KitchenFurniture
{
    public static Fridge Instance { get; private set; }
    
    public event EventHandler OnFridgeOpened;
    public event EventHandler OnPlayerPickedUpItem;
    
    [SerializeField] private KitchenItemSO eggSO;
    [SerializeField] private KitchenItemSO breadSO;
    [SerializeField] private KitchenItemSO cheeseSO;
    [SerializeField] private KitchenItemSO tomatoSO;
    [SerializeField] private KitchenItemSO lettuceSO;

    [SerializeField] private FridgeInventoryUI fridgeUI;

    [SerializeField] private int eggsCount = 3;
    [SerializeField] private int cheeseCount = 3;
    [SerializeField] private int breadCount = 3;
    [SerializeField] private int tomatoCount = 3;
    [SerializeField] private int lettuceCount = 3;
    

    private new void Awake()
    {
        base.Awake();
        Instance = this;
    }

    private void Start()
    {
        fridgeUI.OnFridgeClosed += FridgeUI_OnFridgeClosed;
        
        fridgeUI.OnBreadSelected += FridgeUI_OnBreadSelected;
        fridgeUI.OnCheeseSelected += FridgeUI_OnCheeseSelected;
        fridgeUI.OnEggSelected += FridgeUI_OnEggSelected;
        fridgeUI.OnTomatoSelected += FridgeUI_OnTomatoSelected;
        fridgeUI.OnLettuceSelected += FridgeUI_OnLettuceSelected;
    }

    // ITEMS EVENTS
    private void FridgeUI_OnLettuceSelected(object sender, EventArgs e)
    {
        if (!GiveItemToPlayer(lettuceSO, lettuceCount)) return;
        lettuceCount--;
        OnPlayerPickedUpItem?.Invoke(this, EventArgs.Empty);
        CuttingCounter.Instance.ShowIcon();
    }

    private void FridgeUI_OnTomatoSelected(object sender, EventArgs e)
    {
        if(!GiveItemToPlayer(tomatoSO, tomatoCount)) return;
        tomatoCount--;
        OnPlayerPickedUpItem?.Invoke(this, EventArgs.Empty);
        CuttingCounter.Instance.ShowIcon();
    }

    private void FridgeUI_OnEggSelected(object sender, EventArgs e)
    {
        if (!GiveItemToPlayer(eggSO, eggsCount)) return;
        eggsCount--;
        OnPlayerPickedUpItem?.Invoke(this, EventArgs.Empty); // event to update visual ( count of the items on FridgeInventoryUI)
        if (Stove.Instance.GetState() == Stove.State.HasContainer && Stove.Instance.isContainerEmpty())
        {
            Stove.Instance.ShowIcon();
        }
    }

    private void FridgeUI_OnCheeseSelected(object sender, EventArgs e)
    {
        if (!GiveItemToPlayer(cheeseSO, cheeseCount)) return;
        cheeseCount--;
        OnPlayerPickedUpItem?.Invoke(this, EventArgs.Empty);
        CuttingCounter.Instance.ShowIcon();
    }

    private void FridgeUI_OnBreadSelected(object sender, EventArgs e)
    {
        
        if(!GiveItemToPlayer(breadSO, breadCount)) return;
        breadCount--;
        OnPlayerPickedUpItem?.Invoke(this, EventArgs.Empty); // event to update visual ( count of the items on FridgeInventoryUI)
        Microwave.Instance.ShowArrowIcon();
    }

    // FRIDGE CLOSED EVENT
    private void FridgeUI_OnFridgeClosed(object sender, EventArgs e)
    {
        SoundManager.Instance.PlayFridgeClosedSound();
    }

    

    public override void Interact(Player player)
    {
        player.PlaySearchingAnimation();
        SoundManager.Instance.PlayFridgeOpenSound();
        OnFridgeOpened?.Invoke(this, EventArgs.Empty); // Event to Open the Fridge UI
       
    }

    private bool GiveItemToPlayer(KitchenItemSO item, int itemCount)
    {
        if (Player.Instance.IsHoldingItem()) // if the player has an item
        {
            SoundManager.Instance.PlayErrorSound(transform.position);
            return false;
        }

        if (itemCount <= 0)
        {
            SoundManager.Instance.PlayErrorSound(transform.position);
            return false;       
        }
        
        Player.Instance.PlayPickingAnimation();
        SoundManager.Instance.PlayPickedUpSound(transform.position);
        GameObject spawnedItem = Instantiate(item.GetVisualPrefab(), Player.Instance.GetPlayerHoldPoint().position, Quaternion.identity);
        Player.Instance.SetCurrentItem(item, spawnedItem);
        return true;
    }
    
    public int GetEggCount()
    {
        return eggsCount;
    }

    public int GetBreadCount()
    {
        return breadCount;       
    }

    public int GetCheeseCount()
    {
        return cheeseCount;       
    }
    
    public int GetTomatoCount()
    {
        return tomatoCount;       
    }
    
    public int GetLettuceCount()
    {
        return lettuceCount;       
    }

    private void OnDestroy()
    {
        fridgeUI.OnFridgeClosed -= FridgeUI_OnFridgeClosed;
        fridgeUI.OnBreadSelected -= FridgeUI_OnBreadSelected;
        fridgeUI.OnCheeseSelected -= FridgeUI_OnCheeseSelected;
        fridgeUI.OnEggSelected -= FridgeUI_OnEggSelected;
        fridgeUI.OnTomatoSelected -= FridgeUI_OnTomatoSelected;
        fridgeUI.OnLettuceSelected -= FridgeUI_OnLettuceSelected;
    }
}

