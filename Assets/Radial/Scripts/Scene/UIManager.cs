using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class UIManager : MonoBehaviour
{
    [SerializeField] private TargetController target;
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject gameOverPanel;

    private bool _hasShownGameOver;
    private PlayerController _player;

    private void Awake()
    {
        startPanel.SetActive(true);
        gameOverPanel.SetActive(false);
    }

    private void Start()
    {
        _player = PlayerManager.Controller;
    }

    private void Update()
    {
        if (!_hasShownGameOver && (target.HasFailed || target.ReachedFinish))
        {
            _hasShownGameOver = true;
            gameOverPanel.SetActive(true);
        }
    }

    public void BeginRun()
    {
        _player.SetFeverMode(false);
        startPanel.SetActive(false);
        target.BeginRun();
    }
    
    public void BeginFeverRun()
    {
        _player.SetFeverMode(true);
        startPanel.SetActive(false);
        target.BeginRun();
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}