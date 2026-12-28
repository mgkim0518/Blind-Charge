using Mirror;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerVisual : NetworkBehaviour
{
    static readonly int MoveX = Animator.StringToHash("MoveX");
    static readonly int MoveY = Animator.StringToHash("MoveY");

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
}