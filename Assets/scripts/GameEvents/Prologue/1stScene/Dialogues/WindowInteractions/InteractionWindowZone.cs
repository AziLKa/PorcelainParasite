using UnityEngine;
using UnityEngine.Events;

public class InteractionZone : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private KeyCode interactionKey = KeyCode.Y;
    [SerializeField] private UnityEvent onInteract;

    [Header("UI Hint")]
    [SerializeField] private GameObject interactionHint;

    private bool playerInside;

    private void Awake()
    {
        if (interactionHint != null)
            interactionHint.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = true;

        if (interactionHint != null)
            interactionHint.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = false;

        if (interactionHint != null)
            interactionHint.SetActive(false);
    }

    private void Update()
    {
        if (!playerInside)
            return;

        if (Input.GetKeyDown(interactionKey))
        {
            onInteract.Invoke();
        }
    }
}
