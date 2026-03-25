using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    private Animator animator;
    private Transform player;
    private NavMeshAgent agent;
    private bool following;
    private int patrolIndex;
    private bool reloading;
    

    [SerializeField] private float speed;
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float Health;
    [SerializeField] private Weapon weapon;
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        player = GameObject.FindWithTag("Player").transform;
        agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        if (following == true)
        {
            agent.stoppingDistance = 10;
            agent.speed = speed;
            animator.SetFloat("Vertical", 1f);
            agent.SetDestination(player.position);
            float distance = (player.position - transform.position).magnitude;

            if (distance <= 10)
            {
                animator.SetFloat("Vertical", 0);
                transform.LookAt(player.position);
                
                if(reloading != true)
                {
                    weapon.EnemyShoot(player);

                }

            }

        }
        else
        {
            agent.speed = speed / 2;
            animator.SetFloat("Vertical", 0.4f);
            agent.SetDestination(patrolPoints[patrolIndex].position);
            float distance = (patrolPoints[patrolIndex].position - transform.position).magnitude;
            if(distance < 1f)
            {
              patrolIndex++;
                if(patrolIndex >= patrolPoints.Length)
                {
                    patrolIndex = 0;
                }
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            Ray ray = new Ray(transform.position+ new Vector3(0, 1.65f, 0), (player.position - transform.position).normalized);
            RaycastHit hit;
            
            if(Physics.Raycast(ray, out hit))
            {
                if(hit.transform.tag== "Player")
                {
                    following = true;
                }
                
            }

            


        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {

            following = false;
        }
    }

    public void TakeDamage(float _damage)
    {
        Health-= _damage;

        if (Health <= 0)
        {
            GameObject ragdollPrefab = (GameObject)Resources.Load("EnemyRagdoll");
            Instantiate(ragdollPrefab, transform.position, transform.rotation);
            gameObject.SetActive(false);
        }
        else
        {
            animator.SetTrigger("Hit");
        }
    }

    public void Reload()
    {
        reloading = true;
        animator.SetTrigger("Reload");
        weapon.Reload();

    }
    public void FinishReload()
    {

        reloading= false;
    }
}
