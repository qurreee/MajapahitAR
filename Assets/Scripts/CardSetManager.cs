using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UIElements;

public class CardSetManager : MonoBehaviour
{
    // ---------------------------------------------------------------
    // Inspector
    // ---------------------------------------------------------------
    [Header("AR")]
    public ARTrackedImageManager imageManager;

    [Header("Card Sets")]
    public List<CardSetData> cardSets;

    [Header("Content Display")]
    [Tooltip("The single ARContentDisplay prefab instance already placed in the scene.")]
    public ARContentDisplay contentDisplay;

    [Tooltip("How high above the middle card (in metres) to place the display.")]
    public float displayHeightOffset = 0.1f;

    [Tooltip("How long to show the content before hiding it (seconds).")]
    public float displayDuration = 10f;

    [Tooltip("Cooldown after content hides before a new set can trigger (seconds).")]
    public float cooldownDuration = 2f;

    [Header("UI")]
    public UIDocument uiDocument;

    // ---------------------------------------------------------------
    // Private state
    // ---------------------------------------------------------------

    // All cards currently being tracked (by reference image name)
    private readonly HashSet<string> _detectedCards = new HashSet<string>();

    // Map from reference image name → the live ARTrackedImage, so we can read its pose
    private readonly Dictionary<string, ARTrackedImage> _trackedImagesByName =
        new Dictionary<string, ARTrackedImage>();

    private CardSetData _activeSet;        // Set currently being displayed
    private bool _isShowingContent;    // True while the timer coroutine is running
    private bool _isOnCooldown;        // True during the post-hide cooldown

    // UI Toolkit labels
    private Label _cardListLabel;
    private Label _cardCountLabel;
    private Label _modelTimerLabel;

    // ---------------------------------------------------------------
    // Unity lifecycle
    // ---------------------------------------------------------------

    private void Start()
    {
        if (uiDocument != null)
        {
            var root = uiDocument.rootVisualElement;
            _cardListLabel = root.Q<Label>("CardList");
            _cardCountLabel = root.Q<Label>("CardCount");
            _modelTimerLabel = root.Q<Label>("ModelTimer");
        }

        // Make sure the display starts hidden
        if (contentDisplay != null)
            contentDisplay.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        imageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    private void OnDisable()
    {
        imageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    private void Update()
    {
        // While content is visible, keep it anchored to the middle card in case
        // the user moves their phone (the card pose updates each frame).
        if (_isShowingContent && _activeSet != null && contentDisplay != null)
        {
            TryAnchorToMiddleCard(_activeSet);
        }
    }

    // ---------------------------------------------------------------
    // AR tracking callbacks
    // ---------------------------------------------------------------

    private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (var img in args.added) RegisterCard(img);
        foreach (var img in args.updated) RegisterCard(img);
        foreach (var img in args.removed) UnregisterCard(img);

        if (_detectedCards.Count >=3)
        {
            CheckSets();
        }
        
        UpdateDebugUI();
    }

    private void RegisterCard(ARTrackedImage img)
    {
        string cardName = img.referenceImage.name;

        if (img.trackingState == TrackingState.Tracking)
        {
            _detectedCards.Add(cardName);
            _trackedImagesByName[cardName] = img;
        }
        else
        {
            _detectedCards.Remove(cardName);
            _trackedImagesByName.Remove(cardName);
        }
    }

    private void UnregisterCard(ARTrackedImage img)
    {
        string cardName = img.referenceImage.name;
        _detectedCards.Remove(cardName);
        _trackedImagesByName.Remove(cardName);
    }

    // ---------------------------------------------------------------
    // Set detection
    // ---------------------------------------------------------------

    private void CheckSets()
    {
        // Do nothing if content is already showing or we're in cooldown
        if (_isShowingContent || _isOnCooldown)
            return;

        foreach (var set in cardSets)
        {
            if (IsSetComplete(set))
            {
                TriggerSet(set);
                return; // one at a time — stop after the first match
            }
        }
    }

    private bool IsSetComplete(CardSetData set)
    {
        foreach (var card in set.requiredCards)
        {
            if (!_detectedCards.Contains(card))
                return false;
        }
        return true;
    }

    private void TriggerSet(CardSetData set)
    {
        _activeSet = set;
        _isShowingContent = true;

        // Position the display on the middle card before making it visible
        TryAnchorToMiddleCard(set);

        contentDisplay.Display(set);
        float duration = displayDuration;
        if (set.narrationAudio != null)
            duration = Mathf.Max(displayDuration, set.narrationAudio.length);


        StartCoroutine(ContentTimer(displayDuration));
    }

    // ---------------------------------------------------------------
    // Positioning
    // ---------------------------------------------------------------

    /// <summary>
    /// Moves contentDisplay to sit above requiredCards[1] (the middle card).
    /// Falls back to index 0 if the set has fewer than 2 cards.
    /// </summary>
    private void TryAnchorToMiddleCard(CardSetData set)
    {
        if (set.requiredCards == null || set.requiredCards.Count == 0)
            return;

        // Pick middle card name: index 1 if available, otherwise index 0
        int middleIndex = set.requiredCards.Count > 1 ? 1 : 0;
        string middleCardName = set.requiredCards[middleIndex];

        if (_trackedImagesByName.TryGetValue(middleCardName, out ARTrackedImage trackedImage))
        {
            Vector3 targetPos = trackedImage.transform.position
                                + trackedImage.transform.up * displayHeightOffset;

            // Face the same direction as the card (flat on the table = facing up)
            contentDisplay.TrackPosition(targetPos, trackedImage.transform.rotation);
        }
        // If the middle card is no longer tracked (out of frame), content stays where it
        // was last placed — this satisfies "content stays until timer ends".
    }

    // ---------------------------------------------------------------
    // Timer coroutine
    // ---------------------------------------------------------------

    private IEnumerator ContentTimer(float duration)
    {
        float timeLeft = duration;

        while (timeLeft > 0f)
        {
            if (_modelTimerLabel != null)
                _modelTimerLabel.text = "Time: " + Mathf.CeilToInt(timeLeft);

            timeLeft -= Time.deltaTime;
            yield return null;
        }

        // Hide content
        contentDisplay.Hide();
        _activeSet = null;
        _isShowingContent = false;

        if (_modelTimerLabel != null)
            _modelTimerLabel.text = "";

        // Cooldown so the same set doesn't instantly re-trigger
        _isOnCooldown = true;
        yield return new WaitForSeconds(cooldownDuration);
        _isOnCooldown = false;
    }

    // ---------------------------------------------------------------
    // Debug UI
    // ---------------------------------------------------------------

    private void UpdateDebugUI()
    {
        if (_cardListLabel != null)
        {
            string listText = "Detected Cards:\n";
            foreach (var card in _detectedCards)
                listText += "- " + card + "\n";
            _cardListLabel.text = listText;
        }

        if (_cardCountLabel != null)
            _cardCountLabel.text = _detectedCards.Count.ToString();
    }
}