using System;
using UnityEngine;

[Serializable]
public class EndgameVisualsConfig
{
    [SerializeField] private Sprite _endgameSprite;
    [SerializeField] private string _text;
    
    public Sprite EndgameSprite => _endgameSprite;
    public string Text => _text;
}