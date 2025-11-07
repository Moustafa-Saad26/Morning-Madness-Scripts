using UnityEngine;
using UnityEngine.UI;

public class ProgressBarUI : MonoBehaviour
{
    
    [SerializeField] private Image progressBarImage;
    private void Start()
    {
        Hide();
        progressBarImage.fillAmount = 0;
    }
    
    public void SetProgress(float progressNormalized)
    {
        progressBarImage.fillAmount = progressNormalized;
    }

    public void Show()
    {
        foreach (Transform child in transform)
        {
            gameObject.SetActive(true);
        }
    }

    public void Hide()
    {
        foreach (Transform child in transform)
        {
            gameObject.SetActive(false);
        }
    }
}
