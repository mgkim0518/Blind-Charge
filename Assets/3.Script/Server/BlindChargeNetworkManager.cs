using Mirror;
using UnityEngine;

public class BlindChargeNetworkManager : NetworkManager
{
    private MatchManager match;

    public override void OnServerAddPlayer(NetworkConnectionToClient conn)
    {
        base.OnServerAddPlayer(conn);
        if (match == null)
        {
            match = FindAnyObjectByType<MatchManager>();
        }

        PlayerMatch player = conn.identity.GetComponent<PlayerMatch>();

        match.JoinMatch(player);
    }

    public override void OnServerDisconnect(NetworkConnectionToClient conn)
    {
        base.OnServerDisconnect(conn);
    }
}
