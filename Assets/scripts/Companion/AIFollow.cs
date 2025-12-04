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

    public void TeleportToPlayer()
    {
        if (player == null)
        {
            Debug.LogWarning("Игрок не назначен! Невозможно выполнить телепортацию.");
            return;
        } // Сбрасываем путь и останавливаем агента 
        ai.ResetPath(); ai.isStopped = true; // Перемещаем компаньона к игроку 
        transform.position = player.position;
        transform.rotation = player.rotation;
    }
}
