using UnityEngine;
using UnityEngine.XR.ARFoundation;
using System.Collections.Generic;
using UnityEngine.XR.ARSubsystems;
using TMPro;
using UnityEngine.UIElements;
using System.Collections;

public class CardSetManager : MonoBehaviour
{
    [Header("AR")]
    public ARTrackedImageManager imageManager;

    [Header("Card Sets")]
    public List<CardSet> cardSets;

    //DetecedCards
    HashSet<string> detectedCards = new HashSet<string>();

    private GameObject spawnedObject;
    public TextMeshProUGUI debugText;

    public UIDocument uiDocument;
    private Label cardListLabel;
    private Label cardCountLabel;
    private Label modelTimerLable;


    bool isOnCooldown = false;
    bool wasSetCompleted = false;

    private void Start()
    {
        var root = uiDocument.rootVisualElement;
        cardListLabel = root.Q<Label>("CardList");
        cardCountLabel = root.Q<Label>("CardCount");
        modelTimerLable = root.Q<Label>("ModelTimer");
    }
    void OnEnable()
    {
        imageManager.trackedImagesChanged += OnTrackedImagesChanged;
        spawnedObject = null;
    }

    void OnDisable()
    {
        imageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (var img in args.added){
            UpdateCard(img);
        }
        foreach (var img in args.updated)
        {
            UpdateCard(img);
        }
        foreach (var img in args.removed)
        {
            detectedCards.Remove(img.referenceImage.name);
        }
        CheckSets();
    }

    void UpdateCard(ARTrackedImage img)
    {
        string name = img.referenceImage.name;

        if (img.trackingState == TrackingState.Tracking)
        {
            detectedCards.Add(name);

        }
        else
        {
            detectedCards.Remove(name);

        }

        UpdateDebugUI();
    }

    void CheckSets()
    {
        foreach (var set in cardSets)
        {
            bool isComplete = IsSetCompleted(set);

            if (isComplete && !wasSetCompleted)
            {
                SpawnSet(set);
                wasSetCompleted = true;
            }
            else if (!isComplete)
            {
                wasSetCompleted = false;
            }
        }
    }

    bool IsSetCompleted(CardSet set)
    {
        foreach(var card in set.requiredCards)
        {
            if (!detectedCards.Contains(card))
             return false;
        }
        return true;
    }

    void SpawnSet(CardSet set)
    {
        if (spawnedObject != null || isOnCooldown)
            return;

        cardListLabel.text += set.setName;

        spawnedObject = Instantiate(set.resultPrefab);
        spawnedObject.transform.SetParent(UnityEngine.Camera.main.transform);
        spawnedObject.transform.localPosition = new Vector3(0, 0, 5f);
        spawnedObject.transform.localRotation = Quaternion.identity;

        StartCoroutine(ModelTimer(10f));
    }


    void UpdateDebugUI()
    {
        // Card List
        string listText = "Detected Cards:\n";

        foreach (var card in detectedCards)
        {
            listText += "- " + card + "\n";
        }

        cardListLabel.text = listText;

        // Card Count
        cardCountLabel.text = detectedCards.Count.ToString();
    }

    IEnumerator ModelTimer(float duration)
    {
        float timeLeft = duration;

        while (timeLeft > 0)
        {
            modelTimerLable.text = "Time: " + Mathf.Ceil(timeLeft);
            timeLeft -= Time.deltaTime;
            yield return null;
        }

        Destroy(spawnedObject);
        spawnedObject = null;

        modelTimerLable.text = "";

        // Start cooldown
        isOnCooldown = true;
        yield return new WaitForSeconds(2f); // adjust
        isOnCooldown = false;
    }
}
