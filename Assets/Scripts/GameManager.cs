using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;


public class GameManager : MonoBehaviourPunCallbacks
{
    // Start is called before the first frame update
    void Start()
    {
        //송신
        PhotonNetwork.SendRate = 30;
        //수신
        PhotonNetwork.SerializationRate = 30;
    }
}
