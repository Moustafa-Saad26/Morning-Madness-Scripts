using UnityEngine;

public class KitchenItem : MonoBehaviour
{
    [SerializeField] protected KitchenItemSO kitchenItemSO;
    
    public KitchenItemSO GetKitchenItemSO()
    {
        return kitchenItemSO;
    }
    
}
