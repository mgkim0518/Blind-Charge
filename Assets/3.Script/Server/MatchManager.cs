using UnityEngine;
using System.Collections.Generic;
using Mirror;

public enum MatchState
{
    Waiting,
    Ongoing,
    Ended
}

public class MatchManager : NetworkBehaviour
{
    private const int PlayersPerMatch = 2;

    private List<PlayerHealth> players = new List<PlayerHealth>();
    [SyncVar]
    private MatchState matchState = MatchState.Waiting;

    [Server]
    public void JoinMatch(PlayerHealth player)
    {
        if (matchState != MatchState.Waiting) return;

        players.Add(player);

        if (players.Count.Equals(PlayersPerMatch)) StartMatch(); 
    }

    public bool IsOngoing() => matchState == MatchState.Ongoing;

    [Server]
    private void StartMatch()
    {
        matchState = MatchState.Ongoing;
    }

    private void OnGUI() //UI 붙이기 전 임시 코드
    {
        GUI.Label(new Rect(Screen.width / 2f - 50, 20, 200, 40), $"상태: {matchState}");
    }
}
