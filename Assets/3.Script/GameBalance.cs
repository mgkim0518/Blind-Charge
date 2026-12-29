using UnityEngine;

[CreateAssetMenu(fileName = "GameBalance", menuName = "Scriptable Objects/GameBalance")]
public class GameBalance : ScriptableObject
{
    static GameBalance instance;
    public static GameBalance Instance =>
        instance ? instance : instance = Resources.Load<GameBalance>("GameBalance");

    [Header("이동")]
    public float walkSpeed = 5f;
    public float allowedPosDiff = 0.02f; 

    [Header("시야")]
    public float mouseSensitivity = 0.1f;

    [Header("돌격")]
    public float chargeSpeed = 12f;
    public float chargeWindup = 0.5f;

}
