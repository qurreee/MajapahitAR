using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainUIManager : MonoBehaviour
{
    public UIDocument uiDocument;

    private Button quizButton;

    private void Start()
    {
        var root = uiDocument.rootVisualElement;
        quizButton = root.Q<Button>("QuizButton");
        if (quizButton != null )
        {
            quizButton.clicked += gotoQuiz;
        }
    }

    void gotoQuiz()
    {
        SceneManager.LoadScene("QuizScene");
    }
}
