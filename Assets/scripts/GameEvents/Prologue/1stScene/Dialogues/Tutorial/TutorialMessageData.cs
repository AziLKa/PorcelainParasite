using UnityEngine;

[CreateAssetMenu(
    fileName = "TutorialMessageData",
    menuName = "Tutorial/Tutorial Message"
)]
public class TutorialMessageData : ScriptableObject
{
    [Header("Content")]
    [TextArea(3, 6)]
    public string messageText;

    public string buttonText;

    [Header("Visual")]
    public Sprite illustration;
}
