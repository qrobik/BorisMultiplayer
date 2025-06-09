using Steamworks;
using UnityEngine;
using UnityEngine.UI;

namespace BorisMultiplayer.InUnity
{
    public class InviteFriendButton : MonoBehaviour
    {
        private Button _button;

        private bool _triedToCreateLobby;

        private void Awake()
        {
            GetComponent<Text>().text = "Invite Friend";

            _button = GetComponent<Button>();
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(OnClick);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnClick);
        }

        private void OnClick()
        {
            if (GameLobby.LobbyID.IsValid())
            {
                InviteFriend();
            }
            else
            {
                GameLobby.Create();
                if (GameLobby.LobbyID.IsValid())
                {
                    InviteFriend();
                }
                else
                {
                    Plugin.Logger.LogWarning("Cannot invite friend");
                }
            }
        }

        private void InviteFriend()
        {
            SteamFriends.ActivateGameOverlayInviteDialog(GameLobby.LobbyID);
        }
    }
}
