using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using Photon.Pun;

public class ResultUI : MonoBehaviourPunCallbacks
{
  
    public TMP_Text resultText;

    void Start()
    {
        resultText.text = "Winner: " + PlayerPrefs.GetString("Winner");
    }

    public void BackToMenu()
    {
        if (PhotonNetwork.InRoom)
            PhotonNetwork.LeaveRoom();
        else
            SceneManager.LoadScene("Menu");
    }

    public override void OnLeftRoom()
    {
        SceneManager.LoadScene("Menu");
    }
    public void ExitGame()
    {
        PhotonNetwork.LeaveRoom();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

}
