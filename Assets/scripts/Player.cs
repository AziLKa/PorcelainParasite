using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Movement
{
    public class Player : MonoBehaviour
    {
        [SerializeField] private float speed; // for inspector
        [SerializeField] private float rotationSpeed; //Скорость поворота
        [SerializeField] private float customGravity = -40f; //Гравитация
        private ClimbPointScript nearbyClimbPoint;
        [SerializeField] private LayerMask groundLayer; //Слой земли
        [SerializeField] private float groundCheckDistance = 0.2f; //Расстояние до земли
        [SerializeField] private float fallAcceleration = 30f; //Ускорение падения
        [SerializeField] private float maxFallSpeed = 50f;     //Ограничение максимальной скорости падения
        private float currentFallSpeed = 0f;



        private Rigidbody rb;
        private bool isClimbing = false;
        private bool isGrounded;

        private void Start()
        {
            rb = GetComponent<Rigidbody>();
        }
        
        private void FixedUpdate()
        {
            if (!isGrounded && !isClimbing) // только в воздухе
            {
                currentFallSpeed += fallAcceleration * Time.fixedDeltaTime;
                currentFallSpeed = Mathf.Min(currentFallSpeed, maxFallSpeed); // ограничим максимум

                rb.velocity += Vector3.down * currentFallSpeed * Time.fixedDeltaTime;
            }
            else
            {
                currentFallSpeed = 0f; // сбрасываем при приземлении
            }
        }

        private void Update()
        {
            if (isClimbing)
                return;

            isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundLayer);
            Vector3 moveInput = new Vector3(-Input.GetAxis("Vertical"), 0, Input.GetAxis("Horizontal"));

            if (moveInput.magnitude > 0.1f)
            {
                Quaternion rotation = Quaternion.LookRotation(moveInput);
                rotation.x = 0;
                rotation.z = 0;
                transform.rotation = Quaternion.Lerp(transform.rotation, rotation, rotationSpeed * Time.deltaTime);
            }

            rb.velocity = moveInput.normalized * speed;

            // 👉 Лазание по пробелу
            if (Input.GetKeyDown(KeyCode.Space) && nearbyClimbPoint != null)
            {
                StartCoroutine(ClimbToPoint(nearbyClimbPoint.climbTarget.position));
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            ClimbPointScript climbPoint = other.GetComponent<ClimbPointScript>();
            if (climbPoint != null)
            {
                nearbyClimbPoint = climbPoint;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponent<ClimbPointScript>() == nearbyClimbPoint)
            {
                nearbyClimbPoint = null;
            }
        }

        private IEnumerator ClimbToPoint(Vector3 targetPos)
        {
            isClimbing = true;
            rb.velocity = Vector3.zero;
            rb.isKinematic = true; // временно отключим физику

            float duration = 0.3f;
            float elapsed = 0f;
            Vector3 start = transform.position;

            while (elapsed < duration)
            {
                transform.position = Vector3.Lerp(start, targetPos, elapsed / duration);
                elapsed += Time.deltaTime;
                yield return null;
            }

            transform.position = targetPos;
            rb.isKinematic = false;
            isClimbing = false;
        }
    }
}
