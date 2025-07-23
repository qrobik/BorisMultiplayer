using Steamworks;
using Steamworks.Data;
using UnityEngine;
using UnityEngine.UI;

namespace BorisMultiplayer.InUnity
{
    public class MembersView : MonoBehaviour
    {
        private Text _text;

        private void Awake()
        {
            SteamLobby.LobbyLeave += Reset;

            _text = GetComponent<Text>();
            Reset();

            SteamMatchmaking.OnLobbyEntered += OnLobbyEntered;
        }

        private void OnEnable()
        {
            SteamMatchmaking.OnLobbyMemberJoined += OnLobbyMember;
            SteamMatchmaking.OnLobbyMemberDisconnected += OnLobbyMember;
            UpdateMembers(SteamLobby.Lobby);
        }

        private void OnDisable()
        {
            SteamMatchmaking.OnLobbyMemberJoined -= OnLobbyMember;
            SteamMatchmaking.OnLobbyMemberDisconnected -= OnLobbyMember;
        }

        private void Reset()
        {
            _text.text = "...";
        }

        private void OnLobbyMember(Lobby lobby, Friend friend)
        {
            UpdateMembers(lobby);
        }

        private void UpdateMembers(Lobby lobby)
        {
            Plugin.Log("Updating the names of members");

            _text.text = string.Empty;

            foreach (var item in lobby.Members)
            {
                _text.text += item.Name + ", ";
            }

            if (_text.text.Length == 0)
            {
                _text.text = "...";
            }
            else
            {
                _text.text = _text.text.Remove(_text.text.Length - 2);
            }
        }

        private void OnLobbyEntered(Lobby lobby)
        {
            UpdateMembers(SteamLobby.Lobby);
        }
    }
}
