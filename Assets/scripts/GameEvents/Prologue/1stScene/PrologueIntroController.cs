using UnityEngine;
using System.Collections;
using DialogueEditor;

public class PrologueIntroController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ScreenFade screenFade;
    [SerializeField] private NPCConversation wakeUpConversation;
    [SerializeField] private PrologueWindowEventController windowEventController;

    [Header("Timings")]
    [SerializeField] private float delayBeforeDialogue = 1.5f;

    private bool wakeUpDialogueStarted = false;

    private void OnEnable()
    {
        ConversationManager.OnConversationEnded += OnConversationEnded;
    }

    private void OnDisable()
    {
        ConversationManager.OnConversationEnded -= OnConversationEnded;
    }

    private void Start()
    {
        StartCoroutine(IntroSequence());
    }

    private IEnumerator IntroSequence()
    {
        yield return screenFade.FadeIn();
        yield return new WaitForSeconds(delayBeforeDialogue);
        yield return null;

        wakeUpDialogueStarted = true;
        ConversationManager.Instance.StartConversation(wakeUpConversation);
    }

    private void OnConversationEnded()
    {
        if (!wakeUpDialogueStarted)
            return;

        wakeUpDialogueStarted = false;

        if (windowEventController != null)
            windowEventController.StartWindowSequence();
    }
}