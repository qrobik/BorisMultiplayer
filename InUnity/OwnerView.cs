using Steamworks;
using Steamworks.Data;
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
            _text.text = SteamLobby.Lobby.Owner.Name;

            SteamMatchmaking.OnLobbyEntered += OnLobbyEntered;
        }

        private void OnEnable()
        {
            SteamMatchmaking.OnLobbyDataChanged += OnLobbyDataChanged;

            _text.text = SteamLobby.Lobby.Owner.Name;
        }

        private void OnDisable()
        {
            SteamMatchmaking.OnLobbyDataChanged -= OnLobbyDataChanged;
        }

        private void OnLobbyEntered(Lobby lobby)
        {
            Plugin.Logger.LogInfo("Current user entered lobby... changing name of the owner");

            _text.text = lobby.Owner.Name;
        }

        private void OnLobbyDataChanged(Lobby lobby)
        {
            Plugin.Logger.LogInfo("Lobby data changed... changing name of the owner");

            _text.text = lobby.Owner.Name;
        }
    }
}