using UnityEngine;
using Photon.Pun;

public class Collectible : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Verificamos si lo que nos ha tocado es el Jugador y si es NUESTRO jugador local
        if (other.CompareTag("Player"))
        {
            PhotonView pv = other.GetComponent<PhotonView>();
            if (pv != null && pv.IsMine)
            {
                // Llamamos a la función para sumar puntos
                ScoreManager.Instance.AddScore(1);

                // Destruimos el objeto en toda la red
                // Nota: El objeto DEBE haber sido instanciado con PhotonNetwork.Instantiate
                // Si estaba puesto a mano en la escena, usa una RPC para destruirlo o PhotonNetwork.Destroy
                if (GetComponent<PhotonView>() != null)
                {
                    PhotonNetwork.Destroy(gameObject);
                }
                else
                {
                    // Si no tiene PhotonView, solo lo desactivamos (solución simple para objetos de escena)
                    gameObject.SetActive(false); 
                }
            }
        }
    }
}