using UnityEngine;
using System.Collections;
using DialogueEditor;

public class PrologueWindowEventController : MonoBehaviour
{
    [Header("Dialogues")]
    [SerializeField] private NPCConversation firstReactionMonologue;
    [SerializeField] private NPCConversation mishaMonologue;

    [Header("Audio")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip windowHitSound;
    [SerializeField] private AudioSource sfxSource_2;
    [SerializeField] private AudioClip windowHitSound_2;


    [Header("Timings")]
    [SerializeField] private float delayAfterWakeUp = 2f;
    [SerializeField] private float delayBetweenHits = 4f;

    [Header("Tutorial")]
    [SerializeField] private TutorialPopupController tutorialPopup;

    private int stage = 0;

    [Header("WindowAfterTutorial")]
    [SerializeField] private GameObject windowInteractionZone;


    private enum WindowSequenceState
    {
        None,
        FirstMonologue,
        SecondMonologue,
        Finished
    }

    private WindowSequenceState state = WindowSequenceState.None;

    private void OnEnable()
    {
        ConversationManager.OnConversationEnded += OnConversationEnded;
    }

    private void OnDisable()
    {
        ConversationManager.OnConversationEnded -= OnConversationEnded;
    }

    public void StartWindowSequence()
    {
        StartCoroutine(WindowSequenceRoutine());
    }

    private IEnumerator WindowSequenceRoutine()
    {
        yield return new WaitForSeconds(delayAfterWakeUp);

        PlayHit();
        yield return new WaitForSeconds(0.4f);

        state = WindowSequenceState.FirstMonologue;
        ConversationManager.Instance.StartConversation(firstReactionMonologue);
    }

    private void OnConversationEnded()
    {
        switch (state)
        {
            case WindowSequenceState.FirstMonologue:
                StartCoroutine(SecondHitRoutine());
                break;

            case WindowSequenceState.SecondMonologue:
            state = WindowSequenceState.Finished;

            if (tutorialPopup != null)
            {
                tutorialPopup.StartTutorial();
            }

            if (windowInteractionZone != null)
            {
                windowInteractionZone.SetActive(true);
            }

            break;
        }
    }

    private IEnumerator SecondHitRoutine()
    {
        yield return new WaitForSeconds(delayBetweenHits);

        PlayHit();
        yield return new WaitForSeconds(0.4f);

        state = WindowSequenceState.SecondMonologue;
        ConversationManager.Instance.StartConversation(mishaMonologue);
    }

    private void PlayHit()
    {
        sfxSource.PlayOneShot(windowHitSound);
    }
    private void PlayHit2()
    {
        sfxSource_2.PlayOneShot(windowHitSound_2);
    }
}
