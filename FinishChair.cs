using UnityEngine;

public class FinishChair : KitchenFurniture
{
   [SerializeField] private GameObject finishUI;


   private void Start()
   {
      finishUI.SetActive(false);
   }
   public override void Interact(Player player)
   {
      GameManager.Instance.SetGameState(GameManager.GameState.Finished);
   }

   public override void Select()
   {
      base.Select();
      finishUI.SetActive(true);    
   }

   public override void DeSelect()
   {
      base.DeSelect();
      finishUI.SetActive(false);   
   }
}
