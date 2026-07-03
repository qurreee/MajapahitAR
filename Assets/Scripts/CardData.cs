using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CardData", menuName = "Scriptable Objects/CardData")]
public class CardData : ScriptableObject
{
    public string cardName;
    public string requiredCards;


    [TextArea(5, 10)]
    public string narrationText;
    [Header("Visual")]
    public Sprite contentImage;
    public GameObject modelPrefab;
    [Header("Audio")]
    public AudioClip narrationAudio;
}
