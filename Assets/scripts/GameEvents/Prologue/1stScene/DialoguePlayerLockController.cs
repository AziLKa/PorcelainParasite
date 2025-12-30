using UnityEngine;
using DialogueEditor;

public class DialoguePlayerLockController : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;

    private void OnEnable()
    {
        ConversationManager.OnConversationStarted += OnDialogueStarted;
        ConversationManager.OnConversationEnded += OnDialogueEnded;
    }

    private void OnDisable()
    {
        ConversationManager.OnConversationStarted -= OnDialogueStarted;
        ConversationManager.OnConversationEnded -= OnDialogueEnded;
    }

    private void OnDialogueStarted()
    {
        if (playerController == null)
            return;

        playerController.enabled = false;
    }

    private void OnDialogueEnded()
    {
        if (playerController == null)
            return;

        playerController.enabled = true;
    }
}
