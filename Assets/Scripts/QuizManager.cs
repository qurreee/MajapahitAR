using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;


public class QuizManager : MonoBehaviour
{


    [Header("Data")]
    public List<QuizQuestion> questions;

    private static List<int> usedIndices = new List<int>();
    private QuizQuestion currentQuestion;

    //UI TOOLKIT
    private Label questionLabel;
    private Label[] answerLabels;

    private Button revealButton;
    private Button backButton;

    public UIDocument uiDocument;


    private void Awake()
    {
        var root = uiDocument.rootVisualElement;
        questionLabel = root.Q<Label>("Question");
        answerLabels = new Label[4];
        answerLabels[0] = root.Q<Label>("Answer1");
        answerLabels[1] = root.Q<Label>("Answer2");
        answerLabels[2] = root.Q<Label>("Answer3");
        answerLabels[3] = root.Q<Label>("Answer4");

        revealButton = root.Q<Button>("RevealButton");
        backButton = root.Q<Button>("BackButton");

        if (revealButton != null)
            revealButton.clicked += RevealAnswer;

        if (backButton != null)
            backButton.clicked += ReturnToMenu;
    }


    private void Start()
    {
        LoadOneQuestion();
        
    }


    void LoadOneQuestion()
    {
        int index = GetRandomUnusedIndex();

        if (index == -1)
        {
            ShowNoMoreQuestions();
            return;
        }

        currentQuestion = questions[index];

        questionLabel.text = currentQuestion.question;

        for (int i = 0; i < answerLabels.Length; i++)
        {
            answerLabels[i].text = currentQuestion.choices[i];
        }
    }



   int GetRandomUnusedIndex()
    {
        if (usedIndices.Count >= questions.Count)
            return -1;

        int index;

        do
        {
            index = UnityEngine.Random.Range(0, questions.Count);
        }
        while (usedIndices.Contains(index));

        usedIndices.Add(index);
        return index;
    }

    void RevealAnswer()
    {
        int correct = currentQuestion.correctAnswerIndex;

        for (int i = 0; i < answerLabels.Length; i++)
        {
            if (i == correct)
                answerLabels[i].text += " benar";
        }
    }

    void ReturnToMenu()
    {
        SceneManager.LoadScene("MainMenuScene"); // change to your scene name
    }

    void ShowNoMoreQuestions()
    {
        questionLabel.text = "No more questions!";
        foreach (var label in answerLabels)
            label.text = "...";
    }
}
