using System.Collections.Generic;
using UnityEngine;

public class Casas : MonoBehaviour
{

    [SerializeField] List<GameObject> roofs;

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            foreach (GameObject _roof in roofs)
            {
                _roof.SetActive(false);
            }
            
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            foreach(GameObject _roof in roofs)
            {

                _roof.SetActive(true);
            }

        }
    }
}
