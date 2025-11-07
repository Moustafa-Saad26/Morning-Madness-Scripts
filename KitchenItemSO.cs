using UnityEngine;

[CreateAssetMenu]
public class KitchenItemSO : ScriptableObject
{
    [SerializeField] private string description;
    public Sprite Icon;
    [SerializeField] private GameObject visualPrefab;

    
    public GameObject GetVisualPrefab()
    {
        return visualPrefab;
    }
    
    public string GetDescription()
    {
        return description;
    }
}
