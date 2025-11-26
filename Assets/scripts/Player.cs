using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Movement
{
    public class Player : MonoBehaviour
    {
        [SerializeField] private float speed; // for inspector
        [SerializeField] private float rotationSpeed; //Скорость поворота
        private ClimbPointScript nearbyClimbPoint;
        [SerializeField] private LayerMask groundLayer; //Слой земли
        [SerializeField] private float groundCheckDistance = 0.2f; //Расстояние до земли
        [SerializeField] private GameObject UIInventoryPanel; // Ссылка на Canvas в инспекторе




        private Rigidbody rb;
        private bool isClimbing = false;
        private bool isGrounded;

        private void Awake()
        {
            // Сохраняем объект игрока между сценами
            DontDestroyOnLoad(gameObject);
            rb = GetComponent<Rigidbody>();
        }

        private void Start()
        {
            rb = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            // Проверка на землю (можно оставить в Update, но для стабильности лучше тут тоже)
            isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundLayer);

            // Берём ввод
            Vector3 moveInput = new Vector3(-Input.GetAxis("Vertical"), 0, Input.GetAxis("Horizontal"));
            Vector3 moveDir = moveInput.normalized;

            // Если есть движение
            if (moveDir != Vector3.zero)
            {
                // Поворот через MoveRotation
                Quaternion targetRotation = Quaternion.LookRotation(moveDir, Vector3.up);
                rb.MoveRotation(Quaternion.Lerp(
                    rb.rotation,
                    targetRotation,
                    rotationSpeed * Time.fixedDeltaTime
                ));

                // Движение через MovePosition
                Vector3 targetPosition = rb.position + moveDir * speed * Time.fixedDeltaTime;
                rb.MovePosition(targetPosition);
            }
        }

        private void Update()
        {
            if (isClimbing) return;

            // 👉 Лазание по пробелу
            if (Input.GetKeyDown(KeyCode.Space) && nearbyClimbPoint != null)
            {
                StartCoroutine(ClimbToPoint(nearbyClimbPoint.climbTarget.position));
            }



            if (Input.GetKeyDown(KeyCode.Backspace))
            {
                Application.Quit(); // Завершает приложение в рантайме
                Debug.Log("Игра закрыта");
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