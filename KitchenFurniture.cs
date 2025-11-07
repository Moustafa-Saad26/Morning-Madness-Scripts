using UnityEngine;

public class KitchenFurniture : MonoBehaviour
{
    private Animator animator;
    private const string IS_SELECTED = "isSelected";

    protected bool isSelected;
    
    protected virtual void Awake()
    {
        animator = GetComponent<Animator>();
    }

    
    public virtual void Select()
    { 
        if (isSelected) return;
        isSelected = true;
        animator.SetBool(IS_SELECTED, true);
    }
    
    public virtual void DeSelect()
    {
        if (isSelected)
        {
            isSelected = false;
            animator.SetBool(IS_SELECTED, false);
        }
    }

    public virtual void Interact(Player player)
    {
        SoundManager.Instance.PlayErrorSound(transform.position);
        Debug.Log("Interacting with Kitchen Furniture");
    }

    public virtual void InteractAlt(Player player)
    {
        SoundManager.Instance.PlayErrorSound(transform.position);
        Debug.Log("Interacting with Kitchen Furniture Alternate");
    }
}
