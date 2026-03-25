using UnityEngine;

public class Gasolinera : MonoBehaviour
{
    [SerializeField] private Material normal;
    [SerializeField] private Material trans;

    private MeshRenderer meshRenderer;


    private void OnEnable()
    {
        meshRenderer = GetComponent<MeshRenderer>();

       
    }

    private void Start()
    {
        meshRenderer.material = normal;        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            
            meshRenderer.material = trans;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {

            meshRenderer.material = normal;
        }
    }
}
