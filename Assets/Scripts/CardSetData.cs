using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CardSetData", menuName = "Scriptable Objects/CardSet")]
public class CardSetData : ScriptableObject
{
    public string setName;
    public List<string> requiredCards;


    [TextArea(5, 10)]
    public string narrationText;
    [Header("Visual")]
    public Sprite contentImage;
    public GameObject modelPrefab;
    [Header("Audio")]
    public AudioClip narrationAudio;
}
