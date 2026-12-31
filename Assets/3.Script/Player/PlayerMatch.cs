using UnityEngine;
using Mirror;

public class PlayerMatch : NetworkBehaviour
{
    public PlayerHealth PlayerHealth;

    public MatchManager match;

    private void Awake()
    {
        PlayerHealth = GetComponent<PlayerHealth>();
    }

    public bool isCanAct => match != null && match.IsOngoing() && PlayerHealth.Health > 0;
}
