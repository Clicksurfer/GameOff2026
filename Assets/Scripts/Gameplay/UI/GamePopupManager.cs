using UnityEngine;

public class GamePopupManager : MonoBehaviour
{
    [Header("Managers")]
    [SerializeField] private GameStateManager _gameStateManager;
    
    [Header("Popups")]
    [SerializeField] private GameObject _startMatchPopup;
    [SerializeField] private EndgamePopupView _endgamePopupView;
    [SerializeField] private PinnedPopupView _pinnedPopupView;

    private void Awake()
    {
        _gameStateManager.OnGameStateChanged += ShowPopupForStateIfNeeded;
    }

    private void ShowPopupForStateIfNeeded(GameState gameState)
    {
        if (gameState == GameState.Countdown)
        {
            OnCountdownStarted();
        }
        
        else if (gameState == GameState.GameWon)
        {
            _endgamePopupView.Show(true);
        }
        
        else if (gameState == GameState.GameLost)
        {
            _endgamePopupView.Show(false);
        }
    }

    private void OnCountdownStarted()
    {
        ShowStartMatchPopup();
    }

    public void ShowPinned()
    {
        _pinnedPopupView.Show();
    }

    private void ShowStartMatchPopup()
    {
        _startMatchPopup.SetActive(true);
    }
}
