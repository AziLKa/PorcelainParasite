using UnityEngine;
using UnityEngine.UI;
using Cinemachine;
using System.Collections;

public class CinemachineScreenFade : MonoBehaviour
{
    [Header("Fade Settings")]
    [SerializeField] private Image fadeImage;   // ← появляется в инспекторе
    [SerializeField] private float fadeDuration = 0.5f;

    private CinemachineBrain brain;

    private void Awake()
    {
        brain = GetComponent<CinemachineBrain>();
        brain.m_CameraActivatedEvent.AddListener(OnCameraActivated);
    }

    private void OnCameraActivated(ICinemachineCamera fromCam, ICinemachineCamera toCam)
    {
        StartCoroutine(FadeRoutine());
    }

    private IEnumerator FadeRoutine()
    {
        // Fade Out
        for (float t = 0f; t < fadeDuration; t += Time.deltaTime)
        {
            float a = t / fadeDuration;
            fadeImage.color = new Color(0, 0, 0, a);
            yield return null;
        }

        // Fade In
        for (float t = 0f; t < fadeDuration; t += Time.deltaTime)
        {
            float a = 1f - (t / fadeDuration);
            fadeImage.color = new Color(0, 0, 0, a);
            yield return null;
        }

        fadeImage.color = Color.clear;
    }
}
