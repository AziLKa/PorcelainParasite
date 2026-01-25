using UnityEngine;
using DialogueEditor;

public class DialogueSwitchOnInteract : MonoBehaviour
{
    [Header("Dialogues")]
    [SerializeField] private NPCConversation firstConversation;
    [SerializeField] private NPCConversation repeatConversation;

    private bool firstPlayed = false;

    public void Interact()
    {
        if (!firstPlayed)
        {
            firstPlayed = true;

            if (firstConversation != null)
                ConversationManager.Instance.StartConversation(firstConversation);

            return;
        }

        if (repeatConversation != null)
            ConversationManager.Instance.StartConversation(repeatConversation);
    }
}
