using System;
using Mirror;
using UnityEngine;

public class PlayerInputReader : NetworkBehaviour
{
    MinotaurInput input;

    public Vector2 Move => input?.MinotaurAction.Move.ReadValue<Vector2>() ?? Vector2.zero;
    public Vector2 Look => input?.MinotaurAction.Look.ReadValue<Vector2>() ?? Vector2.zero;
    public event Action OnAttack;
    public event Action OnCharge;

    public override void OnStartLocalPlayer()
    {
        input = new MinotaurInput();
        input.MinotaurAction.Attack.performed += _ => OnAttack?.Invoke();
        input.MinotaurAction.Charge.performed += _ => OnCharge?.Invoke();
        input.MinotaurAction.Enable();
    }

    // 결과 화면 등에서 입력을 막는 유일한 통로
    public void SetBlocked(bool blocked)
    {
        if (input == null) return;
        if (blocked) input.MinotaurAction.Disable();
        else input.MinotaurAction.Enable();
    }

    void OnDestroy()
    {
        input?.MinotaurAction.Disable();
        input?.Dispose();
    }
}
