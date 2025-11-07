using UnityEngine;

public class CuttingCounter : PlaceholderFurniture
{
    public static CuttingCounter Instance { get; private set; }
    
    [SerializeField] private Animator knifeAnimator;
    [SerializeField] private ProgressBarUI progressBarUI;
    [SerializeField] private GameObject helpUI;
    [SerializeField] private GameObject plateNeededUI; 
        
    [SerializeField] private KitchenItemSO tomatoCompleteSO;
    [SerializeField] private KitchenItemSO cheeseCompleteSO;
    [SerializeField] private KitchenItemSO lettuceCompleteSO;
    [SerializeField] private KitchenItemSO tomatoCutSO;
    [SerializeField] private KitchenItemSO cheeseCutSO;
    [SerializeField] private KitchenItemSO lettuceCutSO;
    [SerializeField] private KitchenItemSO plateSO;
    [SerializeField] private GameObject arrowIcon;
    
    
    
    
    private int cutsMax;
    private int currentCuts;
    
    private const string IS_CUTTING = "isCutting";

    private bool hasReadyFood;

    private new void Awake()
    {
        base.Awake();
        Instance = this;
    }
    private void Start()
    {
        arrowIcon.SetActive(false);
        helpUI.SetActive(false);
        plateNeededUI.SetActive(false);
        hasReadyFood = false;
        cutsMax = 5;
        ResetCuts();
    }

    private void Update()
    {
        
    }

    public override void Interact(Player player)
    {
        // if player ahs cuttable item we put it on the counter if counter is empty
        // if player has a plate and counter has cut item
        GameObject playerItem = player.GetCurrentItemGO();
        if (playerItem != null && playerItem.TryGetComponent(out CuttableItem cuttableItem))
        {
            if (currentItemSO != null)
            {
                SoundManager.Instance.PlayErrorSound(transform.position);
                return;
            }
            arrowIcon.SetActive(false);
            SoundManager.Instance.PlayPickedUpSound(transform.position);
            player.PlayPickingAnimation();
            SetCurrentItem(player.GetCurrentItemSO(), player.GetCurrentItemGO());
            player.ClearCurrentItem();
            helpUI.SetActive(true);
            return;
        }

        if (player.GetCurrentItemSO() == plateSO && hasReadyFood)
        {
            Destroy(player.GetCurrentItemGO());
            player.ClearCurrentItem();
            
            GiveOutputToPlayer(currentItemSO, player);
            
            Destroy(currentItemGO);
            ClearCurrentItem();
            
            player.PlayPickingAnimation();
            SoundManager.Instance.PlayPickedUpSound(transform.position);
            
            ResetCuts();
            hasReadyFood = false;
            return;
        }
        
        SoundManager.Instance.PlayErrorSound(transform.position);
    }

    private void GiveOutputToPlayer(KitchenItemSO inputSO, Player player)
    {
        if (inputSO == tomatoCutSO)
        {
            GameObject spawnedOutput = Instantiate(tomatoCompleteSO.GetVisualPrefab(), topPoint.transform.position, Quaternion.identity);
            player.SetCurrentItem(tomatoCompleteSO, spawnedOutput);
        }

        if (inputSO == cheeseCutSO)
        {
            GameObject spawnedOutput = Instantiate(cheeseCompleteSO.GetVisualPrefab(), topPoint.transform.position, Quaternion.identity);
            player.SetCurrentItem(cheeseCompleteSO, spawnedOutput);
        }

        if (inputSO == lettuceCutSO)
        {
            GameObject spawnedOutput = Instantiate(lettuceCompleteSO.GetVisualPrefab(), topPoint.transform.position, Quaternion.identity);
            player.SetCurrentItem(lettuceCompleteSO, spawnedOutput);
        }
    }

    public override void InteractAlt(Player player)
    {
        if (player.IsHoldingItem())
        {
            SoundManager.Instance.PlayErrorSound(transform.position);
            return;
        }

        if (currentItemSO == null)
        {
            SoundManager.Instance.PlayErrorSound(transform.position);
            return;
        }
        if (currentItemGO.TryGetComponent(out CuttableItem cuttableItem))
        {
            currentCuts++;
            SoundManager.Instance.PlayCuttingSound(transform.position);
            progressBarUI.Show();
            knifeAnimator.SetTrigger(IS_CUTTING);
            progressBarUI.SetProgress((float)currentCuts / cutsMax);

            if (currentCuts >= cutsMax)
            {
                helpUI.SetActive(false);
                plateNeededUI.SetActive(true);
                Destroy(currentItemGO);
                ClearCurrentItem();
                GameObject spawnedOutput = Instantiate(cuttableItem.GetOutputItemSO().GetVisualPrefab(), topPoint.transform.position, Quaternion.identity);
                SetCurrentItem(cuttableItem.GetOutputItemSO(), spawnedOutput);
                ResetCuts();
                progressBarUI.Hide();
                hasReadyFood = true;
                
            }
            
        }
        else
        {
            SoundManager.Instance.PlayErrorSound(transform.position);
        }
    }
    
    private void ResetCuts()
    {
        currentCuts = 0;
    }

    public override void Select()
    {
        
        base.Select();
        if (hasReadyFood && Player.Instance.GetCurrentItemSO() != plateSO)
        {
            plateNeededUI.SetActive(true);
        }
    }

    public override void DeSelect()
    {
        base.DeSelect();
        helpUI.SetActive(false);
        plateNeededUI.SetActive(false);
    }

    public void ShowIcon()
    {
        arrowIcon.SetActive(true);
    }
    
}
