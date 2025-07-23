using UnityEngine;

namespace BorisMultiplayer.InUnity
{
    public class MultiplayerMenuCanvas : MonoBehaviour
    {
        private GameObject _multiplayerMenu;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);

            _multiplayerMenu = gameObject.transform.Find("MultiplayerMenu").gameObject;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.M))
            {
                _multiplayerMenu.SetActive(!_multiplayerMenu.activeSelf);
            }
        }
    }
}
