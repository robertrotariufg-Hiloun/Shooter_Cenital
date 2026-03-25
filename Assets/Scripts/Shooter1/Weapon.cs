using UnityEngine;
using UnityEngine.Events;

public class Weapon : MonoBehaviour
{
    [SerializeField] Transform bulletSpawnpoint;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] float fireRate;
    [SerializeField] int currentbullets;
    [SerializeField] int maxBullets;
    [SerializeField] int totalBullets;
    [SerializeField] float bulletSpeed;
    [SerializeField] bool automatic;

    private float timeTopass;
    private bool shooting;
    private LevelManager LM;

    public UnityEvent reloadEnemy;

    private void Start()
    {
        LM= GameObject.Find("LevelManager").GetComponent<LevelManager>();
    }

    private void Update()
    {
        if (shooting == true) 
        {
          Shoot();
            if (automatic != true)
            {
                shooting = false;
            }
        }

        timeTopass += Time.deltaTime;
    }
    public void Shoot()
    {
        if (currentbullets > 0  &&  timeTopass>=fireRate)
        {


            Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                Vector3 bulletdirection = (hit.point - bulletSpawnpoint.transform.position).normalized;
                GameObject bulletclone = Instantiate(bulletPrefab, bulletSpawnpoint.position, bulletSpawnpoint.rotation);
                bulletclone.GetComponent<Rigidbody>().linearVelocity = bulletdirection * bulletSpeed;
                //AudioManager.instance.PlaySFX(AudioClip, bulletSpawnpoint);
                //VFX Muzzleflash

            }
            else
            {
                
                GameObject bulletclone = Instantiate(bulletPrefab, bulletSpawnpoint.position, bulletSpawnpoint.rotation);
                bulletclone.GetComponent<Rigidbody>().linearVelocity = bulletSpawnpoint.forward * bulletSpeed;
            }

            currentbullets--;
            timeTopass = 0;
            LM.UpdateBullets();
        }
    }

    public void Triggerer() 
    {
     shooting = true;

    }

    public void TriggerReleased()
    {

        shooting=false;
    }
    public void Reload()
    {
        int bulletsToReload = maxBullets - currentbullets;
        if (totalBullets >= bulletsToReload)
        {
            currentbullets = maxBullets;
            totalBullets -= bulletsToReload;
        }
        else
        {
            currentbullets += totalBullets;
            totalBullets = 0;
        }
    }

    public string MagazineBullets
    {
        get { return currentbullets.ToString() + "/" + maxBullets.ToString(); }
    }

    public string TotalBullets
    {
        get { return totalBullets.ToString(); }
    }
    public void EnemyShoot(Transform _player)
    {
        if (timeTopass >= fireRate)
        {

            if (currentbullets > 0)
            {

                GameObject bulletclone = Instantiate(bulletPrefab, bulletSpawnpoint.position, bulletSpawnpoint.rotation);
                Vector3 direction = ((new Vector3(0, 1.25f, 0) + _player.position) - bulletSpawnpoint.position).normalized;
                bulletclone.GetComponent<Rigidbody>().linearVelocity = direction *bulletSpeed;

                currentbullets--;

                timeTopass = 0;
            }
            else
            {
                reloadEnemy.Invoke();
            }

        }
    }
}
