using Photon.Pun;
using UnityEngine;
using System.Collections;
public class PlayerPaddle : MonoBehaviourPun
{
    public float speed = 8f;
    float baseSpeed;
    float limit = 4.2f;
    void Start()
    {
        baseSpeed = speed;
    }
    void Update()
    {
        if (!photonView.IsMine) return;

        float move = Input.GetAxis("Vertical");
        transform.Translate(Vector3.up * move * speed * Time.deltaTime);
    }
    void LateUpdate()
    {
        if (!photonView.IsMine) return;

        Vector3 pos = transform.position;
        pos.y = Mathf.Clamp(pos.y, -limit, limit);
        transform.position = pos;
    }
    [PunRPC]
    public void SlowDown(float factor, float duration)
    {
        StopAllCoroutines();
        StartCoroutine(SlowCoroutine(factor, duration));
    }

    IEnumerator SlowCoroutine(float factor, float duration)
    {
        speed = baseSpeed * factor;
        yield return new WaitForSeconds(duration);
        speed = baseSpeed;
    }
}
