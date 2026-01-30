//using UnityEngine;
//using Photon.Pun;

//public class PlayerSpawner : MonoBehaviour
//{
//    public Vector3 leftSpawn = new Vector3(-7.5f, 0, 0);
//    public Vector3 rightSpawn = new Vector3(7.5f, 0, 0);

//    void Start()
//    {
//        SpawnLocalPaddle();
//    }

//    void SpawnLocalPaddle()
//    {
//        Vector3 spawnPos = Vector3.zero;
//        // –ешаем, куда ставить: если локальный игрок Ч первый (Master) => левый, иначе правый
//        if (PhotonNetwork.IsMasterClient)
//            spawnPos = leftSpawn;
//        else
//            spawnPos = rightSpawn;

//        GameObject paddle = PhotonNetwork.Instantiate("Paddle", spawnPos, Quaternion.identity);
//        // регистрируем в GameManager (после создани€ prefab будет иметь PhotonView) Ч используем номер актЄра владельца
//        int actor = PhotonNetwork.LocalPlayer.ActorNumber;
//        GameManager.Instance.RegisterPaddle(actor, paddle);
//    }
//}
