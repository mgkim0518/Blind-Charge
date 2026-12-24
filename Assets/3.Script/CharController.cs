using Mirror;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class CharController : NetworkBehaviour
{
    CharacterController controller;
    InputAction move;

    void Awake() => controller = GetComponent<CharacterController>();

    public override void OnStartLocalPlayer()
    {
        // true: 꺼져 있는 카메라도 찾음
        GetComponentInChildren<Camera>(true).gameObject.SetActive(true);
        move = InputSystem.actions.FindAction("Player/Move", throwIfNotFound: true);
    }

    void Update()
    {
        if (!isLocalPlayer) return;

        Vector2 input = move.ReadValue<Vector2>();
        Vector3 dir = transform.right * input.x + transform.forward * input.y;
        controller.SimpleMove(dir * GameBalance.Instance.walkSpeed);
    }
}
