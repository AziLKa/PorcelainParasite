using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ScreenFade : MonoBehaviour
{
    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeDuration = 2f;

    private void Awake()
    {
        if (fadeImage == null)
        {
            Debug.LogError("[ScreenFade] FadeImage не назначен!");
            enabled = false;
            return;
        }

        // Гарантируем старт с чёрного экрана
        Color c = fadeImage.color;
        c.a = 1f;
        fadeImage.color = c;

        gameObject.SetActive(true);
    }

    public IEnumerator FadeIn()
    {
        float t = 0f;
        Color color = fadeImage.color;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            color.a = Mathf.Lerp(1f, 0f, t / fadeDuration);
            fadeImage.color = color;
            yield return null;
        }

        color.a = 0f;
        fadeImage.color = color;

        // ❌ НЕ ВЫКЛЮЧАЕМ CANVAS
    }

    public void ForceBlack()
    {
        gameObject.SetActive(true);
        Color c = fadeImage.color;
        c.a = 1f;
        fadeImage.color = c;
    }
}
