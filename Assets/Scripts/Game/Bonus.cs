//using Photon.Pun;
//using UnityEngine;

//public class Bonus : MonoBehaviourPun
//{
//    Rigidbody2D rb;
//    public float speed = 3f;

//    int targetSide;
//    void Awake()
//    {
//        rb = GetComponent<Rigidbody2D>();
//    }
//    void Start()
//    {
//        if (PhotonNetwork.IsMasterClient)
//        {
//            targetSide = Random.value < 0.5f ? -1 : 1;
//            photonView.RPC("SetDirection", RpcTarget.All, targetSide);
//        }
//    }

//    [PunRPC]
//    void SetDirection(int side)
//    {
//        targetSide = side;
//    }

//    void Update()
//    {
//        if (!PhotonNetwork.IsMasterClient) return;

//        Vector3 dir = new Vector3(targetSide, -1f, 0).normalized;
//        transform.Translate(dir * speed * Time.deltaTime);
//    }

//    private void OnTriggerEnter2D(Collider2D collision)
//    {
//        if (!PhotonNetwork.IsMasterClient) return;

//        PlayerPaddle paddle = collision.GetComponent<PlayerPaddle>();
//        if (paddle)
//        {
//            // замедляем ПРОТИВНИКА
//            foreach (PlayerPaddle p in FindObjectsOfType<PlayerPaddle>())
//            {
//                if (p != paddle)
//                {
//                    p.photonView.RPC(
//                        "SlowDown",
//                        p.photonView.Owner,
//                        0.5f,   // скорость в 50%
//                        3f      // на 3 секунды
//                    );
//                }
//            }

//            PhotonNetwork.Destroy(gameObject);
//        }
//    }
//}


using Photon.Pun;
using UnityEngine;

public class Bonus : MonoBehaviourPun, IPunObservable
{
    Rigidbody2D rb;
    public float speed = 3f;

    int targetSide;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            targetSide = Random.value < 0.5f ? -1 : 1;
            photonView.RPC("SetDirection", RpcTarget.All, targetSide);
        }
        else
        {
            rb.isKinematic = true; // клиент не считает физику
        }
    }

    [PunRPC]
    void SetDirection(int side)
    {
        targetSide = side;
    }

    void FixedUpdate()
    {
        if (!PhotonNetwork.IsMasterClient) return;

        Vector2 dir = new Vector2(targetSide, -1f).normalized;
        rb.linearVelocity = dir * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!PhotonNetwork.IsMasterClient) return;

        PlayerPaddle paddle = collision.GetComponent<PlayerPaddle>();
        if (paddle)
        {
            foreach (PlayerPaddle p in FindObjectsOfType<PlayerPaddle>())
            {
                if (p != paddle)
                {
                    p.photonView.RPC(
                        "SlowDown",
                        p.photonView.Owner,
                        0.5f,
                        3f
                    );
                }
            }

            PhotonNetwork.Destroy(gameObject);
        }
    }

    // ВОТ ЭТО ГЛАВНОЕ
    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            stream.SendNext(rb.position);
            stream.SendNext(rb.linearVelocity);
        }
        else
        {
            rb.position = (Vector2)stream.ReceiveNext();
            rb.linearVelocity = (Vector2)stream.ReceiveNext();
        }
    }
}
