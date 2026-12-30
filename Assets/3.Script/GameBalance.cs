using UnityEngine;

[CreateAssetMenu(fileName = "GameBalance", menuName = "Scriptable Objects/GameBalance")]
public class GameBalance : ScriptableObject
{
    static GameBalance instance;
    public static GameBalance Instance =>
        instance ? instance : instance = Resources.Load<GameBalance>("GameBalance");

    [Header("이동")]
    public float WalkSpeed = 5f;
    public float AllowedPosDiff = 0.02f; 

    [Header("시야")]
    public float MouseSensitivity = 0.1f;

    [Header("공격")]
    public int BaseDamage = 15;
    public float atkRange = 2.5f;
    public float atkAngle = 45f;
    public float atkInterval = 0.8f;
    public float hitTime = 0.3f;

    public float ChargeSpeed = 12f;
    public float ChargeWindup = 0.5f;
    public int ChargeBaseDamage = 20;

    [Header("체력")]
    public int MaxHealth = 100;
}
