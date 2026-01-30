using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;

public class MenuUI : MonoBehaviour
{
    public InputField nicknameInput;
    public Button connectButton;
    public Button openLobbyButton;

    void Start()
    {
        connectButton.onClick.AddListener(OnConnectClicked);
        openLobbyButton.onClick.AddListener(OpenLobby);
    }

    void OnConnectClicked()
    {
        string nick = nicknameInput.text;
        if (string.IsNullOrEmpty(nick)) nick = "Player" + Random.Range(1000, 9999);
        PhotonNetwork.NickName = nick;
        PhotonLauncher.Instance.Connect();
        Debug.Log("Connecting as " + nick);
    }

    void OpenLobby()
    {
        PhotonLauncher.Instance.JoinLobby();
        UnityEngine.SceneManagement.SceneManager.LoadScene("Lobby");
    }
}
