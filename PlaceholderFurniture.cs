using UnityEngine;

public class PlaceholderFurniture : KitchenFurniture
{
    [SerializeField] protected GameObject topPoint;
    
    
    protected KitchenItemSO currentItemSO;
    protected GameObject currentItemGO;
    
    private void Start()
    {
        currentItemSO = null;
        currentItemGO = null;
    }
    
    protected void SetCurrentItem(KitchenItemSO itemSO, GameObject itemGO)
    {
        currentItemSO = itemSO;
        currentItemGO = itemGO;
        if (currentItemGO == null) return;
        currentItemGO.transform.SetParent(topPoint.transform);
        currentItemGO.transform.localPosition = Vector3.zero;
    }

    protected void ClearCurrentItem()
    {
        currentItemSO = null;
        currentItemGO = null;
    }

    protected System.Collections.IEnumerator Wait(float time)
    {
        yield return new WaitForSeconds(time);
    }

    public KitchenItemSO GetCurrentItemSO()
    {
        return currentItemSO;
    }
}
