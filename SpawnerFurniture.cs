using UnityEngine;
using System.Collections.Generic;
public class SpawnerFurniture : KitchenFurniture
{
    
    [SerializeField] private List<KitchenItem> items = new List<KitchenItem>();

    private enum Type
    {
        PanContainer,
        PotContainer,
        PlateContainer,
        CupContainer
    }
    
    [SerializeField] private Type type;
    public override void Interact(Player player)
    {
        if (player.IsHoldingItem())
        {
            SoundManager.Instance.PlayErrorSound(transform.position);
            return;
        }

        if (items.Count != 0)
        {
            // Pan randomPan = pans[Random.Range(0, pans.Count)];
            KitchenItem item = items[items.Count-1];
            player.SetCurrentItem(item.GetKitchenItemSO(), item.gameObject);
            items.Remove(item);
            SoundManager.Instance.PlayPickedUpSound(transform.position);
            player.PlayPickingAnimation();
            if (type == Type.CupContainer)
            {
                Sink.Instance.ShowIcon();
                return;
            }

            if (type == Type.PanContainer || type == Type.PotContainer)
            {
                Stove.Instance.ShowIcon();
                return;
            }

            if (type == Type.PlateContainer)
            {
                
            }
        }
    }

}
