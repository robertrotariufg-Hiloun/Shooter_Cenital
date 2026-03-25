using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

using Hashtable = ExitGames.Client.Photon.Hashtable;

public class EnemyScript : MonoBehaviourPunCallbacks
{
    [SerializeField] private float life = 100f;
    private float maxhealth = 100;
    private NavMeshAgent agent;
    [SerializeField] Image healthBarFill;
    [SerializeField] private GameObject attackHitBox;
    [SerializeField] private float damage;
    [SerializeField] private float attackCoolDown;
    [SerializeField] private float damageCooldown = 1f;

    private float searchInterval = 0.5f;
    private float nextSearchTime;
    private Animator animator;
    private bool isAttacking = false;
    private float lastDamageTime = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        life = maxhealth;
        animator = GetComponent<Animator>();


        // Aqui xq no me funciona bien el ragdoll del enemigo de brazos largos

        Rigidbody[] Limbs = GetComponentsInChildren<Rigidbody>();
        foreach (Rigidbody rb in Limbs)
        {
            rb.useGravity = true;
            rb.linearDamping = 2f;
            rb.angularDamping = 2f;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        }
    }

    void Update()
    {
        if (!PhotonNetwork.IsMasterClient)
        {
            return;
        }

        if (Time.time >= nextSearchTime)
        {
            FindClosestPlayer();
            nextSearchTime = Time.time + searchInterval;
        }

        healthBarFill.fillAmount = life / maxhealth;
    }

    private void FindClosestPlayer()
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        float closestDistance = Mathf.Infinity;
        Transform targetPlayer = null;

        foreach (GameObject _players in players)
        {
            float distance = Vector3.Distance(transform.position, _players.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                targetPlayer = _players.transform;
            }
        }

        if (targetPlayer != null)
        {
            agent.SetDestination(targetPlayer.position);
            if (closestDistance < 1.5f && !isAttacking)
            {
                StartCoroutine(Attack());
            }
        }
    }

    private IEnumerator Attack()
    {
        isAttacking = true;
        animator.SetTrigger("Hit");
        attackHitBox.SetActive(true);
        yield return new WaitForSeconds(attackCoolDown);
        attackHitBox.SetActive(false);
        isAttacking = false;
    }

    private void OnTriggerStay(Collider other)
    {
        if (!PhotonNetwork.IsMasterClient)
        {
            return;
        }
        if (Time.time < lastDamageTime + damageCooldown)
        {
            return;
        }

        if (other.gameObject.tag == "Player")
        {
            PhotonView _targetPV = other.gameObject.GetComponent<PhotonView>();
            if (_targetPV != null)
            {
                lastDamageTime = Time.time;
                _targetPV.RPC("RPC_ApplyDamage", _targetPV.Owner, damage);
            }
        }
    }

    [PunRPC]
    public void RPC_ApplyDamage(float _damage, Player _player)
    {
        if (!PhotonNetwork.IsMasterClient)
        {
            return;
        }

        life -= _damage;
        if (life <= 0)
        {
            UpdatePlayerKills(_player);
            EnemySpawner spawner = Object.FindFirstObjectByType<EnemySpawner>();
            if (spawner != null)
            {
                spawner.OnEnemyDied();
                PhotonNetwork.Destroy(gameObject);
            }
        }
    }

    private void UpdatePlayerKills(Player _player)
    {
        int deaths = 0;
        if (_player.CustomProperties.ContainsKey("Muertes"))
        {
            deaths = (int)_player.CustomProperties["Muertes"];
        }

        deaths++;
        Hashtable props = new Hashtable { { "Muertes", deaths } };
        _player.SetCustomProperties(props);
    }
}