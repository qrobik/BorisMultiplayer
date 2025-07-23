using Steamworks;
using Steamworks.Data;
using UnityEngine;
using UnityEngine.UI;

namespace BorisMultiplayer.InUnity
{
    public class LeaveLobbyButton : MonoBehaviour
    {
        private Button _button;

        private void Awake()
        {
            GetComponent<Text>().text = "Leave";

            _button = GetComponent<Button>();

            SteamMatchmaking.OnLobbyEntered += OnLobbyEntered;
            SteamLobby.LobbyLeave += Disable;

            Disable();
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(LeaveLobby);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(LeaveLobby);
        }

        private void LeaveLobby()
        {
            Plugin.Log(nameof(LeaveLobbyButton) + " clicked");
            SteamLobby.Lobby.Leave();
        }

        private void OnLobbyEntered(Lobby lobby)
        {
            Enable();
        }

        private void Enable()
        {
            gameObject.SetActive(true);
        }

        private void Disable()
        {
            gameObject.SetActive(false);
        }
    }
}
