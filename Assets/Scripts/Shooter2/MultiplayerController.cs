using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MultiplayerController : MonoBehaviourPunCallbacks, IPunObservable
{
    private PlayerInput playerInput;
    [SerializeField] private float speed;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform bulletSpawnpoint;
    [SerializeField] private float maxLife = 100f;
    [SerializeField] private float life;
    [SerializeField] private float respawnTime;
    [SerializeField] private Image fillHealthbar;
    [SerializeField] private TextMeshProUGUI playerNameID;
    [SerializeField] private Transform canvasTransform;
    [SerializeField] private GameObject Maincamera;

    private Rigidbody rb;
    private Animator animator;
    private MultiplayerLevelManager MLM;
    private WaveManager waveManager;
    private bool isDead = false;
    private GameObject deathPanel;
    private TextMeshProUGUI respawnCountdownText;

    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            stream.SendNext(life);
        }
        else
        {
            life = (float)stream.ReceiveNext();
        }
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerInput = GetComponent<PlayerInput>();
        animator = GetComponent<Animator>();
        life = maxLife;
        MLM = Object.FindFirstObjectByType<MultiplayerLevelManager>();
        waveManager = Object.FindFirstObjectByType<WaveManager>();

        playerNameID.text = photonView.Owner.NickName;

        if (photonView.IsMine)
        {
            Camera.main.GetComponent<MultiplayerCameraController>().SetPlayer(transform);
            deathPanel = GameObject.Find("DeathPanel");
            respawnCountdownText = deathPanel.GetComponentInChildren<TextMeshProUGUI>();
            deathPanel.SetActive(false);
        }
    }

    void Update()
    {
        if (!photonView.IsMine || isDead)
        {
            return;
        }

        Vector2 leftStickInput = playerInput.actions["Move"].ReadValue<Vector2>();
        Vector3 movement = (Vector3.forward * leftStickInput.y + Vector3.right * leftStickInput.x) * speed;
        rb.linearVelocity = new Vector3(movement.x, rb.linearVelocity.y, movement.z);

        animator.SetBool("Run", leftStickInput.magnitude > 0.1f);

        float y = Camera.main.GetComponent<MultiplayerCameraController>().camOffset.y;
        Vector2 mousePos = playerInput.actions["LookCenital"].ReadValue<Vector2>();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, y));
        Vector3 rotActual = transform.eulerAngles;
        transform.LookAt(worldPos);
        transform.eulerAngles = new Vector3(rotActual.x, transform.eulerAngles.y, rotActual.z);
    }

    private void LateUpdate()
    {
        canvasTransform.LookAt(Camera.main.transform);
    }

    public void Shoot(InputAction.CallbackContext context)
    {
        if (!photonView.IsMine || !context.performed || isDead)
        {
            return;
        }

        GameObject bullet = PhotonNetwork.Instantiate("BulletPrefab", bulletSpawnpoint.position, bulletSpawnpoint.rotation);
        bullet.GetComponent<Rigidbody>().linearVelocity = bullet.transform.forward * 20f;
    }

    [PunRPC]
    public void RPC_ApplyDamage(float damage)
    {
        if (!photonView.IsMine || isDead)
        {
            return;
        }

        life -= damage;
        life = Mathf.Max(0, life);
        fillHealthbar.fillAmount = life / maxLife;

        if (life <= 0)
        {
            fillHealthbar.fillAmount = 0;
            Die();
        }
    }

    private void Die()
    {
        if (!photonView.IsMine)
        {
            return;
        }

        isDead = true;
        rb.linearVelocity = Vector3.zero;
        animator.SetBool("Run", false);

        photonView.RPC("RPC_NotifyDeath", RpcTarget.MasterClient);
        photonView.RPC("RPC_SetVisible", RpcTarget.All, false);

        deathPanel.SetActive(true);
        StartCoroutine(RespawnCoroutine());
    }

    private IEnumerator RespawnCoroutine()
    {
        float countdown = respawnTime;

        while (countdown > 0f)
        {
            respawnCountdownText.text = $"Reapareciendo en {Mathf.CeilToInt(countdown)}...";
            yield return new WaitForSeconds(1f);
            countdown -= 1f;
        }

        if (MLM != null)
        {
            transform.position = MLM.GetRandomSpawnPoint();
        }


        life = maxLife;
        fillHealthbar.fillAmount = 1f;
        isDead = false;

        deathPanel.SetActive(false);

        photonView.RPC("RPC_SetVisible", RpcTarget.All, true);
        photonView.RPC("RPC_NotifyRespawn", RpcTarget.MasterClient);
    }

    [PunRPC]
    private void RPC_SetVisible(bool visible)
    {
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
            r.enabled = visible;
    }

    [PunRPC]
    private void RPC_NotifyDeath()
    {
        waveManager.OnPlayerDied();
    }

    [PunRPC]
    private void RPC_NotifyRespawn()
    {
        waveManager.OnPlayerRespawned();
    }

    public void LoadMultiplayerMenu()
    {
        SceneManager.LoadScene(3);
    }

    public void ExitButton()
    {
        Application.Quit();

    }
}