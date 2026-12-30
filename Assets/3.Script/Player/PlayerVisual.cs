using Mirror;
using UnityEngine;
using UnityEngine.Rendering;

[DefaultExecutionOrder(1)]
public class PlayerVisual : NetworkBehaviour
{
    static readonly int MoveX = Animator.StringToHash("MoveX");
    static readonly int MoveY = Animator.StringToHash("MoveY");

    static readonly int[] Attacks =
{
    Animator.StringToHash("Attack1"),
    Animator.StringToHash("Attack2"),
};

    Animator animator;
    Vector3 lastPosition;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        lastPosition = animator.transform.position;
    }

    // 1인칭이라 내 모델은 도끼만 남긴다 (나중에 모델을 바꾼다면 1인칭 팔도 추가할 예정)
    public override void OnStartLocalPlayer()
    {
        foreach (var r in animator.GetComponentsInChildren<Renderer>())
            r.enabled = r.name == "mino_axe";
    }

    void LateUpdate()
    {
        Vector3 velocity = (animator.transform.position - lastPosition) / Time.deltaTime;
        lastPosition = animator.transform.position;

        Vector3 local = animator.transform.InverseTransformDirection(velocity);
        animator.SetFloat(MoveX, local.x, 0.1f, Time.deltaTime);
        animator.SetFloat(MoveY, local.z, 0.1f, Time.deltaTime);
    }

    public void PlayAttack(int index)
    {
        // 해시, 섞이는 시간, 레이어 번호(UpperBody), 시작 지점
        animator.CrossFadeInFixedTime(Attacks[index], 0.1f, 1, 0f);
    }
}