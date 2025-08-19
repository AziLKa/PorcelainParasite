using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AIFollow : MonoBehaviour
{
    public NavMeshAgent ai;
    public Transform player;
    Vector3 dest;
    // public Animator aiAnim;

    void Update()
    {
        dest = player.position;
        ai.destination = dest;
        if (ai.remainingDistance <= ai.stoppingDistance)
        {
            //aiAnim.ResetTrigger("jog");
            //aiAnim.SetTrigger("idle");
        }
        else
        {
            //aiAnim.ResetTrigger("idle");
            //aiAnim.SetTrigger("jog");
        }
    }
}
