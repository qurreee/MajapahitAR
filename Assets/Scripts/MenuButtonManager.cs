using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MenuButtonManager : MonoBehaviour
{
    public UIDocument uIDocument;
    private Button IndButton;
    private Button SetButton;
    private Button QuizButton;

    private void Start()
    {
        var root = uIDocument.rootVisualElement;
        IndButton = root.Q<Button>("GoToIndCam");
        SetButton = root.Q<Button>("GoToSetCam");
        QuizButton = root.Q<Button>("GoToQuiz");

        if (QuizButton != null)
        {
            QuizButton.clicked += gotoQuiz;
        }
        if (IndButton != null)
        {
            IndButton.clicked += gotoIndScene;
        }
        if (SetButton != null)
        {
            SetButton.clicked += gotoSetScene;
        }

    }

    void gotoQuiz()
    {
        SceneManager.LoadScene("QuizScene");
    }
    void gotoIndScene()
    {
        SceneManager.LoadScene("IndividualScanScene");
    }
    void gotoSetScene()
    {
        SceneManager.LoadScene("SetScanScene");
    }
}


