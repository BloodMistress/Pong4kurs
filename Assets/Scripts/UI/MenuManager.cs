//using Photon.Pun;
//using Photon.Realtime;
//using UnityEngine;
//using UnityEngine.UI;

//public class MenuManager : MonoBehaviourPunCallbacks
//{
//    public InputField nicknameInput;

//    void Start()
//    {
//        PhotonNetwork.ConnectUsingSettings();
//    }

//    public override void OnConnectedToMaster()
//    {
//        PhotonNetwork.NickName = nicknameInput.text;
//        PhotonNetwork.JoinRandomRoom();
//    }

//    public override void OnJoinRandomFailed(short returnCode, string message)
//    {
//        PhotonNetwork.CreateRoom(null, new RoomOptions { MaxPlayers = 2 });
//    }

//    public override void OnJoinedRoom()
//    {
//        PhotonNetwork.LoadLevel("Game");
//    }
//}


using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviourPunCallbacks
{
    public TMP_InputField nickname;
    public InputField roomName;

    void Start()
    {
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster()
    {
        PhotonNetwork.NickName = nickname.text;
        PhotonNetwork.JoinLobby();
    }
    public void Play()
    {
        PhotonNetwork.NickName = nickname.text;
        PhotonNetwork.JoinRandomRoom();
    }
    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        PhotonNetwork.CreateRoom(null, new RoomOptions{ MaxPlayers = 2 });
    }

    public override void OnJoinedRoom()
    {
        PhotonNetwork.LoadLevel("Game");
    }
}
