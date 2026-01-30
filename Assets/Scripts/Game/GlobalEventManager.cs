using Photon.Pun;
using UnityEngine;

public class GlobalEventManager : MonoBehaviourPun
{
    void Start()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            InvokeRepeating(nameof(SpawnBonus), 5f, 10f);
        }
    }

    void SpawnBonus()
    {
        float randomY = Random.Range(2.5f, 4.5f);
        Vector3 spawnPos = new Vector3(0, randomY, 0);

        PhotonNetwork.Instantiate("Bonus", spawnPos, Quaternion.identity);
    }
}
