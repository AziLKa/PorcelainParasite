using UnityEngine;
using TMPro;
using DialogueEditor;
using System.Collections.Generic;

public class DialogueTypingAudioPlayer : MonoBehaviour
{
    [Header("TMP References")]
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private TMP_Text speakerNameText;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;

    [Header("Voice Profiles")]
    [SerializeField] private List<DialogueVoiceProfile> voiceProfiles;

    private DialogueVoiceProfile currentProfile;
    private int lastVisibleCharacter;
    private float lastSoundTime;
    private string lastDialogueText = "";

    #region Unity lifecycle

    private void OnEnable()
    {
        TMPro_EventManager.TEXT_CHANGED_EVENT.Add(OnTextChanged);

        ConversationManager.OnConversationStarted += OnConversationStarted;
        ConversationManager.OnConversationEnded += OnConversationEnded;
    }

    private void OnDisable()
    {
        TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(OnTextChanged);

        ConversationManager.OnConversationStarted -= OnConversationStarted;
        ConversationManager.OnConversationEnded -= OnConversationEnded;
    }

    #endregion

    #region Dialogue callbacks

    private void OnConversationStarted()
    {
        ResetState();
        //ResolveVoiceProfile();
    }

    private void OnConversationEnded()
    {
        ResetState();
    }

    #endregion

    #region TMP event

    private void OnTextChanged(Object changedObject)
    {
        if (!ConversationManager.Instance.IsConversationActive)
            return;

        if (changedObject != dialogueText)
            return;

        string text = dialogueText.text;
        if (string.IsNullOrEmpty(text))
            return;

        // ✅ ОБНАРУЖЕНИЕ НОВОЙ РЕПЛИКИ
        if (text != lastDialogueText)
        {
            lastDialogueText = text;
            lastVisibleCharacter = 0;
            lastSoundTime = 0f;
            currentProfile = null; // важно для нового говорящего
        }

        int visibleCount = dialogueText.maxVisibleCharacters;

        if (visibleCount <= lastVisibleCharacter)
            return;

        if (visibleCount - 1 < 0 || visibleCount - 1 >= text.Length)
            return;

        if (currentProfile == null)
        {
            ResolveVoiceProfile();
            if (currentProfile == null)
                return;
        }

        char c = text[visibleCount - 1];
        TryPlaySound(c);

        lastVisibleCharacter = visibleCount;
    }

    #endregion

    #region Logic

    private void ResolveVoiceProfile()
    {
        string speakerName = speakerNameText.text;

        currentProfile = voiceProfiles.Find(
            v => v.characterName == speakerName
        );
    }

    private void TryPlaySound(char character)
    {
        if (currentProfile == null)
            return;

        if (!char.IsLetterOrDigit(character))
            return;

        if (Time.time - lastSoundTime < currentProfile.minDelayBetweenSounds)
            return;

        AudioClip clip = currentProfile.typingSounds[
            Random.Range(0, currentProfile.typingSounds.Length)
        ];

        audioSource.pitch = Random.Range(
            currentProfile.minPitch,
            currentProfile.maxPitch
        );

        audioSource.PlayOneShot(clip);
        lastSoundTime = Time.time;
    }

    private void ResetState()
    {
        lastVisibleCharacter = 0;
        lastSoundTime = 0f;
        currentProfile = null;
        lastDialogueText = "";
    }

    #endregion
}
