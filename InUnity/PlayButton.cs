using Steamworks;
using UnityEngine;
using UnityEngine.UI;

namespace BorisMultiplayer.InUnity
{
    public class PlayButton : MonoBehaviour
    {
        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _button.onClick.GetType().GetMethod("SetPersistentListenerState").Invoke(_button.onClick, [0, 0]);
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
                if (SteamMatchmaking.GetNumLobbyMembers(GameLobby.LobbyID) > 1)
                {
                    Plugin.Logger.LogInfo("The game starts in multiplayer mode");
                    PlayMultiplayer();
                }
                else
                {
                    SteamMatchmaking.LeaveLobby(GameLobby.LobbyID);
                    Plugin.Logger.LogInfo("The game starts in single player mode");
                    FindObjectOfType<MainMenu>().Play();
                }
            }
        }

        private void PlayMultiplayer()
        {
            GameLobby.AssociateGame();
        }
    }
}
