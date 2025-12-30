using System.Collections;
using System.Collections.Generic;
using Inventory.Model;
using Inventory.UI;
using UnityEngine;

public class Item : MonoBehaviour
{
    [field: SerializeField] public ItemSO InventoryItemSlots { get; private set; }
    [field: SerializeField] public int Quantity { get; set; } = 1;
    [field: SerializeField] private AudioSource audioSourse;
    [field: SerializeField] private float duration = 0.3f;

    [Header("UI Hint")]
    [SerializeField] private GameObject interactionHint;

    private void Start()
    {
        if (interactionHint != null)
            interactionHint.SetActive(false); // по умолчанию скрыт
    }

    public void ShowHint(bool value)
    {
        if (interactionHint != null)
            interactionHint.SetActive(value);
    }

    internal void DestroyItem()
    {
        GetComponent<Collider>().enabled = false;
        StartCoroutine(AnimateItemPickup());
    }

    private IEnumerator AnimateItemPickup()
    {
        audioSourse.Play();
        Vector3 startScale = transform.localScale;
        Vector3 endScale = Vector3.zero;
        float currentTime = 0;
        while (currentTime < duration)
        {
            currentTime += Time.deltaTime;
            transform.localScale = Vector3.Lerp(startScale, endScale, currentTime / duration);
            yield return null;
        }
        Destroy(gameObject);
    }
}
