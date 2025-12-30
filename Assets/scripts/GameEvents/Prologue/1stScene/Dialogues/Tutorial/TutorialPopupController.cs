using UnityEngine;
using System.Collections;

public class TutorialPopupController : MonoBehaviour
{
    [SerializeField] private TutorialPopupView view;
    [SerializeField] private TutorialMessageData[] steps;

    [Header("Timing")]
    [SerializeField] private float delayBeforeShow = 1f;

    private int currentIndex;
    private Coroutine tutorialRoutine;

    private void Awake()
    {
        view.Hide();
    }

    public void StartTutorial()
    {
        if (tutorialRoutine != null)
            StopCoroutine(tutorialRoutine);

        tutorialRoutine = StartCoroutine(StartTutorialRoutine());
    }

    private IEnumerator StartTutorialRoutine()
    {
        yield return new WaitForSeconds(delayBeforeShow);

        if (steps == null || steps.Length == 0)
        {
            Debug.LogError("[Tutorial] No steps assigned");
            yield break;
        }

        currentIndex = 0;
        ShowStep();
    }

    private void ShowStep()
    {
        var step = steps[currentIndex];

        view.Show(
            step.messageText,
            step.buttonText,
            step.illustration,
            OnButtonPressed
        );
    }

    private void OnButtonPressed()
    {
        currentIndex++;

        if (currentIndex >= steps.Length)
        {
            view.Hide();
            return;
        }

        ShowStep();
    }
}
