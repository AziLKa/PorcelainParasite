using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SpawnPoint : MonoBehaviour
{
    private Transform SpawnOutLocation;
    public string SceneToLoad;



    void Start()
    {
        SpawnOutLocation = this.gameObject.transform.GetChild(0);
    }

    private void OggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(other.gameObject);
            SpawnManager.SharedInstance.SetSpawn(SpawnOutLocation.position);
            SceneManager.LoadScene(SceneToLoad);
        }
    }
}
