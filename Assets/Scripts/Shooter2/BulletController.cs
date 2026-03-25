using UnityEngine;
using Photon.Pun;
using System.Collections;

public class BulletController : MonoBehaviourPun
{

    [SerializeField] private float bulletDestroy = 1f;
    [SerializeField] private float bulletdamage = 25f;
    private void OnCollisionEnter(Collision collision)
    {
        if (photonView.IsMine)
        {
            if (collision.gameObject.tag == "Enemy")
            {
                PhotonView targetPV = collision.gameObject.GetComponent<PhotonView>();

                if (targetPV != null)
                {

                    targetPV.RPC("RPC_ApplyDamage", RpcTarget.MasterClient, bulletdamage, PhotonNetwork.LocalPlayer);

                }


            }

        }
    }

    private void Start()
    {
        StartCoroutine(BulletDestroy());
    }

    private IEnumerator BulletDestroy()
    {
        yield return new WaitForSeconds(bulletDestroy);
        PhotonNetwork.Destroy(gameObject);

    }

}