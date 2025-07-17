using Steamworks;
using Steamworks.Data;
using UnityEngine;
using UnityEngine.UI;

namespace BorisMultiplayer.InUnity
{
    public class InviteFriendButton : MonoBehaviour
    {
        private Button _button;
        private Text _text;

        private bool _tryingToInvite;

        private void Awake()
        {
            _text = GetComponent<Text>();
            _text.text = "Create Lobby";

            _button = GetComponent<Button>();

            SteamMatchmaking.OnLobbyEntered += OnLobbyEntered;

            Plugin.Log(nameof(InviteFriendButton) + " is initialized");
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(OnClick);
            if (SteamLobby.IsCreated)
            {
                _text.text = "Invite Friend";
            }
            else
            {
                if (_tryingToInvite)
                {
                    WaitForLobbyCreation();
                }
            }
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnClick);
        }

        private void OnClick()
        {
            if (SteamLobby.IsCreated)
            {
                InviteFriend();
            }
            else
            {
                SetMPUIEnabled(false);

                SteamLobby.Create(Game.MaxLobbyMembers);
                if (SteamLobby.IsCreated)
                {
                    InviteFriend();
                    SetMPUIEnabled(true);
                }
                else
                {
                    WaitForLobbyCreation();
                }
            }
        }

        private void WaitForLobbyCreation()
        {
            _tryingToInvite = true;

            StartCoroutine(Utils.WaitForWithView(_button, _text, () => SteamLobby.IsBeingCreated,
            () =>
            {
                _text.text = "Invite Friend";
                _tryingToInvite = false;
            }));
        }

        private void InviteFriend()
        {
            Plugin.Logger.LogInfo("OpenGameInviteOverlay: " + SteamLobby.Lobby.Id);
            SteamFriends.OpenGameInviteOverlay(SteamLobby.Lobby.Id);
        }

        private void SetMPUIEnabled(bool value)
        {
            Plugin.OwnerView.enabled = value;
            Plugin.MembersView.enabled = value;
            Plugin.LeaveLobbyButton.enabled = value;
        }

        private void OnLobbyEntered(Lobby lobby)
        {
            _text.text = "Invite Friend";
        }
    }
}
