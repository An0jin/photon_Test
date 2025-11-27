using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class Conn : MonoBehaviourPunCallbacks
{
    void Start()
    {
        PhotonNetwork.AutomaticallySyncScene = true;
        PhotonNetwork.ConnectUsingSettings();
    }
    //연결 성공
    public override void OnConnectedToMaster()
    {
        //로비에 들어감
        PhotonNetwork.JoinLobby(TypedLobby.Default);
        print("OnConnectedToMaster");
    }
    //로비에 들어갔을떄
    public override void OnJoinedLobby()
    {
        //룸만들고 들어감
        PhotonNetwork.JoinOrCreateRoom("Room1", new RoomOptions { MaxPlayers = 0 }, TypedLobby.Default);
        print("OnJoinedLobby");

    }
    //룸에 들어갔을때
    public override void OnJoinedRoom()
    {
        //플레이어 생성
        PhotonNetwork.Instantiate("Player", Vector3.zero, Quaternion.identity);
        print("OnJoinedRoom");
    }

    
}
