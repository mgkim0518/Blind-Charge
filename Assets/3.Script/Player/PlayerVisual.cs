using Mirror;
using UnityEngine;
using UnityEngine.Rendering;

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
        lastPosition = transform.position;
    }

    // 1인칭이라 내 모델은 그림자만 남긴다
    public override void OnStartLocalPlayer()
    {
        foreach (var r in animator.GetComponentsInChildren<Renderer>())
            r.enabled = false;
    }

    void Update()
    {
        Vector3 velocity = (transform.position - lastPosition) / Time.deltaTime;
        lastPosition = transform.position;

        Vector3 local = transform.InverseTransformDirection(velocity);
        animator.SetFloat(MoveX, local.x, 0.1f, Time.deltaTime);
        animator.SetFloat(MoveY, local.z, 0.1f, Time.deltaTime);
    }

    public void PlayAttack(int index)
    {
        // 해시, 섞이는 시간, 레이어 번호(UpperBody), 시작 지점
        animator.CrossFadeInFixedTime(Attacks[index], 0.1f, 1, 0f);
    }
}