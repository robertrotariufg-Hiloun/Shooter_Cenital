using UnityEngine;
using TMPro;
using Photon.Pun;
using Photon.Realtime;
using ExitGames.Client.Photon;

public class WaveManager : MonoBehaviourPunCallbacks
{
    [SerializeField] private int totalWaves = 10;
    [SerializeField] private int killsPerWave = 10;
    [SerializeField] private float matchDuration = 600f;

    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private GameObject resultpanel;

    public int CurrentWave { get; private set; } = 1;
    public int DifficultyBonus => CurrentWave - 1;

    private int killsThisWave = 0;
    private float timeRemaining;
    private bool gameOver = false;
    private int deadPlayers = 0;

    void Start()
    {
        timeRemaining = matchDuration;
    }

    void Update()
    {
        if (gameOver || !PhotonNetwork.IsMasterClient)
        {
            return;
        }

        timeRemaining -= Time.deltaTime;

        if (Mathf.Round(timeRemaining) % 1 == 0)
        {
            Hashtable _props = new Hashtable { { "Timer", timeRemaining } };
            PhotonNetwork.CurrentRoom.SetCustomProperties(_props);
        }

        UpdateTimerUI();

        if (timeRemaining <= 0f)
        {
            photonView.RPC("RPC_EndGame", RpcTarget.All, true);
        }
    }

    public void OnPlayerDied()
    {
        if (gameOver)
        {
            return;
        }
        deadPlayers++;
        CheckAllDead();
    }

    public void OnPlayerRespawned()
    {
        if (gameOver)
        {
            return;
        }
        deadPlayers = Mathf.Max(0, deadPlayers - 1);
    }

    private void CheckAllDead()
    {
        if (!PhotonNetwork.IsMasterClient)
        {
            return;
        }
        if (PhotonNetwork.CurrentRoom == null)
        {
            return;
        }

        if (deadPlayers >= PhotonNetwork.CurrentRoom.PlayerCount)
        {
            photonView.RPC("RPC_EndGame", RpcTarget.All, false);
        }
    }

    public void RegisterKill()
    {
        killsThisWave++;
        if (killsThisWave >= killsPerWave && CurrentWave < totalWaves)
        {
            CurrentWave++;
            killsThisWave = 0;

            Hashtable _props = new Hashtable { { "Wave", CurrentWave } };
            PhotonNetwork.CurrentRoom.SetCustomProperties(_props);
        }

        UpdateWaveUI();
    }

    public override void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
    {
        if (PhotonNetwork.IsMasterClient)
        {
            return;
        }

        if (propertiesThatChanged.ContainsKey("Timer"))
        {
            timeRemaining = (float)propertiesThatChanged["Timer"];
            UpdateTimerUI();
        }

        if (propertiesThatChanged.ContainsKey("Wave"))
        {
            CurrentWave = (int)propertiesThatChanged["Wave"];
            UpdateWaveUI();
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText == null)
        {
            return;
        }
        int _min = Mathf.FloorToInt(timeRemaining / 60f);
        int _sec = Mathf.FloorToInt(timeRemaining % 60f);
        timerText.text = $"{_min:00}:{_sec:00}";
    }

    private void UpdateWaveUI()
    {
        if (waveText == null)
        {
            return;
        }
        waveText.text = $"Dificultad: {CurrentWave} / {totalWaves}";
    }

    [PunRPC]
    private void RPC_EndGame(bool victory)
    {
        gameOver = true;
        resultpanel.gameObject.SetActive(true);

        EnemySpawner spawner = Object.FindFirstObjectByType<EnemySpawner>();
        spawner.enabled = false;
    }
}