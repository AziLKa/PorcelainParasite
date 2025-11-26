using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using SpawnManagerScript;

public class SpawnPoint : MonoBehaviour
{
    private Transform SpawnOutLocation;
    public string SceneToLoad;
    [SerializeField] private string ScenetargetObjectName;
    



    void Start()
    {
        SpawnOutLocation = this.gameObject.transform.GetChild(0);
    }

    private void OnTriggerEnter(Collider other)
    {
        SpawnManager spawnManager = SpawnManager.SharedInstance;
        if (other.CompareTag("Player"))
        {
            // Изменяем переменную напрямую
            spawnManager.targetObjectName = ScenetargetObjectName;

            // Устанавливаем спавн и загружаем сцену
            spawnManager.SetSpawn(SpawnOutLocation.position);
            SceneManager.LoadScene(SceneToLoad);
            
        }
    }
}
