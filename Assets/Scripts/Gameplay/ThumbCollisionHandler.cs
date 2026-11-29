using System;
using UnityEngine;

/// <summary>
/// The core of the game - where we determine what each thumb was doing, and what should be happening as a result
/// </summary>
public class ThumbCollisionHandler
{
    private CombantantController _combatantOne;
    private CombantantController _combatantTwo;
    private float _clashingDamage;
    private float _pinDamage;
    private event Action <CombantantController, CombantantController> _onPinStarted;
    public ThumbCollisionHandler(CombantantController c1, CombantantController c2, Action<CombantantController, CombantantController> onPinStarted, float clashingDamage = 1f, float pinDamage = 5f)
    {
        _combatantOne = c1;
        _combatantTwo = c2;
        _clashingDamage = clashingDamage;
        _pinDamage = pinDamage;
        _onPinStarted = onPinStarted;
    }

    public void HandleCollisionStart()
    {
        // For COLLISIONS specifically, we're only looking at swipe damage.
        // As such, we only care if the thumbs can be swiped at or not and if one of them is swiping.
        TrySwipe(_combatantOne, _combatantTwo);
        TrySwipe(_combatantTwo, _combatantOne);
    }
    
    public void HandleOngoingCollision()
    {
        // For ONGOING collisions, we're only looking at ongoing pin damage.
        TryPin(_combatantOne, _combatantTwo);
        TryPin(_combatantTwo, _combatantOne);
    }

    private bool TrySwipe(CombantantController potentialAttacker, CombantantController target)
    {
        // First, establish the player intends to swipe and also can swipe.
        if (potentialAttacker.ThumbState != ThumbState.Swiping)
        {
            return false;
        }

        if (potentialAttacker.GetCombatantState() != CombatantState.Normal)
        {
            return false;
        }
        
        // Next, establish the opponent is swipable
        if (target.ThumbState == ThumbState.Pinning || target.ThumbState == ThumbState.TryingToPin)
        {
            return false;
        }
        
        // Swiping possible - perform attack
        target.TakeDamage(_clashingDamage);
        Debug.Log(potentialAttacker.name + " swiped " + target.name + " for " + _clashingDamage + " damage!");
        AudioManager.Instance.PlayHitSound();
        return true;
    }
    
    private bool TryPin(CombantantController potentialPinner, CombantantController target)
    {
        // First, establish the player intends to pin and also can pin.
        if (potentialPinner.ThumbState != ThumbState.Pinning && potentialPinner.ThumbState != ThumbState.TryingToPin)
        {
            return false;
        }

        if (potentialPinner.GetCombatantState() == CombatantState.Dead)
        {
            return false;
        }
        
        // Next, establish the opponent is pinnable
        if (target.ThumbState == ThumbState.Blocking)
        {
            return false;
        }
        
        // Pinning possible
        // First - if this is the first frame of pinning, we need to notify the game that a pin has started.
        if (potentialPinner.ThumbState == ThumbState.TryingToPin)
        {
            _onPinStarted?.Invoke(potentialPinner, target);
        }
        
        // Damage for pin
        target.TakeDamage(_pinDamage);
        Debug.Log(potentialPinner.name + " pinning " + target.name + " for " + _pinDamage + " damage!");
        return true;
    }
}