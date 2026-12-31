using Mirror;
using System;
using UnityEngine;

public class PlayerHealth : NetworkBehaviour
{
    [SyncVar]
    public int Health;
    public Action OnDeath;

    private int MaxHealth;

    private void Awake()
    {
        MaxHealth = GameBalance.Instance.MaxHealth;
    }

    public override void OnStartServer()
    {
        Health = MaxHealth;
    }

    [Server]
    public void TakeDamage(int dmg)
    {
        if (Health <= 0) return;

        Health -= dmg;
        if (Health <= 0)
        {
            Health = 0;
            OnDeath?.Invoke();
        }
    }

    public void Heal(int healVal)
    {
        if (Health >= MaxHealth) return;

        Health += healVal;
        if (Health >= MaxHealth)
        {
            Health = MaxHealth;
        }
    }

    private void OnGUI() //UI 붙이기 전 임시 코드
    {
        if (!isLocalPlayer) return;

        GUI.Label(new Rect(20, Screen.height - 60, 300, 40), $"HP: {Health}");
    }
}
