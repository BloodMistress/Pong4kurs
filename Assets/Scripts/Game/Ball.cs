using Photon.Pun;
using UnityEngine;

public class Ball : MonoBehaviourPun, IPunObservable
{
    public float speed = 5f;
    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            rb.isKinematic = false;
            Launch();
        }
        else
        {
            rb.isKinematic = true;
        }
    }

    void Launch()
    {
        Vector2 dir = new Vector2(Random.value < 0.5f ? -1 : 1, Random.Range(-0.5f, 0.5f));
        rb.linearVelocity = dir.normalized * speed;
    }

    public void ResetBall()
    {
        rb.linearVelocity = Vector2.zero;
        transform.position = Vector3.zero;

        if (PhotonNetwork.IsMasterClient)
            Invoke(nameof(Launch), 1.5f);
    }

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
