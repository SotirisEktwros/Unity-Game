using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private PlayerInput playerInput;
    private PlayerInput.OnFootActions onFoot;
    private PlayerMotor motor;
    private PlayerLook Look;
    // Start is called before the first frame update
    void Awake()
    {
        playerInput=new PlayerInput();
        onFoot = playerInput.OnFoot;
        motor = GetComponent<PlayerMotor>();
        onFoot.Jump.performed += ctx => motor.Jump();
        Look= GetComponent<PlayerLook>();

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //move motor with motoractrion
        motor.ProcessMove(onFoot.Movement.ReadValue<Vector2>());

    }
    void LateUpdate()
    {
        Look.ProcessLook(onFoot.Look.ReadValue<Vector2>());
    }
    private void OnEnable()
    {
        onFoot.Enable();
    }
    private void OnDisable()
    {
        onFoot.Disable();
    }
}
