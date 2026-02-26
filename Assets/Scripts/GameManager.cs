using Photon.Pun;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        if (PhotonNetwork.IsMasterClient)
            PhotonNetwork.Instantiate("Player1", new Vector3(0,1,0), Quaternion.identity);
        else
            PhotonNetwork.Instantiate("Player2", new Vector3(1,1,0), Quaternion.identity);
    }

}
