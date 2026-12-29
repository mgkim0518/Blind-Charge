using Mirror;
using System.Collections.Generic;
using UnityEngine;

public struct MoveMsg
{
    public int msgNum;
    public Vector2 moveInput;
    public float lookDir;

    public MoveMsg(int num, Vector2 dirVal, float yaw)
    {
        msgNum = num;
        moveInput = dirVal;
        lookDir = yaw;
    }
}

[RequireComponent(typeof(CharacterController), typeof(PlayerInputReader))]
public class CharController : NetworkBehaviour
{
    CharacterController controller;
    PlayerInputReader reader;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        reader = GetComponent<PlayerInputReader>();
    }
    void CalcMove(MoveMsg message)
    {
        transform.rotation = Quaternion.Euler(0f, message.lookDir, 0f);
        Vector2 value = Vector2.ClampMagnitude(message.moveInput, 1f);
        Vector3 dir = transform.right * value.x + transform.forward * value.y;
        controller.Move(dir * GameBalance.Instance.walkSpeed * Time.fixedDeltaTime);
    }
    private void FixedUpdate()
    {
        if (isLocalPlayer)
        {
            msgNum++;
            MoveMsg message = new MoveMsg(msgNum, reader.Move, yaw);
            MoveCommand(message);
        }

        if (isServer)
        {
            MoveOrder();
            ManageQueue();
        }
    }

    #region Client

    Transform cam;
    int msgNum;
    float yaw;
    float pitch;

    public override void OnStartLocalPlayer()
    {
        cam = GetComponentInChildren<Camera>(true).transform;
        cam.gameObject.SetActive(true);
        yaw = transform.eulerAngles.y;
    }

    void Update()
    {
        if (!isLocalPlayer) return;
        Look();
    }

    void Look()
    {
        Vector2 delta = reader.Look * GameBalance.Instance.mouseSensitivity;
        yaw += delta.x;
        yaw = Mathf.Repeat(yaw, 360f);
        pitch = Mathf.Clamp(pitch - delta.y, -80f, 80f);
    }

    private void LateUpdate()
    {if (isLocalPlayer)
        {
            cam.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }
    }

    #endregion
    #region Server

    Queue<MoveMsg> inputMessages = new Queue<MoveMsg>();
    int lastComputed;

    [Command]
    void MoveCommand(MoveMsg msg)
    {
        inputMessages.Enqueue(msg);
    }

    [Server]
    void MoveOrder()
    {
        if (inputMessages.Count > 0)
        {
            MoveMsg msg = inputMessages.Dequeue();
            CalcMove(msg);
            lastComputed = msg.msgNum;
        }
    }

    void ManageQueue()
    {
        while (inputMessages.Count >= 10)
        {
            inputMessages.Dequeue();
        }
    }
    #endregion
}
