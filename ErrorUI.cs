using UnityEngine;

public class ErrorUI : MonoBehaviour
{
    
    private const string ERROR = "error";
    
    private Animator animator;
    
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void ShowError()
    {
        animator.ResetTrigger(ERROR);
        animator.SetTrigger(ERROR);
        
    }
    
    
}
