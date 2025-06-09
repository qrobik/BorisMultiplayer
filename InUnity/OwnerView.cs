using Steamworks;
using UnityEngine;
using UnityEngine.UI;

namespace BorisMultiplayer.InUnity
{
    public class OwnerView : MonoBehaviour
    {
        private Text _text;

        private void Awake()
        {
            _text = GetComponent<Text>();
            Reset();
        }

        private void OnEnable()
        {
            GameLobby.LobbyDataUpdated += OnLobbyDataUpdated;
        }

        private void OnDisable()
        {
            GameLobby.LobbyDataUpdated += OnLobbyDataUpdated;
        }

        private void Reset()
        {
            _text.text = SteamFriends.GetFriendPersonaName(GameLobby.OwnerID);
        }

        private void OnLobbyDataUpdated(LobbyDataUpdate_t args)
        {
            Plugin.Logger.LogInfo("LobbyDataChanged - ownerView");
            _text.text = SteamFriends.GetFriendPersonaName(GameLobby.OwnerID);
        }
    }
}