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

    private List<PlayerMatch> players = new List<PlayerMatch>();
    [SyncVar(hook = nameof(OnMatchStateChanged))]
    private MatchState matchState = MatchState.Waiting;
    private bool isJudging;
    private MatchResult myResult = MatchResult.None;

    public override void OnStartServer()
    {
        ResetMatch();
    }


    [Server]
    public void JoinMatch(PlayerMatch player)
    {
        if (matchState != MatchState.Waiting) return;

        players.Add(player);
        player.match = this;
        player.PlayerHealth.OnDeath += HandlePlayerDeath;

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
            PlayerMatch winner = null;

            foreach (PlayerMatch player in players)
            {
                if (player.PlayerHealth.Health != 0)
                {
                    winner = player;
                }
            }

            EndMatch(winner);
        }

        isJudging = false;
    }

    [Server]
    private void EndMatch(PlayerMatch winner)
    {
        matchState = MatchState.Ended;
        MatchResult result = MatchResult.None;

        foreach (PlayerMatch player in players)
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

    [Client]
    private void OnMatchStateChanged(MatchState oldstate, MatchState newState)
    {
        if (NetworkClient.localPlayer == null) return;
        PlayerInputReader reader = NetworkClient.localPlayer.GetComponent<PlayerInputReader>();
        reader.SetBlocked(newState != MatchState.Ongoing);
    }

    public void HandlePlayerLeave(PlayerMatch player)
    {
        if (!players.Remove(player)) return;
        player.PlayerHealth.OnDeath -= HandlePlayerDeath;
        if (players.Count > 0 && IsOngoing())
        {
            EndMatch(players[0]);
        }

        if (players.Count <= 0)
        {
            ResetMatch();
        }
    }

    public void ResetMatch()
    {
        players.Clear();
        isJudging = false;
        matchState = MatchState.Waiting;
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
