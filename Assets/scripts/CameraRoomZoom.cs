using UnityEngine;
using Cinemachine;

public class CameraRoomZone : MonoBehaviour
{
    [Header("Room Virtual Camera")]
    public CinemachineVirtualCamera roomCamera;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // Активируем камеру комнаты
        roomCamera.Priority = 20;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // Отключаем камеру когда игрок покидает комнату
        roomCamera.Priority = 0;
    }
}
