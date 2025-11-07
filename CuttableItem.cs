using UnityEngine;


public class CuttableItem : KitchenItem
{
    [SerializeField] private KitchenItemSO outputItemSO;
    
    public KitchenItemSO GetOutputItemSO()
    {
        return outputItemSO;
    }
    
}
