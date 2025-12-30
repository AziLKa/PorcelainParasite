using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")] // Это атрибут, который добавит подпись в инспекторе
    public float moveSpeed = 4f; // скорость передвижения, позже можно будет поменять
    public float gravity = -9.81f; // стандартная гравитация, но позже можно поменять
    public float jumpHeight = 1.5f; // высота прыжка
    private float verticalVelocity;
    [SerializeField] private GameObject UIInventoryPanel; // Ссылка на Canvas в инспекторе
    

    [Header("Input Actions")]
    [SerializeField] private InputActionAsset PlayerControls;
    private CharacterController controller;
    private InputAction moveAction;
    private InputAction sprintAction;
    private InputAction jumpAction;
    private Vector2 moveInput;
    private Vector2 lookInput;

    void Start()
    {
        Debug.Log("AudioListener.pause = " + AudioListener.pause);
        Debug.Log("Listener volume = " + AudioListener.volume);
    }

    void Awake()
    {
        // получаем контроллер через поиск на объекте
        controller = GetComponent<CharacterController>(); 
    
        // получаем экшен ввода через поиск в системе ввода
        moveAction = PlayerControls.FindActionMap("Player").FindAction("Move");
        sprintAction = PlayerControls.FindActionMap("Player").FindAction("Sprint");
        jumpAction = PlayerControls.FindActionMap("Player").FindAction("Jump");
    }

    // включаем экшен, чтобы система ввода начала отслеживать ввод игрока
    private void OnEnable()
        {
                moveAction.Enable();
                sprintAction.Enable();
                jumpAction.Enable();
        }
    

    void Update()
    {
        HandleMovement();
        HandleJump();
    }

    private void HandleJump()
    {
        // если контроллер на земле и была нажата кнопка прыжка
        if (controller.isGrounded && jumpAction.WasPerformedThisFrame())
        {
            // вычисляем вертикальную скорость прыжка
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    private void HandleMovement()
    {
        // читаем ввод передвижения
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
    
        // вычисляем направление движения
        Vector3 moveDirection = transform.forward * moveInput.y + transform.right * moveInput.x;
        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);
    
        // вычисляем вектор скорости 
        Vector3 move = moveDirection * moveSpeed;

        // считаем гравитацию
        CalculateGravity(); 
        // задаем вертикальную скорость
        move.y = verticalVelocity; 
        
        // перемещаем контроллер
        controller.Move(move * Time.deltaTime);
    }



    private void CalculateGravity()
    {
        // проверяем находится ли контроллер на земле
        if (controller.isGrounded) 
        {
            // ограничиваем вертикальную скорость на земле, если до этого падали
            if (verticalVelocity < 0) 
                verticalVelocity = -2f;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }
    }
}
