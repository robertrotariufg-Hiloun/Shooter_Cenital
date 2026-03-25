using UnityEngine;

public class MultiplayerCameraController : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] public Vector3 camOffset;

    void LateUpdate()
    {
  
            transform.position = player.position + camOffset;

    }

    public void SetPlayer(Transform _player)
    {
        player = _player;
    }
}