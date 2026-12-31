using UnityEngine;
using Mirror;
using System.Collections;

public class PlayerAttack : NetworkBehaviour
{
    PlayerInputReader reader;
    PlayerHealth health;
    PlayerVisual visual;
    PlayerMatch match;

    private void Awake()
    {
        reader = GetComponent<PlayerInputReader>();
        health = GetComponent<PlayerHealth>();
        visual = GetComponent<PlayerVisual>();
        match = GetComponent<PlayerMatch>();
    }

    #region Client

    public override void OnStartLocalPlayer()
    {
        reader.OnAttack += AttackOrder;
    }

    public void OnDestroy()
    {
        reader.OnAttack -= AttackOrder;
    }

    private void AttackOrder()
    {
        Attack();
    }

    #endregion

    #region Server

    private float lastAttack;

    [Command]
    private void Attack()
    {
        if (!CanAttack()) return;
        lastAttack = Time.time;
        ShowAttack(Random.Range(0, 2));
        StartCoroutine(AtkAction_co());
    }

    [Server]
    private bool CanAttack()
    {
        if (!match.isCanAct) return false;

        if (Time.time - lastAttack >= GameBalance.Instance.atkInterval)
        {
            return true;
        }

        return false;
    }

    private IEnumerator AtkAction_co()
    {
        yield return new WaitForSeconds(GameBalance.Instance.hitTime);
        if (!match.isCanAct) yield break;

        PlayerHealth target = FindTarget();
        if (target == null) yield break;

        target.TakeDamage(GameBalance.Instance.BaseDamage);
        HitConfirm();
    }

    [ClientRpc]
    private void ShowAttack(int index)
    {
        visual.PlayAttack(index);
    }

    [Server]
    private PlayerHealth FindTarget()
    {
        Vector3 origin = transform.position;
        //플레이어가 범위 안에 있는지
        Collider[] hits = Physics.OverlapSphere(origin, GameBalance.Instance.atkRange,
            LayerMask.GetMask("Player"));

        foreach (Collider col in hits)
        {
            PlayerHealth target = col.GetComponentInParent<PlayerHealth>();
            if (target == null || target == health) continue;
            if (target.Health <= 0) continue;

            //공격 각도 내에 있는지 검사
            Vector3 dir = target.transform.position - origin;
            dir.y = 0f;
            if (Vector3.Angle(transform.forward, dir) > GameBalance.Instance.atkAngle) continue;
            //플레이어가 벽에 가리지 않았는지
            if (Physics.Linecast(origin, target.transform.position, LayerMask.GetMask("Wall"))) continue;

            return target;
        }
        return null;
    }

    [TargetRpc]
    private void HitConfirm()
    {
        Debug.Log("명중"); //타격 연출로 교체
    }

    #endregion
}
