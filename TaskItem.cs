using TMPro;
using UnityEngine;

public class TaskItem : KitchenItem
{
    
    
    [SerializeField] private GameObject checkImage;
    [SerializeField] private TextMeshProUGUI text;

    private void Start()
    {
        
    }
    public void SetKitchenItemSO(KitchenItemSO item)
    {
        kitchenItemSO = item;
    }

    public void showCheckImage()
    {
        checkImage.SetActive(true);
    }
    
    public void hideCheckImage()
    {
        checkImage.SetActive(false);
    }

    public void SetText(string text)
    {
        this.text.text = text;
    }
}
