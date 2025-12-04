using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartUp : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(startingGame());
    }

    IEnumerator startingGame()
    {
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene("DiplomaExe");
    }
}
