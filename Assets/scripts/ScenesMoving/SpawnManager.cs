using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager SharedInstance { get; private set; }
    public GameObject DefaultPlayer;
    private Transform DefaultPoint;
    private Vector3 spawnlocation;
    private bool SetPoint;



    public void SetSpawn(Vector3 x)
    {
        SetPoint = true;
        spawnlocation = x;
    }

    private void Awake()
    {
        if (SharedInstance == null)
        {
            SharedInstance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }



    private void OnLevelWasLoaded(int level)
    {
        print(spawnlocation);
        if (level > 1)
        {
            Transform temp = GameObject.Find("SpawnHere").transform;
            Instantiate(DefaultPlayer, temp.position, Quaternion.identity);
        }
        if (level == 1)
        {
            if (!SetPoint)
            {
                Debug.Log("No set location - Will Spawn at Default");
                spawnAtStart();
            }
            else
            {
                spawnAtSetLocation();
            }
        }
    }



    private void spawnAtSetLocation()
    {
        Debug.Log("Done spawning at set location");
        Instantiate(DefaultPlayer, spawnlocation, Quaternion.identity);
        SetPoint = false;
    }

    private void spawnAtStart()
    {
        DefaultPoint = GameObject.Find("DefaultPoint").transform;
        Instantiate(DefaultPlayer, DefaultPoint.position, DefaultPoint.rotation);
    }
}
