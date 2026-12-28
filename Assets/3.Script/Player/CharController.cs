using Mirror;
using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(PlayerInputReader))]
public class CharController : NetworkBehaviour
{
    CharacterController controller;
    PlayerInputReader reader;
    Transform cam;
    float pitch;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        reader = GetComponent<PlayerInputReader>();
    }
    public override void OnStartLocalPlayer()
    {
        cam = GetComponentInChildren<Camera>(true).transform;
        cam.gameObject.SetActive(true);
    }

    void Update()
    {
        if (!isLocalPlayer) return;
        Look();
        Move();
    }

    void Look()
    {
        Vector2 delta = reader.Look * GameBalance.Instance.mouseSensitivity;
        transform.Rotate(0f, delta.x, 0f);
        pitch = Mathf.Clamp(pitch - delta.y, -80f, 80f);
        cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void Move()
    {
        Vector2 value = reader.Move;
        Vector3 dir = transform.right * value.x + transform.forward * value.y;
        controller.SimpleMove(dir * GameBalance.Instance.walkSpeed);
    }
}
