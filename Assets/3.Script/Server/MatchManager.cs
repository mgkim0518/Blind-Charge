using UnityEngine;
using System.Collections.Generic;
using Mirror;

public enum MatchState
{
    Waiting,
    Ongoing,
    Ended
}

public enum MatchResult
{
    None,
    Win,
    Lose, 
    Draw
}

public class MatchManager : NetworkBehaviour
{
    private const int PlayersPerMatch = 2;

    private List<PlayerHealth> players = new List<PlayerHealth>();
    [SyncVar]
    private MatchState matchState = MatchState.Waiting;
    private bool isJudging;
    private MatchResult myResult = MatchResult.None;

    [Server]
    public void JoinMatch(PlayerHealth player)
    {
        if (matchState != MatchState.Waiting) return;

        players.Add(player);
        player.OnDeath += HandlePlayerDeath;

        if (players.Count.Equals(PlayersPerMatch)) StartMatch(); 
    }

    public bool IsOngoing() => matchState == MatchState.Ongoing;

    [Server]
    private void StartMatch()
    {
        matchState = MatchState.Ongoing;
    }

    private void LateUpdate()
    {
        Judging();
    }

    private void HandlePlayerDeath()
    {
        isJudging = true;
    }

    [ServerCallback]
    private void Judging()
    {
        if (!isJudging) return;

        if (IsOngoing())
        {
            PlayerHealth winner = null;

            foreach (PlayerHealth player in players)
            {
                if (player.Health != 0)
                {
                    winner = player;
                }
            }

            EndMatch(winner);
        }

        isJudging = false;
    }

    [Server]
    private void EndMatch(PlayerHealth winner)
    {
        matchState = MatchState.Ended;
        MatchResult result = MatchResult.None;

        foreach (PlayerHealth player in players)
        {
            if (winner == null)
            {
                result = MatchResult.Draw;
            }
            else if (winner == player)
            {
                result = MatchResult.Win;
            }
            else
            {
                result = MatchResult.Lose;
            }

            ShowResult(player.connectionToClient, result);
        }
    }

    [TargetRpc]
    private void ShowResult(NetworkConnectionToClient target, MatchResult result)
    {
        myResult = result;
    }

    private void OnGUI() //UI 붙이기 전 임시 코드
    {
        GUI.Label(new Rect(Screen.width / 2f - 50, 20, 200, 40), $"상태: {matchState}");

        if (myResult != MatchResult.None)
        {
            GUI.Label(new Rect(Screen.width / 2f - 50, 50, 200, 40), $"결과: {myResult}");
        }
    }
}
