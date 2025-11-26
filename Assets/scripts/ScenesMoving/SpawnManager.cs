using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace SpawnManagerScript
{
    public class SpawnManager : MonoBehaviour
    {
        public static SpawnManager SharedInstance { get; private set; }

        [SerializeField] public string targetObjectName; // Название точки назначения
        [SerializeField] private string persistentTag = "Persistent";
        private bool useCustomSpawn = false;
        private GameObject currentPlayer;
        private Vector3 spawnLocation;

        private void Awake()
        {
            if (SharedInstance == null)
            {
                SharedInstance = this;
                DontDestroyOnLoad(gameObject);
                GameObject[] persistentObjects = GameObject.FindGameObjectsWithTag(persistentTag);
                foreach (GameObject obj in persistentObjects)
                {
                    DontDestroyOnLoad(obj);
                }

                // Найдём игрока один раз при старте
                currentPlayer = GameObject.FindGameObjectWithTag("Player");

                // Подписываемся на событие загрузки сцены
                SceneManager.sceneLoaded += OnSceneLoaded;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void SetSpawn(Vector3 position)
        {
            spawnLocation = position;
            useCustomSpawn = true;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            int level = scene.buildIndex;

            Transform spawnTarget = GameObject.Find(targetObjectName)?.transform;

            if (spawnTarget == null)
            {
                Debug.LogError($"Не найдена точка назначения с именем '{targetObjectName}' в сцене {scene.name}");
                return;
            }

            if (currentPlayer == null)
            {
                Debug.LogError("Игрок не найден! Невозможно выполнить телепортацию");
                return;
            }

            // Перемещаем игрока к указанной точке
            currentPlayer.transform.position = spawnTarget.position;
            currentPlayer.transform.rotation = spawnTarget.rotation;

            GameObject companion = GameObject.FindWithTag("Companion");
            if (companion != null)
            {
                var agent = companion.GetComponent<UnityEngine.AI.NavMeshAgent>();
                if (agent != null)
                {
                    // Телепортируем напрямую через Warp
                    agent.Warp(currentPlayer.transform.position);
                    companion.transform.rotation = currentPlayer.transform.rotation;
                }
            }
            else
            {
                Debug.LogWarning("Компаньон с тегом 'Companion' не найден!");
            }

            // 🔧 New Code: Cancel any active dog command on scene load
            DogController dogController = FindObjectOfType<DogController>();
            if (dogController != null)
            {
                dogController.cancelCommand = true;
            }
        }
    }
}
