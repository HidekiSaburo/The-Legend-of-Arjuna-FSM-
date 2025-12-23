using System.Collections;
using UnityEngine;
using TMPro;

public class BuffUIManager : MonoBehaviour
{
    public static BuffUIManager instance; // Singleton agar mudah diakses
    public TextMeshProUGUI buffText;
    public CanvasGroup canvasGroup; // Untuk efek fade in/out

    private void Awake()
    {
        instance = this;
        buffText.gameObject.SetActive(false);
    }

    public void ShowBuff(string message, float duration)
    {
        StopAllCoroutines();
        StartCoroutine(ShowBuffCoroutine(message, duration));
    }

    private IEnumerator ShowBuffCoroutine(string message, float duration)
    {
        buffText.text = message;
        buffText.gameObject.SetActive(true);
        canvasGroup.alpha = 1; // Set opacity ke 1 (muncul)

        yield return new WaitForSeconds(duration - 1f); // Tunggu sebelum fade out

        // Fade out
        float fadeDuration = 1f;
        for (float t = 0; t < fadeDuration; t += Time.deltaTime)
        {
            canvasGroup.alpha = 1 - (t / fadeDuration);
            yield return null;
        }

        buffText.gameObject.SetActive(false);
    }
}
