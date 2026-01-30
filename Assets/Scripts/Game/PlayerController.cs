//using UnityEngine;
//using Photon.Pun;

//public class PlayerController : MonoBehaviourPun
//{
//    public float speed = 8f;
//    public float clampY = 4.2f; // ограничение по вертикали
//    private Rigidbody2D rb;

//    void Awake()
//    {
//        rb = GetComponent<Rigidbody2D>();
//    }

//    void Start()
//    {
//        if (!photonView.IsMine)
//        {
//            rb.isKinematic = true;
//        }
//    }
//    void Update()
//    {
//        if (!photonView.IsMine) return;
//        float v = Input.GetAxisRaw("Vertical"); // вверх/вниз (стрелки или W/S)
//        Vector3 pos = transform.position;
//        pos.y += v * speed * Time.deltaTime;
//        pos.y = Mathf.Clamp(pos.y, -clampY, clampY);
//        transform.position = pos;
//    }
//}


using UnityEngine;
using Photon.Pun;

public class PlayerController : MonoBehaviourPun
{
    public float speed = 8f;

    void Update()
    {
        if (!photonView.IsMine) return;

        float v = Input.GetAxisRaw("Vertical");
        transform.Translate(Vector2.up * v * speed * Time.deltaTime);
    }
}
