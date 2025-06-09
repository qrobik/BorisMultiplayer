using Steamworks;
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

            GameLobby.LobbyEntered += OnLobbyEntered;
            GameLobby.OnLobbyLastMemberLeft += Disable;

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
            SteamMatchmaking.LeaveLobby(GameLobby.LobbyID);
        }

        private void OnLobbyEntered(LobbyEnter_t args)
        {
            Enable();
        }

        private void Enable()
        {
            gameObject.SetActive(true);
            _button.targetGraphic.color = UINAVManager.Instance.SelectedColor;
        }

        private void Disable()
        {
            gameObject.SetActive(false);
            _button.targetGraphic.color = UINAVManager.Instance.DeselectedColor;
        }
    }
}
