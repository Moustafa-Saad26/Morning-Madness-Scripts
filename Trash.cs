using UnityEngine;

public class Trash : KitchenFurniture
{

   
    public override void Interact(Player player)
    {
        if (!player.IsHoldingItem())
        {
            SoundManager.Instance.PlayErrorSound(transform.position);
            return;
        }
        player.PlayPickingAnimation();
        SoundManager.Instance.PlayPickedUpSound(transform.position);
        GameObject obj = player.GetCurrentItemGO();
        player.SetCurrentItem(null, null);
        Destroy(obj);
    }
}
