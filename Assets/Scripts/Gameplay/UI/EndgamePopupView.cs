using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndgamePopupView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private Image _endgameSprite;
    [SerializeField] private TMP_Text _text;
    [SerializeField] private Button _restartButton;

    [Header("Config")]
    [SerializeField] private float _delay = 1f;
    [SerializeField] private float _fadeInDuration = .6f;
    [SerializeField] private float _imagesFadeInDuration = .5f;
    [SerializeField] private float _textFadeInDuration = .5f;
    [SerializeField] private float _delayBeforeRestartButton = 2f;
    [SerializeField] private EndgameVisualsConfig _playerWinConfig;
    [SerializeField] private EndgameVisualsConfig _opponentWinConfig;

    private AudioClip _audioClip;
    
    private void Awake()
    {
        _restartButton.onClick.RemoveAllListeners();
        _restartButton.onClick.AddListener(RestartGame);
    }

    public void Show(bool playerWon)
    {
        SetValues(playerWon);
        StartCoroutine(ShowCoroutine());
    }
    
    private void SetValues(bool playerWon)
    {
        // Set visual states based on winner
        EndgameVisualsConfig config = playerWon ? _playerWinConfig : _opponentWinConfig;
        _endgameSprite.sprite = config.EndgameSprite;
        _text.text = config.Text;
        var restartButtonImage = _restartButton.GetComponent<Image>();
        restartButtonImage.color = new Color(restartButtonImage.color.r, restartButtonImage.color.g, restartButtonImage.color.b, 0f);
        restartButtonImage.gameObject.SetActive(false);
        _audioClip = playerWon ? AudioManager.Instance.SfxWin : AudioManager.Instance.SfxLose;

        // Set these always
        _canvasGroup.alpha = 0f;
        _endgameSprite.gameObject.SetActive(false);
        _endgameSprite.color = new Color(_endgameSprite.color.r, _endgameSprite.color.g, _endgameSprite.color.b, 0f);

        _text.gameObject.SetActive(false);
        _text.color = new Color(_text.color.r, _text.color.g, _text.color.b, 0f);
        gameObject.SetActive(true);
    }

    private IEnumerator ShowCoroutine()
    {
        AudioManager.Instance.PlaySfx(AudioManager.Instance.SfxEndMatch);
        AudioManager.Instance.StopMusic();
        yield return new WaitForSeconds(_delay);
        
        _canvasGroup.DOFade(1, _fadeInDuration);
        yield return new WaitForSeconds(_fadeInDuration);
        AudioManager.Instance.PlaySfx(_audioClip);

        _endgameSprite.gameObject.SetActive(true);
        _endgameSprite.DOFade(1, _imagesFadeInDuration);
        yield return new WaitForSeconds(_imagesFadeInDuration);
        
        _text.gameObject.SetActive(true);
        _text.DOFade(1, _textFadeInDuration);

        yield return new WaitForSeconds(_delayBeforeRestartButton);
        
        var restartButtonImage = _restartButton.GetComponent<Image>();
        restartButtonImage.gameObject.SetActive(true);
        restartButtonImage.DOFade(1, _textFadeInDuration);
    }

    private void RestartGame()
    {
        AudioManager.Instance.StopSfx();
        AudioManager.Instance.StopMusic();
        SceneManager.LoadScene(0);
    }
}