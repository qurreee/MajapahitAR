using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class ARContentDisplay : MonoBehaviour
{
    [Header("3D Model")]
    [Tooltip("Empty child gameobject where the model prefab will be spawned above the card")]
    public Transform modelAnchor;

    [Header("UI References")]
    public TextMeshProUGUI cardSetNameText;
    public UnityEngine.UI.Image contentImage;
    public TextMeshProUGUI narrationText;

    [Header("Audio")]
    public AudioSource audioSource;

    //Track teh current spawned model so we can destroy
    private GameObject _spawnedObject;


    [Header("Testing")]
    public CardSetData testSet;
    public CardData testCard;
    /// <summary>
    /// populate and show all available content from cardset
    /// call once when set is complete
    /// </summary>

    public UIDocument UIDocument;

    private void Awake()
    {
        if (UIDocument != null)
        {
            var root = UIDocument.rootVisualElement;
        }

        }

    public void Display(CardSetData set)
    {
        gameObject.SetActive(true);

        Debug.Log($"Display called — image: {set.contentImage}, text: {set.narrationText}, imageComp: {contentImage}, textComp: {narrationText}");
        

        if (cardSetNameText != null)
        {
            cardSetNameText.text = set.setName;
        }
        if ( narrationText != null)
        {
            
            narrationText.text = set.narrationText;
            narrationText.gameObject.SetActive(!string.IsNullOrEmpty(set.narrationText));
        }
        else
        {
            Debug.Log("Narration Text Missing");
        }

        if (contentImage != null)
        {
            bool hasSprite = set.contentImage != null;
            contentImage.sprite = hasSprite ? set.contentImage : null;
            contentImage.gameObject.SetActive(hasSprite);
        }

        foreach (Transform child in modelAnchor)
        {
            Destroy(child.gameObject);
        }
        _spawnedObject = null;

        if (set.modelPrefab != null && modelAnchor != null) {
            _spawnedObject = Instantiate(set.modelPrefab, modelAnchor);
        }
        if (audioSource != null && set.narrationAudio != null)
        {
            audioSource.clip = set.narrationAudio;
            audioSource.Play();
        }
    }

    public void Display(CardData card)
    {
        gameObject.SetActive(true);
        Debug.Log($"Display called — image: {card.contentImage}, text: {card.narrationText}, imageComp: {contentImage}, textComp: {narrationText}");


        if (cardSetNameText != null)
        {
            cardSetNameText.text = card.cardName;
        }

        if (narrationText != null)
        {
            narrationText.text = card.narrationText;
            narrationText.gameObject.SetActive(!string.IsNullOrEmpty(card.narrationText));
        }
        else
        {
            Debug.Log("Narration Text Missing");
        }

        if (contentImage != null)
        {
            bool hasSprite = card.contentImage != null;
            contentImage.sprite = hasSprite ? card.contentImage : null;
            contentImage.gameObject.SetActive(hasSprite);
        }

        foreach (Transform child in modelAnchor)
        {
            Destroy(child.gameObject);
        }
        _spawnedObject = null;

        if (card.modelPrefab != null && modelAnchor != null)
        {
            _spawnedObject = Instantiate(card.modelPrefab, modelAnchor);
        }

        if (audioSource != null && card.narrationAudio != null)
        {
            audioSource.clip = card.narrationAudio;
            audioSource.Play();
        }
    }

    public void Hide()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }

        if (_spawnedObject != null)
        {
            foreach (Transform child in modelAnchor)
            {
                DestroyImmediate(child.gameObject);
            }
            _spawnedObject = null;
        }
        gameObject.SetActive(false);

    }

    public void TrackPosition(Vector3 worldPosition, Quaternion worldRotation)
    {
        transform.position = worldPosition;
        transform.rotation = worldRotation;
    }


    [ContextMenu("Test Display")]
    public void TestDisplay()
    {
        if (testCard != null)
            Display(testCard);
        else
            Debug.LogWarning("Assign a testSet in the Inspector first");
    }

    [ContextMenu("Test Hide")]
    public void TestHide()
    {
        Hide();
    }
}
