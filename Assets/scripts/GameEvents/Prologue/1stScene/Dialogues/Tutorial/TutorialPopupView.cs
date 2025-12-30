using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TutorialPopupView : MonoBehaviour
{
    [Header("Roots")]
    [SerializeField] private GameObject popupRoot;

    [Header("UI")]
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private Button actionButton;
    [SerializeField] private Image illustrationImage;

    public void Show(
        string message,
        string buttonLabel,
        Sprite illustration,
        UnityEngine.Events.UnityAction callback
    )
    {
        messageText.text = message;
        actionButton.GetComponentInChildren<TMP_Text>().text = buttonLabel;

        actionButton.onClick.RemoveAllListeners();
        actionButton.onClick.AddListener(callback);

        // 🖼 Картинка
        if (illustration != null)
        {
            illustrationImage.sprite = illustration;
            illustrationImage.gameObject.SetActive(true);
        }
        else
        {
            illustrationImage.gameObject.SetActive(false);
        }

        popupRoot.SetActive(true);
    }

    public void Hide()
    {
        popupRoot.SetActive(false);
    }
}
