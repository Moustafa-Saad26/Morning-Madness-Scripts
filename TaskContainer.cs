using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TaskContainer : MonoBehaviour
{
    [SerializeField] private GameObject taskItemGO;

    private List<TaskItem> uiTaskItems;

    [SerializeField] private float timeBetweenEachItem = 1.5f;
    

    
    private void Start()
    {
        uiTaskItems = new List<TaskItem>();
        GameManager.Instance.OnRecipesGenerated += GameManager_OnRecipesGenerated;
        FinishCabinet.OnAddedRemovedRecipe += FinishCabinetOnAddedRemovedRecipe;
        
    }

    private void FinishCabinetOnAddedRemovedRecipe(object sender, FinishCabinet.OnAddedRemovedRecipeEventArgs e)
    {
        UpdateVisual();
    }


    private void GameManager_OnRecipesGenerated(object sender, EventArgs e)
    {
        StartCoroutine(GenerateUIForRecipes(timeBetweenEachItem));
    }

    private System.Collections.IEnumerator GenerateUIForRecipes(float timeBetweenEachItem)
    {
        foreach (KitchenItemSO item in GameManager.Instance.GetGeneratedRecipes())
        {
            yield return new WaitForSeconds(timeBetweenEachItem);
            GameObject element = Instantiate(taskItemGO, transform);
            element.GetComponent<TaskItem>().SetKitchenItemSO(item);
            element.GetComponent<TaskItem>().SetText(item.GetDescription());
            uiTaskItems.Add(element.GetComponent<TaskItem>());
        }
    }

    private void UpdateVisual()
    {
        foreach (TaskItem item in uiTaskItems)
        {
            if (GameManager.Instance.GetPlayerMadeRecipes().Contains(item.GetKitchenItemSO()))
            {
                item.showCheckImage();
                SoundManager.Instance.PlaySuccessDeliver();
            }
            else
            {
                item.hideCheckImage();
            }
        }
    }
    
    private void OnDestroy()
    {
        GameManager.Instance.OnRecipesGenerated -= GameManager_OnRecipesGenerated;
        FinishCabinet.OnAddedRemovedRecipe -= FinishCabinetOnAddedRemovedRecipe;
    }
}
