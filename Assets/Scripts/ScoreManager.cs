using UnityEngine;
using Photon.Pun;
using Hashtable = ExitGames.Client.Photon.Hashtable;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviourPunCallbacks
{
    public static ScoreManager Instance;
    public Text scoreText;
    private const string SCORE_KEY = "TeamScore";

    private int objetivoPuntos;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UpdateScoreText();
    }

    public void AddScore(int points)
    {
        if (PhotonNetwork.IsMasterClient)
        {
            ApplyScore(points);
        }
        else
        {
            // Si no somos el master, le pedimos que actualice la propiedad
            photonView.RPC("RPC_AddScore", RpcTarget.MasterClient, points);
        }
    }

    public void SetObjetivo(int cantidad)
    {
        objetivoPuntos = cantidad;
    }

    [PunRPC]
    void RPC_AddScore(int points)
    {
        ApplyScore(points);
    }

    void ApplyScore(int points)
    {
        int currentScore = 0;
        if (PhotonNetwork.CurrentRoom.CustomProperties.ContainsKey(SCORE_KEY))
        {
            currentScore = (int)PhotonNetwork.CurrentRoom.CustomProperties[SCORE_KEY];
        }

        Hashtable hash = new Hashtable();
        hash.Add(SCORE_KEY, currentScore + points);
        PhotonNetwork.CurrentRoom.SetCustomProperties(hash); // Esto sincroniza con todos
    }

    // Se ejecuta automáticamente cuando alguien cambia una propiedad de la sala
    public override void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
    {
        if (propertiesThatChanged.ContainsKey(SCORE_KEY))
        {
            UpdateScoreText();
        }
    }

    void UpdateScoreText()
    {
        int score = 0;
        if (PhotonNetwork.CurrentRoom != null && PhotonNetwork.CurrentRoom.CustomProperties.ContainsKey(SCORE_KEY))
        {
            score = (int)PhotonNetwork.CurrentRoom.CustomProperties[SCORE_KEY];
        }
        scoreText.text = "Puntos: " + score;

        if (score >= objetivoPuntos && objetivoPuntos > 0)
        {
            if (PhotonNetwork.IsMasterClient)
            {
                // Opcional: Resetear los puntos en las propiedades de la sala antes de cargar
                Hashtable hash = new Hashtable();
                hash.Add(SCORE_KEY, 0);
                PhotonNetwork.CurrentRoom.SetCustomProperties(hash);

                // Llamar al reinicio en el LevelGenerator
                FindObjectOfType<LevelGenerator>().ReiniciarNivel();
            }
        }
    }
}