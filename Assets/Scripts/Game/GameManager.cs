//using Photon.Pun;
//using TMPro;
//using UnityEngine;
//using UnityEngine.SceneManagement;
//using UnityEngine.UI;
//public class GameManager : MonoBehaviourPunCallbacks
//{
//    public static GameManager Instance;

//    public int leftScore;
//    public int rightScore;
//    public int maxScore = 3;
//    public TMP_Text leftScoreText;
//    public TMP_Text rightScoreText;

//    Ball ball;


//    void Awake()
//    {
//        Instance = this;
//    }

//    void Start()
//    {
//        leftScore = 0;
//        rightScore = 0;
//        UpdateUI();
//        SpawnPlayers();

//        if (PhotonNetwork.IsMasterClient)
//        {
//            GameObject b = PhotonNetwork.Instantiate("Ball", Vector3.zero, Quaternion.identity);
//            ball = b.GetComponent<Ball>();
//        }

//    }

//    //void SpawnPlayers()
//    //{
//    //    Vector3 pos = PhotonNetwork.IsMasterClient ? new Vector3(-7, 0) : new Vector3(7, 0);
//    //    PhotonNetwork.Instantiate("PlayerPaddle", pos, Quaternion.identity);
//    //}
//    void SpawnPlayers()
//    {
//        Vector3 pos;

//        if (PhotonNetwork.LocalPlayer.ActorNumber == 1)
//            pos = new Vector3(-7, 0, 0);
//        else
//            pos = new Vector3(7, 0, 0);

//        PhotonNetwork.Instantiate("PlayerPaddle", pos, Quaternion.identity);
//    }

//    public void GoalScored(bool leftGoal)
//    {
//        if (!PhotonNetwork.IsMasterClient) return;

//        if (leftGoal)
//            rightScore++;
//        else
//            leftScore++;

//        photonView.RPC("SyncScore", RpcTarget.All, leftScore, rightScore);
//        ball = FindObjectOfType<Ball>();

//        if (ball != null)
//            ball.ResetBall();

//        if (leftScore >= maxScore || rightScore >= maxScore)
//        {
//            photonView.RPC("EndGame", RpcTarget.All,
//                leftScore > rightScore ? "Left Player" : "Right Player");
//        }
//    }

//    [PunRPC]
//    void SyncScore(int left, int right)
//    {
//        leftScore = left;
//        rightScore = right;
//        UpdateUI();
//    }

//    void UpdateUI()
//    {
//        if (leftScoreText != null)
//            leftScoreText.text = leftScore.ToString();

//        if (rightScoreText != null)
//            rightScoreText.text = rightScore.ToString();
//    }
//    [PunRPC]
//    void EndGame(string winner)
//    {
//        PlayerPrefs.SetString("Winner", winner);
//        PhotonNetwork.LoadLevel("Results");
//    } 
//}
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviourPunCallbacks
{
    public static GameManager Instance;

    public int leftScore;
    public int rightScore;
    public int maxScore = 3;

    public TMP_Text leftScoreText;
    public TMP_Text rightScoreText;

    Ball ball;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Сброс счёта при новой игре
        leftScore = 0;
        rightScore = 0;
        UpdateUI();

        SpawnPlayers();

        // Спавн мяча только у MasterClient
        if (PhotonNetwork.IsMasterClient)
        {
            GameObject b = PhotonNetwork.Instantiate("Ball", Vector3.zero, Quaternion.identity);
            ball = b.GetComponent<Ball>();
        }
    }

    void SpawnPlayers()
    {
        Vector3 pos;

        // Первый игрок слева, второй справа
        if (PhotonNetwork.LocalPlayer.ActorNumber == 1)
            pos = new Vector3(-7, 0, 0);
        else
            pos = new Vector3(7, 0, 0);

        PhotonNetwork.Instantiate("PlayerPaddle", pos, Quaternion.identity);
    }

    public void GoalScored(bool leftGoal)
    {
        if (!PhotonNetwork.IsMasterClient) return;

        // Начисление очков
        if (leftGoal)
            rightScore++;
        else
            leftScore++;

        photonView.RPC("SyncScore", RpcTarget.All, leftScore, rightScore);
        ball = FindObjectOfType<Ball>();
        // Найти мяч и сбросить
        //if (ball == null)
        //    ball = FindObjectOfType<Ball>();

        if (ball != null)
            ball.ResetBall();

        // Проверка победы
        if (leftScore >= maxScore || rightScore >= maxScore)
        {
            string winnerNick = GetWinnerNick();
            photonView.RPC("EndGame", RpcTarget.All, winnerNick);
        }
    }

    string GetWinnerNick()
    {
        // Левый игрок = ActorNumber 1
        // Правый игрок = ActorNumber 2
        foreach (Player p in PhotonNetwork.PlayerList)
        {
            if (leftScore > rightScore && p.ActorNumber == 1)
                return p.NickName;

            if (rightScore > leftScore && p.ActorNumber == 2)
                return p.NickName;
        }

        return "Unknown";
    }

    [PunRPC]
    void SyncScore(int left, int right)
    {
        leftScore = left;
        rightScore = right;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (leftScoreText != null)
            leftScoreText.text = leftScore.ToString();

        if (rightScoreText != null)
            rightScoreText.text = rightScore.ToString();
    }

    [PunRPC]
    void EndGame(string winnerNick)
    {
        PlayerPrefs.SetString("Winner", winnerNick);
        PhotonNetwork.LoadLevel("Results");
    }
}


