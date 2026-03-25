using UnityEngine;

public class Granade : MonoBehaviour
{
    [SerializeField] float radius;
    [SerializeField] float damage;
    [SerializeField] GameObject explosionPrefab;
    [SerializeField] float countdown;
    [SerializeField] float knockBackForce;


    public bool countDownActive;
    private float timeToPass;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (countDownActive == true)
        {

            timeToPass += Time.deltaTime;
            if (timeToPass > countdown)
            {

                Kaboom();
            }

        }
    }

    void Kaboom()
    {
        GameObject vfx = Instantiate(explosionPrefab, transform.position, transform.rotation);
        Collider[] colliders = Physics.OverlapSphere(transform.position, radius);
        for (int i = 0; i < colliders.Length; i++)
        {
            Rigidbody rb = colliders[i].GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddExplosionForce(knockBackForce, transform.position, radius);
                if (colliders[i].gameObject.tag == "Enemy")
                {
                    colliders[i].GetComponent<EnemyController>().TakeDamage(damage);

                }
                else if (colliders[i].gameObject.tag == "Player")
                {
                    colliders[i].GetComponent<PlayerController>().TakeDamage(damage);
                }
            }

            Destroy(gameObject);

        }
    }
}
