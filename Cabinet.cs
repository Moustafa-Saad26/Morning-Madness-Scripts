using System;
using Unity.VisualScripting;
using UnityEngine;

public class Cabinet : PlaceholderFurniture
{

    
    public override void Interact(Player player)
    {
        if (player.GetCurrentItemSO() != null && currentItemSO == null) // if the player has an item and the cabinet is empty
        {
            // we put the item on the cabinet
            player.PlayPickingAnimation();
            SoundManager.Instance.PlayPickedUpSound(transform.position);
            SetCurrentItem(player.GetCurrentItemSO(), player.GetCurrentItemGO());
            StartCoroutine(Wait(0.1f));
            player.ClearCurrentItem();

        }
        
        else if(player.GetCurrentItemSO() == null && currentItemSO != null) // if the player has no item and the cabinet has an item
        {
           // we give the item to the player
           player.PlayPickingAnimation();
           SoundManager.Instance.PlayPickedUpSound(transform.position);

           player.SetCurrentItem(currentItemSO, currentItemGO);
           StartCoroutine(Wait(0.1f));
           ClearCurrentItem();
        }

        else if (player.GetCurrentItemSO() == null && currentItemSO == null)
        {
            SoundManager.Instance.PlayErrorSound(transform.position);
        }

        else if (currentItemSO != null && player.GetCurrentItemSO() != null)
        {
            SoundManager.Instance.PlayErrorSound(transform.position);
        }
    }

    
    
   
    
}
