using Steamworks;
using UnityEngine;
using UnityEngine.UI;

namespace BorisMultiplayer.InUnity
{
    public class MembersView : MonoBehaviour
    {
        private Text _text;

        private void Awake()
        {
            GameLobby.OnLobbyLastMemberLeft += Reset;

            _text = GetComponent<Text>();
            Reset();
        }

        private void OnEnable()
        {
            GameLobby.MemberEntered += UpdateMembers;
            GameLobby.MemberDisconnected += UpdateMembers;
        }

        private void OnDisable()
        {
            GameLobby.MemberEntered -= UpdateMembers;
            GameLobby.MemberDisconnected -= UpdateMembers;
        }

        private void Reset()
        {
            _text.text = "...";
        }

        private void UpdateMembers(LobbyChatUpdate_t args)
        {
            Debug.Log("Updating members names");

            _text.text = string.Empty;

            for (int i = 0; i < SteamMatchmaking.GetNumLobbyMembers(GameLobby.LobbyID); i++)
            {
                CSteamID memberID = SteamMatchmaking.GetLobbyMemberByIndex(GameLobby.LobbyID, i);
                _text.text += SteamFriends.GetFriendPersonaName(memberID) + ", ";
            }
        }
    }
}
