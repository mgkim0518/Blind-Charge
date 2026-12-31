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
    PlayerMatch match;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        reader = GetComponent<PlayerInputReader>();
        match = GetComponent<PlayerMatch>();
    }
    void CalcMove(MoveMsg message)
    {
        transform.rotation = Quaternion.Euler(0f, message.lookDir, 0f);
        Vector2 value = Vector2.ClampMagnitude(message.moveInput, 1f);
        Vector3 dir = transform.right * value.x + transform.forward * value.y;
        controller.Move(dir * GameBalance.Instance.WalkSpeed * Time.fixedDeltaTime);
    }
    private void FixedUpdate()
    {
        if (isLocalPlayer)
        {
            prevPos = transform.position;
            msgNum++;
            MoveMsg message = new MoveMsg(msgNum, reader.Move, yaw);
            MoveCommand(message);
            if (!isServer)
            {
                CalcMove(message);
                records.Add(new MoveRecord(message, transform.position));
            }
        }

        if (isServer)
        {
            MoveOrder();
            ManageQueue();
        }
    }

    #region Client

    Transform cam, model;
    int msgNum;
    float yaw;
    float pitch;
    List<MoveRecord> records = new List<MoveRecord>();
    Vector3 prevPos, camOffset, modelOffset;

    public class MoveRecord
    {
        public MoveMsg sent;
        public Vector3 predictedPos;

        public MoveRecord(MoveMsg message, Vector3 position)
        {
            sent = message;
            predictedPos = position;
        }
    }

    public override void OnStartLocalPlayer()
    {
        prevPos = transform.position;
        cam = GetComponentInChildren<Camera>(true).transform;
        model = GetComponentInChildren<Animator>().transform;

        camOffset = cam.localPosition;
        modelOffset = model.localPosition;
        cam.gameObject.SetActive(true);
        yaw = transform.eulerAngles.y;
        if (!isServer)
        {
            GetComponent<NetworkTransformUnreliable>().enabled = false;
        }
    }

    void Update()
    {
        if (!isLocalPlayer) return;
        Look();
    }

    void Look()
    {
        Vector2 delta = reader.Look * GameBalance.Instance.MouseSensitivity;
        yaw += delta.x;
        yaw = Mathf.Repeat(yaw, 360f);
        pitch = Mathf.Clamp(pitch - delta.y, -80f, 80f);
    }

    private void LateUpdate()
    {
        if (!isLocalPlayer) return;

        float progress = (Time.time - Time.fixedTime) / Time.fixedDeltaTime;
        Vector3 bodyPos = prevPos + (transform.position - prevPos) * progress;

        cam.position = bodyPos + camOffset;
        cam.rotation = Quaternion.Euler(pitch, yaw, 0f);

        model.position = bodyPos + modelOffset;
        model.rotation = Quaternion.Euler(0f, yaw, 0f);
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
            if (!match.isCanAct)
            {
                msg.moveInput = Vector2.zero;
            }
            CalcMove(msg);
            lastComputed = msg.msgNum;
            SetToServerPos(lastComputed, transform.position);
        }
    }

    [Server]
    void ManageQueue()
    {
        while (inputMessages.Count >= 10)
        {
            inputMessages.Dequeue();
        }
    }

    [TargetRpc]
    void SetToServerPos(int num, Vector3 pos)
    {
        if (isServer) return;
        records.RemoveAll(r => r.sent.msgNum < num);
        if (records.Count <= 0 || records[0].sent.msgNum != num) return;

        float diff = Vector3.Distance(pos, records[0].predictedPos);
        records.RemoveAt(0);
        if (diff <= GameBalance.Instance.AllowedPosDiff) return;

        Debug.Log("서버와의 거리 차이: " + diff);
        transform.position = pos;
        Physics.SyncTransforms();
        foreach (MoveRecord r in records)
        {
            CalcMove(r.sent);
            r.predictedPos = transform.position;
        }
    }    
    #endregion
}
