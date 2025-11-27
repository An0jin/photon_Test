using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using Photon.Pun;
public class Player : MonoBehaviourPun,IPunObservable
{
    private float speed = 6;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //만약 내가 생성한 플레이어라면
        if (photonView.IsMine)
        {
            //움직임
            var x = Input.GetAxis("Horizontal");
            var y = Input.GetAxis("Vertical");
            var move = new Vector3(x, y, 0);
            transform.position += move * speed * Time.deltaTime;
        }
        else
        {
            //아니라면
            GetComponent<SpriteRenderer>().color = Color.black;
        }
    }
    //네트워크를 통해 플레이어의 위치를 전달
    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        //스트림을 쓸수 있는 상황이면?
        if (stream.IsWriting)
        {
            //스트림에 위치를 전달
            stream.SendNext(transform.position);
        }
        //스트림을 읽을수 있는 상황이면?
        else if(stream.IsReading)
        {
            //스트림에서 위치를 읽음
            transform.position = (Vector3)stream.ReceiveNext();
        }
    }
}
