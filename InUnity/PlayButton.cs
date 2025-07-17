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
            if (SteamLobby.Lobby.Id.IsValid)
            {
                Plugin.Logger.LogInfo("The game is starting in multiplayer mode");
                PlayMultiplayer();
            }
            else
            {
                FindObjectOfType<MainMenu>().Play();
            }
        }

        private void PlayMultiplayer()
        {
            SteamLobby.StartServer();
        }
    }
}
