using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements;

public class CardIndividualManager : MonoBehaviour
{
    // ---------------------------------------------------------------
    // Inspector
    // ---------------------------------------------------------------
    [Header("AR")]
    public ARTrackedImageManager imageManager;

    [Header("Card Data")]
    public List<CardData> cardDataList;

    [Header("Content Display")]
    [Tooltip("The single ARContentDisplay prefab instance already placed in the scene.")]
    public ARContentDisplay contentDisplay;

    [Tooltip("How high above the card (in metres) to place the display.")]
    public float displayHeightOffset = 0.1f;

    [Tooltip("How long to show the content before hiding it (seconds).")]
    public float displayDuration = 10f;

    [Tooltip("Cooldown after content hides before a new card can trigger (seconds).")]
    public float cooldownDuration = 2f;

    [Header("UI")]
    public UIDocument uiDocument;

    // ---------------------------------------------------------------
    // Private state
    // ---------------------------------------------------------------
    private readonly Dictionary<string, ARTrackedImage> _trackedImagesByName =
        new Dictionary<string, ARTrackedImage>();

    private ARTrackedImage _activeTrackedImage;   // Card currently being displayed
    private bool _isShowingContent;
    private bool _isOnCooldown;

    private Label _modelTimerLabel;

    // ---------------------------------------------------------------
    // Unity lifecycle
    // ---------------------------------------------------------------

    private void Start()
    {
        if (uiDocument != null)
        {
            var root = uiDocument.rootVisualElement;
            _modelTimerLabel = root.Q<Label>("ModelTimer");
        }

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
        // Keep content anchored to the detected card while displaying
        if (_isShowingContent && _activeTrackedImage != null && contentDisplay != null)
        {
            AnchorToCard(_activeTrackedImage);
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
    }

    private void RegisterCard(ARTrackedImage img)
    {
        if (img.trackingState == TrackingState.Tracking)
        {
            _trackedImagesByName[img.referenceImage.name] = img;
            TryTriggerCard(img);
        }
        else
        {
            _trackedImagesByName.Remove(img.referenceImage.name);
        }
    }

    private void UnregisterCard(ARTrackedImage img)
    {
        _trackedImagesByName.Remove(img.referenceImage.name);
    }

    // ---------------------------------------------------------------
    // Card detection
    // ---------------------------------------------------------------

    private void TryTriggerCard(ARTrackedImage img)
    {
        if (_isShowingContent || _isOnCooldown)
            return;

        // Find matching CardData by reference image name
        CardData matchedCard = cardDataList.Find(c => c.requiredCards == img.referenceImage.name);

        if (matchedCard != null)
            TriggerCard(matchedCard, img);
    }

    private void TriggerCard(CardData card, ARTrackedImage img)
    {
        _activeTrackedImage = img;
        _isShowingContent = true;

        AnchorToCard(img);
        contentDisplay.Display(card);

        float duration = displayDuration;
        if (card.narrationAudio != null)
            duration = Mathf.Max(displayDuration, card.narrationAudio.length);

        StartCoroutine(ContentTimer(duration));
        Debug.Log(duration);
    }

    // ---------------------------------------------------------------
    // Positioning
    // ---------------------------------------------------------------

    private void AnchorToCard(ARTrackedImage img)
    {
        Vector3 targetPos = img.transform.position
                            + img.transform.up * displayHeightOffset;

        contentDisplay.TrackPosition(targetPos, img.transform.rotation);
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

        contentDisplay.Hide();
        _activeTrackedImage = null;
        _isShowingContent = false;

        if (_modelTimerLabel != null)
            _modelTimerLabel.text = "";

        _isOnCooldown = true;
        yield return new WaitForSeconds(cooldownDuration);
        _isOnCooldown = false;
    }
}