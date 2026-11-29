using System;
using System.Collections;
using UnityEngine;


public class CombantantController : MonoBehaviour
{
    public event Action<CombatantType> OnInitialized;
    public event Action<CombatantType> OnDied;
    public event Action<ThumbState> OnThumbStateChanged;
    
    [SerializeField] private HealthBarView _healthBarView;
    [SerializeField] private ThumbTipVelocityTracker _thumbTipVelocityTracker;
    [SerializeField] private DirectionGiver _directionGiver;
    [SerializeField] private ThumbMover _thumbMover;
    [SerializeField] private GameObject _trail;

    [Header("Animations")]
    [SerializeField] private Animator _animator;
    [SerializeField] private string _triggerStartPinning = "StartPinning";
    [SerializeField] private string _triggerStartPinned = "StartPinned";
    [SerializeField] private string _triggerEndPinning = "EndPin";
    
    // Initialization data
    private CombatantType _combatantType;
    private float _maxHealth;
    private float _cantPinDamagePerSecond;

    // State
    private CombatantState _combatantState;
    private float _currentHealth;
    private ThumbState _thumbState;

    private void Start()
    {
        _animator.enabled = false;
    }

    private void FixedUpdate()
    {
        // We determine the intention of the thumb based on the direction giver
        var previousThumbState = ThumbState;
        ThumbState = GetThumbState(_directionGiver.GetDirectionalVector());

        if (previousThumbState != ThumbState)
        {
            Debug.Log($"Player {_combatantType}: Thumb state changed from {previousThumbState} to {ThumbState}");
        }
        
        HandlePinAttempting();
    }

    public void Initialize(CombatantInitializationData data)
    {
        if (data.InitialHealth <= 0f)
        {
            throw new ArgumentException("Initial health must be greater than zero.", nameof(data.InitialHealth));
        }

        _combatantType = data.CombatantType;
        _maxHealth = data.InitialHealth;
        _currentHealth = _maxHealth;
        _cantPinDamagePerSecond = data.CantPinDamagePerSecond;
        OnInitialized?.Invoke(_combatantType);
    }

    #region Pin

    /// <summary>
    /// Mark as pinning. This prevents the thumb from getting stunned due to failed pin attempts.
    /// </summary>
    public void SetAsPinning()
    {
        ThumbState = ThumbState.Pinning;
        _trail.SetActive(false);
        _animator.enabled = true;
        _animator.SetTrigger(_triggerStartPinning);
    }
    
    /// <summary>
    /// Marks the combatant as pinned. While pinned, they can't attack, take damage and their only viable move is to block (escape) if able.
    /// </summary>
    public void SetAsPinned()
    {
        _combatantState = CombatantState.Pinned;
        _animator.enabled = true;
        _trail.SetActive(false);
        _thumbMover.SetEnabled(false);
        _animator.SetTrigger(_triggerStartPinned);
    }
    
    /// <summary>
    /// The player is no longer pinned, either because they escaped or because the opponent stopped pinning
    /// </summary>
    public void StopGettingPinned()
    {
        _thumbMover.SetEnabled(false);

        StartCoroutine(PlayAnimationAndWait(_triggerEndPinning, () =>
        {
            _thumbMover.SetEnabled(true);
            _trail.SetActive(true);
            _animator.enabled = false;
            
            if (_combatantState == CombatantState.Pinned)
            {
                _combatantState = CombatantState.Normal;
            }
        }));
    }

    /// <summary>
    /// The player stopped pinning. They will now be vulnerable to being stunned if they continue to hold the pin position.
    /// </summary>
    public void SetAsNoLongerPinning()
    {
        _thumbMover.SetEnabled(false);

        StartCoroutine(PlayAnimationAndWait(_triggerEndPinning, () =>
        {
            _animator.enabled = false;
            _trail.SetActive(true);
            _thumbMover.SetEnabled(true);

            if (ThumbState == ThumbState.Pinning)
            {
                ThumbState = ThumbState.TryingToPin;
            }
        }));
    }

    private void HandlePinAttempting()
    {
        if (_combatantState == CombatantState.Normal && ThumbState == ThumbState.TryingToPin)
        {
            // Damage player for the straing of trying to pin while they can't
            float damage = _cantPinDamagePerSecond * Time.fixedDeltaTime;
            Debug.Log($"Player {_combatantType} is trying to pin while unable, taking {damage} damage.");
            TakeDamage(damage);
        }
    }
    
    private IEnumerator PlayAnimationAndWait(string triggerName, Action onAnimationComplete = null)
    {
        _animator.enabled = true;
        _animator.SetTrigger(triggerName);
        
        // Wait for the animation to finish
        float duration = _animator.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(duration);

        onAnimationComplete?.Invoke();
    }

    #endregion


    public void TakeDamage(float damage)
    {
        // Don't hurt dead player
        if (_combatantState == CombatantState.Dead)
        {
            return;
        }
        
        // Sanity check max health
        if (_maxHealth <= 0f)
        {
            throw new InvalidOperationException("Max health must be greater than zero before taking damage.");
        }
        
        _currentHealth -= damage;
        _currentHealth = Mathf.Max(_currentHealth, 0f);
        _healthBarView.UpdateView(_currentHealth/_maxHealth);
        
        if (_currentHealth <= 0f)
        {
            _combatantState = CombatantState.Dead;
            OnDied?.Invoke(_combatantType);
        }
    }

    public Vector2 GetThumbVector()
    {
        // Thumb vector is determined partially by where the thumb's actually been, and what the combatant intends to do.
        Vector2 thumbTipVelocity = _thumbTipVelocityTracker.GetThumbTipVelocity();
        Vector2 intendedDirection = _directionGiver.GetDirectionalVector();
        Vector2 combinedVector = intendedDirection;//(thumbTipVelocity + intendedDirection) / 2f;
        return combinedVector;//(thumbTipVelocity + intendedDirection) / 2f;
    }
    
    private ThumbState GetThumbState(Vector2 thumbVector)
    {
        bool forcefulVector = thumbVector.magnitude >= 0.5f;
        
        if (forcefulVector && VectorUtilities.AreVectorsRoughlyInTheSameDirection(thumbVector, Vector2.down))
        {
            if (_combatantState == CombatantState.Pinned)
            {
                // Not stunned and trying to defend - escape pin
                _thumbMover.SetEnabled(false);
            }
            return ThumbState.Blocking;
        }
        
        if (forcefulVector && VectorUtilities.AreVectorsRoughlyInTheSameDirection(thumbVector, Vector2.up))
        {
            if (ThumbState == ThumbState.Pinning)
            {
                // Ongoing pin
                return ThumbState.Pinning;
            }
            
            return ThumbState.TryingToPin;
        }
        
        return ThumbState.Swiping;
    }

    public ThumbState ThumbState
    {
        get => _thumbState;
        set
        {
            if (_thumbState != value)
            {
                _thumbState = value;
                OnThumbStateChanged?.Invoke(_thumbState);
            }
        }
    }
    
    public CombatantState GetCombatantState()
    {
        return _combatantState;
    }
}