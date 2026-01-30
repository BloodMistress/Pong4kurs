//using Photon.Pun;
//using UnityEngine;

//public class GoalTrigger : MonoBehaviourPun
//{
//    public bool isLeftGoal;

//    void OnTriggerEnter2D(Collider2D col)
//    {
//        if (!PhotonNetwork.IsMasterClient) return;

//        if (col.CompareTag("Ball"))
//        {
//            PlayerPrefs.SetString("Winner", isLeftGoal ? "Right Player" : "Left Player");
//            PhotonNetwork.LoadLevel("Result");
//        }
//    }
//}
using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    public bool leftGoal;

    void OnTriggerEnter2D(Collider2D col)
    {
        if (!col.CompareTag("Ball")) return;

        if (GameManager.Instance != null)
            GameManager.Instance.GoalScored(leftGoal);
    }
}

