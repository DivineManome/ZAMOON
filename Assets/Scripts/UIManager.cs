using UnityEngine;

public class UIManager : MonoBehaviour
{

    [SerializeField] private PlayerMovement_S _player;
    [SerializeField] private GameObject _youDiedPanel;

    private void Awake()
    {
        _player.PlayerDied += ShowDeathScreen;
        _youDiedPanel.SetActive(false);
    }
    private void OnDestroy()
    {
        _player.PlayerDied -= ShowDeathScreen;
    }

    public void RespawnButtonClicked()
    {
        Time.timeScale = 1f;
        _youDiedPanel.SetActive(false);
        _player.Respawn();
    }

    private void ShowDeathScreen()
    {
        _youDiedPanel.SetActive(true);
        Time.timeScale = 0f;
    }
}
