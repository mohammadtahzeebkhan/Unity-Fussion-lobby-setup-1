using Fusion;
using Fusion.Sockets;
using System.Collections.Generic;
using UnityEngine;

public class FusionLobbyManager : MonoBehaviour, INetworkRunnerCallbacks
{   public LobbyUI lobbyUI;
    public NetworkRunner runner;
    private const string ROOM_NAME = "MyLobbyRoom";
    async void Start()
    {
        Debug.Log("[INIT] Creating NetworkRunner");

        runner = gameObject.AddComponent<NetworkRunner>();
        runner.ProvideInput = true;

        // 1️⃣ Join Lobby (room discovery only)
        Debug.Log("[LOBBY] Joining Session Lobby...");
        await runner.JoinSessionLobby(SessionLobby.Shared);
        Debug.Log("[LOBBY] Joined Session Lobby");

        // 2️⃣ Auto join SAME room (IMPORTANT)
        Debug.Log("[ROOM] Auto joining room: " + ROOM_NAME);

        await runner.StartGame(new StartGameArgs
        {
            GameMode = GameMode.Shared,
            SessionName = ROOM_NAME,
            SceneManager = gameObject.AddComponent<NetworkSceneManagerDefault>()
        });

        Debug.Log("[ROOM] StartGame called");
    }

    // ================= PLAYER COUNT =================
    public int GetPlayerCount()
    {
        int count = runner != null && runner.SessionInfo != null
            ? runner.SessionInfo.PlayerCount
            : 0;

        Debug.Log("[COUNT] Players in room: " + count);
        return count;
    }

    // ================= CALLBACKS =================

 public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
{
    Debug.Log($"[JOIN] Player joined | Count={runner.SessionInfo.PlayerCount}");
    lobbyUI?.UpdatePlayerCountUI();
}


public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
{
    Debug.Log($"[LEAVE] Player left | Count={runner.SessionInfo.PlayerCount}");
    lobbyUI?.UpdatePlayerCountUI();
}

    public void OnConnectedToServer(NetworkRunner runner)
    {
        Debug.Log("[NETWORK] Connected to Photon server");
    }

    public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason)
    {
        Debug.LogError("[NETWORK] Disconnected | Reason=" + reason);
    }

    public void OnConnectRequest(
        NetworkRunner runner,
        NetworkRunnerCallbackArgs.ConnectRequest request,
        byte[] token)
    {
        Debug.Log("[NETWORK] Connect request accepted");
        request.Accept();
    }

    public void OnConnectFailed(
        NetworkRunner runner,
        NetAddress remoteAddress,
        NetConnectFailedReason reason)
    {
        Debug.LogError("[NETWORK] Connect FAILED | " + reason);
    }

    public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
    {
        Debug.LogWarning("[NETWORK] Runner shutdown | Reason=" + shutdownReason);
    }

    public void OnSessionListUpdated(
        NetworkRunner runner,
        List<SessionInfo> sessionList)
    {
        Debug.Log("[LOBBY] Session list updated | Rooms=" + sessionList.Count);
    }

    public void OnSceneLoadStart(NetworkRunner runner)
    {
        Debug.Log("[SCENE] Load START");
    }

    public void OnSceneLoadDone(NetworkRunner runner)
    {
        Debug.Log("[SCENE] Load DONE");
    }

    public void OnInput(NetworkRunner runner, NetworkInput input) { }
    public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
    public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }

    public void OnReliableDataReceived(
        NetworkRunner runner,
        PlayerRef player,
        ReliableKey key,
        System.ArraySegment<byte> data) { }

    public void OnReliableDataProgress(
        NetworkRunner runner,
        PlayerRef player,
        ReliableKey key,
        float progress) { }

    public void OnObjectEnterAOI(
        NetworkRunner runner,
        NetworkObject obj,
        PlayerRef player) { }

    public void OnObjectExitAOI(
        NetworkRunner runner,
        NetworkObject obj,
        PlayerRef player) { }

    public void OnCustomAuthenticationResponse(
        NetworkRunner runner,
        Dictionary<string, object> data) { }

    public void OnHostMigration(
        NetworkRunner runner,
        HostMigrationToken hostMigrationToken)
    {
        Debug.LogWarning("[HOST] Host migration triggered");
    }
}