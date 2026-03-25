using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    private PlayerInput playerInput;
    private bool isPaused = false;

    private void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        pausePanel.SetActive(false);
    }

    public void OnPause(InputAction.CallbackContext context)
    {

        isPaused = !isPaused;
        pausePanel.SetActive(isPaused);
    }
}