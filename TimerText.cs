using System;
using TMPro;
using UnityEngine;

public class TimerText : MonoBehaviour
{
    private TextMeshProUGUI countDownText;
    [SerializeField] private float popScale = 1.4f;
    [SerializeField] private float popSpeed = 8f;
    [SerializeField] private float settleSpeed = 5f;

    private Vector3 originalScale;

    private void Start()
    {
        countDownText = GetComponent<TextMeshProUGUI>();
        originalScale = countDownText.transform.localScale;
    }
    
    private System.Collections.IEnumerator PopAnimation()
    {
        // Scale up fast
        Vector3 targetScale = originalScale * popScale;
        float t = 0;
        while (t < 1f)
        {
            t += Time.deltaTime * popSpeed;
            transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
            yield return null;
        }

        // Scale back smoothly
        t = 0;
        while (t < 1f)
        {
            t += Time.deltaTime * settleSpeed;
            transform.localScale = Vector3.Lerp(targetScale, originalScale, t);
            yield return null;
        }

        transform.localScale = originalScale;
    }
    
    public void SetCountdownValue(int value)
    {
        countDownText.text = value.ToString();
        StopAllCoroutines();
        StartCoroutine(PopAnimation());
    }
}
