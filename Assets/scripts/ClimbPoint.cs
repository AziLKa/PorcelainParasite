using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClimbPointScript : MonoBehaviour
{
    public Transform climbTarget; // Точка, куда игрок "забирается"

    private void OnDrawGizmos()
    {
        // Отображаем точку для наглядности в редакторе
        Gizmos.color = Color.green;
        if (climbTarget != null)
            Gizmos.DrawSphere(climbTarget.position, 0.2f);
    }
}
