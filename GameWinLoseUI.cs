using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameWinLoseUI : MonoBehaviour
{
    [SerializeField] private Animator animator;
    private const string IS_FINISHED = "isFinished";
    [SerializeField] private Button backToMenuBtn;

    private void Start()
    {
        backToMenuBtn.onClick.AddListener(BackToMenuPressed);
    }
    
    public void Show()
    {
        animator.SetTrigger(IS_FINISHED);
    }

    private void BackToMenuPressed()
    {
        Loader.LoadScene(Loader.Scene.MainMenuScene);
    }
}
