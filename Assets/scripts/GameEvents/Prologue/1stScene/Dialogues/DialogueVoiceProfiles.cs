using UnityEngine;

[CreateAssetMenu(
    fileName = "DialogueVoiceProfile",
    menuName = "Dialogue/Voice Profile"
)]
public class DialogueVoiceProfile : ScriptableObject
{
    [Header("Character")]
    public string characterName;

    [Header("Typing Sounds")]
    public AudioClip[] typingSounds;

    [Header("Pitch")]
    [Range(0.5f, 2f)] public float minPitch = 0.95f;
    [Range(0.5f, 2f)] public float maxPitch = 1.05f;

    [Header("Timing")]
    [Tooltip("Минимальная задержка между звуками (сек)")]
    public float minDelayBetweenSounds = 0.03f;
}