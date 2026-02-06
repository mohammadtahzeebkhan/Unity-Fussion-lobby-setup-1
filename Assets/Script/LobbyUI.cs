using TMPro;
using UnityEngine;

public class LobbyUI : MonoBehaviour
{
    public TMP_Text playerCountText;
    public FusionLobbyManager lobbyManager;

    public void UpdatePlayerCountUI()
    {
        if (lobbyManager == null) return;

        int count = lobbyManager.GetPlayerCount();
        playerCountText.text = $"Players Joined: {count}";
    }
}
