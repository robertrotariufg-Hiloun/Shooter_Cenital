using Photon.Pun;
using Photon.Pun.Demo.PunBasics;
using UnityEngine;

public class EnemySpawner : MonoBehaviourPun
{
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private int maxEnemies;
    [SerializeField] private float spawnInterval;
    [SerializeField] private string[] enemyPrefabNames;


    private int currentEnemies = 0;
    private float nextSpawnTime;
    private WaveManager waveManager;


    void Start()
    {
        waveManager = GameObject.Find("WaveManager").GetComponent<WaveManager>();
    }

    void Update()
    {
        if (!PhotonNetwork.IsMasterClient) return;

        int effectiveMax = maxEnemies + waveManager.DifficultyBonus;
        float effectiveInterval = Mathf.Max(0.5f, spawnInterval - waveManager.DifficultyBonus * 0.2f);

        if (Time.time >= nextSpawnTime && currentEnemies < effectiveMax)
        {
            SpawnEnemy();
            nextSpawnTime = Time.time + effectiveInterval;
        }
    }

    private void SpawnEnemy()
    {

        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        string prefabName = enemyPrefabNames[Random.Range(0, enemyPrefabNames.Length)];
        PhotonNetwork.Instantiate(prefabName, spawnPoint.position, spawnPoint.rotation);
        currentEnemies++;
    }

    public void OnEnemyDied()
    {
        currentEnemies--;
        waveManager.RegisterKill();
    }
}