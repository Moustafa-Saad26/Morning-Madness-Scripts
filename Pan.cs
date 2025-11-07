using UnityEngine;

public class Pan : KitchenItem
{
    [SerializeField] private KitchenItemSO eggSO_Ref;
    [SerializeField] private GameObject topPoint;
    
    [SerializeField] private GameObject cookedEggGO;
    
    private KitchenItemSO currentItemSO;
    private GameObject currentItemGO;
    
    private bool isFull;
    
    
    private void Start()
    {
        isFull = false;
    }
    
    public bool IsFull()
    {
        return isFull;
    }
    
    public void SetCurrentItem(KitchenItemSO itemSO, GameObject itemGO)
    {
        currentItemSO = itemSO;
        currentItemGO = itemGO;
        if (currentItemGO == null) return;
        currentItemGO.transform.SetParent(topPoint.transform);
        currentItemGO.transform.localPosition = Vector3.zero;
        isFull = true;
    }

   
    
}
