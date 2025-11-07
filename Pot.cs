using System.Collections.Generic;
using UnityEngine;

public class Pot : KitchenItem
{
   [SerializeField] private KitchenItemSO eggSO_Ref;
   [SerializeField] private GameObject point1;
   [SerializeField] private GameObject point2;
   
   private bool point1IsFull;
   private bool point2IsFull;
   
   private List<KitchenItemSO> items;
   
   private KitchenItemSO currentItemSO;
   private GameObject currentItemGO;


   private void Start()
   {
      items = new List<KitchenItemSO>();
      point1IsFull = false;
      point2IsFull = false;
   }
   public bool IsFull()
   {
      return point1IsFull && point2IsFull;
   }

   public bool HasEggs()
   {
      return point1IsFull;
   }

   public int GetEggsCount()
   {
      if (point1IsFull && !point2IsFull)
      {
         return 1;
      }
      else
      {
         return 2;
      }
   }
   
   public void SetCurrentItem(KitchenItemSO itemSO, GameObject itemGO)
   {
      currentItemSO = itemSO;
      currentItemGO = itemGO;
      if (currentItemGO == null) return;
      if (!point1IsFull)
      {
         currentItemGO.transform.SetParent(point1.transform);
         currentItemGO.transform.localPosition = Vector3.zero;
         point1IsFull = true;
      }
      else if (!point2IsFull)
      {
         currentItemGO.transform.SetParent(point2.transform);
         currentItemGO.transform.localPosition = Vector3.zero;
         point2IsFull = true;
      }
   }

   
   
}
