using UnityEngine;
using Photon.Pun;
using System.Collections.Generic;
using UnityEditor.SearchService;
using UnityEngine.SceneManagement;

public class LevelGenerator : MonoBehaviourPunCallbacks
{
    [Header("Referencias")]
    public GameObject plataforma;
    public GameObject recolectable;

    [Header("Límites de Escala")]
    public float minX = 5f, maxX = 38f;
    public float minZ = 5f, maxZ = 20f;
    public float fixedY = 1f;

    public int cubosGenerados;

    void Start()
    {
        // Solo el MasterClient decide el destino del nivel
        if (PhotonNetwork.IsMasterClient)
        {
            GenerarNivel();
        }
    }

    void GenerarNivel()
    {
        // 1. Calcular escala aleatoria
        float randomX = Random.Range(minX, maxX);
        float randomZ = Random.Range(5f, 20f); // Basado en tu límite de Z
        
        // Sincronizar escala de la plataforma a través de la red
        photonView.RPC("RPC_ActualizarEscala", RpcTarget.AllBuffered, new Vector3(randomX, fixedY, randomZ));

        // 2. Generar entre 5 y 10 cubos
        int cantidad = Random.Range(5, 11);
        cubosGenerados = cantidad;

        ScoreManager.Instance.SetObjetivo(cantidad);
        
        for (int i = 0; i < cantidad; i++)
        {
            // Calculamos posición dentro de los límites de la plataforma (ajustado al centro)
            float posX = Random.Range(-(randomX / 2) + 1f, (randomX / 2) - 1f);
            float posZ = Random.Range(-(randomZ / 2) + 1f, (randomZ / 2) - 1f);
            Vector3 spawnPos = new Vector3(posX, 1.5f, posZ); // 1.5 para que flote sobre el suelo

            PhotonNetwork.Instantiate("Recolectable", spawnPos, Quaternion.identity);
        }
    }

    public void ReiniciarNivel()
    {
        if (!PhotonNetwork.IsMasterClient)
        return;

        PhotonNetwork.LoadLevel (SceneManager.GetActiveScene().name);
    }

    [PunRPC]
    void RPC_ActualizarEscala(Vector3 nuevaEscala)
    {
        plataforma.transform.localScale = nuevaEscala;
    }
}