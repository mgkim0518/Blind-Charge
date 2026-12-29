using Mirror;
using UnityEngine;

public class PlayerHealth : NetworkBehaviour
{
    [SyncVar]
    public int Health;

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
        if (Health < 0)
        {
            Health = 0;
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

    private void OnGUI()
    {
        if (!isLocalPlayer) return;

        GUI.Label(new Rect(20, Screen.height - 60, 300, 40), $"HP: {Health}");

        // 시험용: 공격이 되면 지운다
        if (GUI.Button(new Rect(20, Screen.height - 160, 150, 40), "피해 15"))
            CmdTestDamage();

        if (GUI.Button(new Rect(20, Screen.height - 110, 150, 40), "회복 시험"))
            CmdTestHeal();
    }

    // 시험용: 공격이 되면 지운다
    [Command]
    void CmdTestDamage() => TakeDamage(15);

    [Command]
    void CmdTestHeal() => Heal(MaxHealth / 2);
}
