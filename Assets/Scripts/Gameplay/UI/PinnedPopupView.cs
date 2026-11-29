using System;
using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class PinnedPopupView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private TMP_Text _text;
    
    [Header("Config")]
    [SerializeField] private float _tweenDuration = 0.5f;
    [SerializeField] private Ease _tweenEase = Ease.OutBack;
    [SerializeField] private float _stayOnScreenDuration = 1f;
    [SerializeField] private float _fadeOutDuration = 0.5f;
    [SerializeField] private Vector2 _fadeOutEndPositionOffset = new Vector2(0f, 100f);

    private Coroutine _currentCoroutine;
    
    private void Start()
    {
        // Self-cleanup
        _text.gameObject.SetActive(false);
    }

    public void Show()
    {
        _text.gameObject.SetActive(true);
        
        // Cleanup
        if (_currentCoroutine != null)
        {
            StopCoroutine(_currentCoroutine);
            DOTween.Kill(_text);
        }
        
        _currentCoroutine = StartCoroutine(ShowCoroutine());
    }

    private IEnumerator ShowCoroutine()
    {
        // Setup
        _text.transform.localScale = Vector3.one * 2f;
        _text.transform.localPosition = Vector3.zero;
        _canvasGroup.alpha = 1f;
        
        // Show up + Wait
        _text.transform.DOScale(1f, _tweenDuration).SetEase(_tweenEase);
        AudioManager.Instance.PlaySfx(AudioManager.Instance.SfxPinned);
        yield return new WaitForSeconds(_tweenDuration + _stayOnScreenDuration);
        
        // Fade out
        _text.transform.DOLocalMove(_fadeOutEndPositionOffset, _fadeOutDuration).SetEase(Ease.InBack);
        _canvasGroup.DOFade(0f, _fadeOutDuration);
        yield return new WaitForSeconds(_fadeOutDuration);
        
        // Cleanup
        _text.gameObject.SetActive(false);
    }
}
