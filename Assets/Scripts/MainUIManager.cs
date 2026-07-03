using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainUIManager : MonoBehaviour
{
    public UIDocument uiDocument;

    private Button backButton;

    private void Start()
    {
        var root = uiDocument.rootVisualElement;
        backButton = root.Q<Button>("BackButton");
        if (backButton != null )
        {
            backButton.clicked += goBack;
        }
    }

    void goBack()
    {
        SceneManager.LoadScene("MainMenuScene");
    }
}
