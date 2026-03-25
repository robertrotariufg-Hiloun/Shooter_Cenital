using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Animator animator;
    private PlayerInput playerInput;
    private Rigidbody rb;
    private IEnumerator corrutinaCurar;
    private LineRenderer lineRenderer;


    [SerializeField] float timeToHealth;
    [SerializeField] float speedHealth;
    [SerializeField] float speed;
    [SerializeField] float lookSpeed;
    [SerializeField] Transform followTarget;
    [SerializeField] Transform rightHand, leftHand;
    [SerializeField] GameObject granadePrefab;
    [SerializeField] Transform granadespawn;
    [SerializeField] float throwForce;

    private LevelManager LM;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       animator = GetComponent<Animator>();
       playerInput = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody>();
        lineRenderer =granadespawn.GetComponent<LineRenderer>();
        LM = GameObject.Find("LevelManager").GetComponent<LevelManager>();
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 leftStickInput = playerInput.actions["Move"].ReadValue<Vector2>();
        animator.SetFloat("Horizontal", leftStickInput.x);
        animator.SetFloat("Vertical", leftStickInput.y);
        Vector3 movement = ((transform.forward * leftStickInput.y) + (transform.right * leftStickInput.x))*speed;
        rb.linearVelocity = new Vector3(movement.x, rb.linearVelocity.y, movement.z);

        if (lineRenderer.enabled == true)
        {

            Vector3 speed = (Camera.main.transform.forward + Vector3.up) * throwForce;
            lineRenderer.positionCount = 100;
            
            for (int i = 0; i < lineRenderer.positionCount; i++)
            {
                float t = i * 0.1f;
                Vector3 position = granadespawn.position + speed * t + 0.5f * Physics.gravity * t * t;
                lineRenderer.SetPosition(i, position);
            }
        }
    }

    private void LateUpdate()
    {
        Vector2 lookInput = playerInput.actions["Look"].ReadValue<Vector2>();
        followTarget.localEulerAngles += new Vector3(lookInput.y * lookSpeed * Time.deltaTime, 0, 0);
        transform.eulerAngles += new Vector3(0, lookInput.x * lookSpeed * Time.deltaTime, 0);

    }

    public void Shoot(InputAction.CallbackContext _callback) 
    {
        GameManager.instance.GetGameData.Weapons
            [GameManager.instance.GetGameData.WeaponIndex].Triggerer();

     
        playerInput.actions["Reload"].Disable();



        if (_callback.phase == InputActionPhase.Started)
        {
            animator.SetBool("Shooting", true);

        }
        else if(_callback.phase == InputActionPhase.Canceled) 
        {
            animator.SetBool("Shooting", false);
            GameManager.instance.GetGameData.Weapons
           [GameManager.instance.GetGameData.WeaponIndex].TriggerReleased();
            playerInput.actions["Reload"].Enable();


        }
        Debug.Log("Shoot");   
    
    }
    public void Reload(InputAction.CallbackContext _callback) 
    {
        if (_callback.phase == InputActionPhase.Performed)
        {
           animator.SetTrigger("Reload");
            GameManager.instance.GetGameData.Weapons
                [GameManager.instance.GetGameData.WeaponIndex].Reload();
            LM.UpdateBullets();
            playerInput.actions["Shoot"].Disable();
            playerInput.actions["Granade"].Disable();
        }
        
    }
    public void CanShoot()
    {
        playerInput.actions["Shoot"].Enable();
        playerInput.actions["Granade"].Enable();

    }

    public void TakeDamage(float _damage)
    {
        Debug.Log("Hit");
        if (corrutinaCurar != null)
        {
            StopCoroutine(corrutinaCurar);
        }
        if(GameManager.instance.GetGameData.CurrentLife > 0)
        {

            GameManager.instance.GetGameData.CurrentLife -= _damage;
        }
        
        
        if (GameManager.instance.GetGameData.CurrentLife <= 0)
        {
            GameObject ragdollPrefab = (GameObject)Resources.Load("PlayerRagdoll");
            Instantiate(ragdollPrefab, transform.position, transform.rotation);
            gameObject.SetActive(false);

        }
        else
        {
            corrutinaCurar = Health();
            StartCoroutine(corrutinaCurar);
        }
        
        LM.UpdateLifes();
    }

    IEnumerator Health()
    {

        yield return new WaitForSeconds(timeToHealth);
        while(GameManager.instance.GetGameData.CurrentLife < GameManager.instance.GetGameData.Maxhealth)
        {
            GameManager.instance.GetGameData.CurrentLife = Mathf.Clamp
                (GameManager.instance.GetGameData.CurrentLife + (speedHealth * Time.deltaTime), 0, GameManager.instance.GetGameData.Maxhealth);

            LM.UpdateLifes();

            yield return null;
            

        }    
    }

    public void ThrowGranade(InputAction.CallbackContext context)
    {

        if (context.started)
        {
            animator.SetBool("Granade", true);
            GameManager.instance.GetGameData.Weapons[GameManager.instance.GetGameData.WeaponIndex].transform.parent = leftHand;
            Instantiate(granadePrefab, granadespawn.position, granadespawn.rotation,granadespawn);
            lineRenderer.enabled = true;
            playerInput.actions["Shoot"].Disable();

        }
        if (context.canceled)
        {
            animator.SetBool("Granade", false);
            lineRenderer.enabled=false;

        }

    }

    public void Granade()
    {

        Transform granadeClone = granadespawn.GetChild(0).transform;
        granadeClone.parent = null;
        granadeClone.GetComponent<Rigidbody>().isKinematic = false;
        granadeClone.GetComponent<Rigidbody>().linearVelocity = (Camera.main.transform.forward + Vector3.up) * throwForce;
        
        granadeClone.GetComponent<Collider>().enabled = true;
        granadeClone.GetComponent<Granade>().countDownActive = true;
    }

    public void FinishGranade()
    {
        CanShoot();
        GameManager.instance.GetGameData.Weapons[GameManager.instance.GetGameData.WeaponIndex].transform.parent = rightHand;

    }

}
    