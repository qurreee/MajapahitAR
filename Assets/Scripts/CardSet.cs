using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CardSet", menuName = "Scriptable Objects/CardSet")]
public class CardSet : ScriptableObject
{
    public string setName;
    public List<string> requiredCards;
    public GameObject resultPrefab;
}
