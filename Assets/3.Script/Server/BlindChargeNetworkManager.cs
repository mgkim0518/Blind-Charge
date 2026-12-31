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

        PlayerHealth player = conn.identity.GetComponent<PlayerHealth>();

        match.JoinMatch(player);
    }

    public override void OnServerDisconnect(NetworkConnectionToClient conn)
    {
        base.OnServerDisconnect(conn);
    }
}
