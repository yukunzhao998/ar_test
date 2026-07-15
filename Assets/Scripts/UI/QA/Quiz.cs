using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.Localization.Settings;

public class Quiz : MonoBehaviour
{
    [Header("Localization")]
    [SerializeField] private string quizTableName = "Q&A";

    [Header("Top")]
    [SerializeField] private Button backButton;

    [Header("Bottom")]
    [SerializeField] private Button previousQuizButton;
    [SerializeField] private TMP_Text currentQuizIndexText;
    [SerializeField] private Button nextQuizButton;

    [Header("Texts")]
    [SerializeField] private TMP_Text animalNameText;
    [SerializeField] private TMP_Text questionText;

    [Header("Options (A-E)")]
    [SerializeField] private Button[] optionButtons;   // 最多 5 个
    [SerializeField] private TMP_Text[] optionTexts;   // 最多 5 个

    [Header("Answer Panel")]
    [SerializeField] private GameObject answerPanel;
    [SerializeField] private TMP_Text correctAnswerText;
    [SerializeField] private TMP_Text explanationText;

    [Header("Optional Colors")]
    [SerializeField] private bool usePendingColor = true;
    [SerializeField] private Color pendingSelectedColor = new Color(0.75f, 0.9f, 1f, 1f);

    private int currentAnimalId;
    private int currentQuestionIndex = 0;
    private Color[] defaultButtonColors;

    private void Start()
    {
        LanguageManager.LoadLocale();

        currentAnimalId = GameManager.Instance.ar_id;

        defaultButtonColors = new Color[optionButtons.Length];
        for (int i = 0; i < optionButtons.Length; i++)
        {
            if (optionButtons[i] != null)
                defaultButtonColors[i] = optionButtons[i].image.color;
        }

        backButton.onClick.AddListener(BackToIndividual);
        previousQuizButton.onClick.AddListener(GoToPreviousQuiz);
        nextQuizButton.onClick.AddListener(GoToNextQuiz);

        for (int i = 0; i < optionButtons.Length; i++)
        {
            int captured = i;
            optionButtons[i].onClick.RemoveAllListeners();
            optionButtons[i].onClick.AddListener(() => OnOptionClicked(captured));
        }

        RefreshUI();
    }

    private void RefreshUI()
    {
        var animalData = QuizMetaBank.Data[currentAnimalId];
        var questionMeta = animalData.questions[currentQuestionIndex];

        currentQuizIndexText.text = (currentQuestionIndex + 1) + "/" + animalData.questions.Length;

        previousQuizButton.interactable = currentQuestionIndex > 0;
        nextQuizButton.interactable = currentQuestionIndex < animalData.questions.Length - 1;

        animalNameText.text = GetLocalized(quizTableName, animalData.animalNameKey);
        questionText.text = GetLocalized(quizTableName, questionMeta.questionKey);

        for (int i = 0; i < optionButtons.Length; i++)
        {
            bool active = i < questionMeta.optionKeys.Length;

            if (optionButtons[i] != null)
                optionButtons[i].gameObject.SetActive(active);

            if (optionTexts[i] != null)
                optionTexts[i].gameObject.SetActive(active);

            if (active && optionTexts[i] != null)
            {
                optionTexts[i].text = GetLocalized(quizTableName, questionMeta.optionKeys[i]);
            }
        }

        UpdateQuestionVisual();
        SaveCurrentAnimalScore();
    }

    private void OnOptionClicked(int optionIndex)
    {
        var questionMeta = QuizMetaBank.Data[currentAnimalId].questions[currentQuestionIndex];
        if (optionIndex >= questionMeta.optionKeys.Length)
            return;

        ToggleSelectedOption(currentAnimalId, currentQuestionIndex, optionIndex);
        UpdateQuestionVisual();
        SaveCurrentAnimalScore();
    }

    private void UpdateQuestionVisual()
    {
        var questionMeta = QuizMetaBank.Data[currentAnimalId].questions[currentQuestionIndex];
        HashSet<int> selectedSet = GetSelectedSet(currentAnimalId, currentQuestionIndex);
        HashSet<int> correctSet = new HashSet<int>(questionMeta.correctIndexes);

        ResetButtonColors();

        bool isReadyToEvaluate = selectedSet.Count >= questionMeta.requiredSelections;

        for (int i = 0; i < optionButtons.Length; i++)
        {
            if (optionButtons[i] == null || !optionButtons[i].gameObject.activeSelf)
                continue;

            if (!selectedSet.Contains(i))
                continue;

            if (!isReadyToEvaluate)
            {
                if (usePendingColor)
                    optionButtons[i].image.color = pendingSelectedColor;
            }
            else
            {
                optionButtons[i].image.color = correctSet.Contains(i) ? Color.green : Color.red;
            }
        }

        if (answerPanel != null)
            answerPanel.SetActive(isReadyToEvaluate);

        if (isReadyToEvaluate)
        {
            correctAnswerText.text = "Correct Answer: " + QuizMetaBank.CorrectAnswerToString(questionMeta.correctIndexes);
            explanationText.text = GetLocalized(quizTableName, questionMeta.explanationKey);
        }
    }

    private void ResetButtonColors()
    {
        for (int i = 0; i < optionButtons.Length; i++)
        {
            if (optionButtons[i] != null)
                optionButtons[i].image.color = defaultButtonColors[i];
        }
    }

    private void ToggleSelectedOption(int animalId, int questionIndex, int optionIndex)
    {
        HashSet<int> selectedSet = GetSelectedSet(animalId, questionIndex);

        if (selectedSet.Contains(optionIndex))
            selectedSet.Remove(optionIndex);
        else
            selectedSet.Add(optionIndex);

        SaveSelectedSet(animalId, questionIndex, selectedSet);
    }

    private HashSet<int> GetSelectedSet(int animalId, int questionIndex)
    {
        string raw = PlayerPrefs.GetString(QuizMetaBank.GetAnswerKey(animalId, questionIndex), "");
        HashSet<int> result = new HashSet<int>();

        if (string.IsNullOrEmpty(raw))
            return result;

        string[] parts = raw.Split(',');
        foreach (string p in parts)
        {
            if (int.TryParse(p, out int value))
                result.Add(value);
        }

        return result;
    }

    private void SaveSelectedSet(int animalId, int questionIndex, HashSet<int> selectedSet)
    {
        List<int> list = new List<int>(selectedSet);
        list.Sort();

        string raw = "";
        for (int i = 0; i < list.Count; i++)
        {
            raw += list[i].ToString();
            if (i < list.Count - 1)
                raw += ",";
        }

        PlayerPrefs.SetString(QuizMetaBank.GetAnswerKey(animalId, questionIndex), raw);
        PlayerPrefs.Save();
    }

    private void SaveCurrentAnimalScore()
    {
        int score = CalculateScoreForAnimal(currentAnimalId);
        PlayerPrefs.SetInt(QuizMetaBank.GetScoreKey(currentAnimalId), score);
        PlayerPrefs.Save();
    }

    public static int CalculateScoreForAnimal(int animalId)
    {
        int score = 0;
        var animalData = QuizMetaBank.Data[animalId];

        for (int q = 0; q < animalData.questions.Length; q++)
        {
            HashSet<int> selectedSet = GetSelectedSetStatic(animalId, q);
            HashSet<int> correctSet = new HashSet<int>(animalData.questions[q].correctIndexes);

            if (AreSetsEqual(selectedSet, correctSet))
                score++;
        }

        return score;
    }

    private static HashSet<int> GetSelectedSetStatic(int animalId, int questionIndex)
    {
        string raw = PlayerPrefs.GetString(QuizMetaBank.GetAnswerKey(animalId, questionIndex), "");
        HashSet<int> result = new HashSet<int>();

        if (string.IsNullOrEmpty(raw))
            return result;

        string[] parts = raw.Split(',');
        foreach (string p in parts)
        {
            if (int.TryParse(p, out int value))
                result.Add(value);
        }

        return result;
    }

    private static bool AreSetsEqual(HashSet<int> a, HashSet<int> b)
    {
        if (a.Count != b.Count)
            return false;

        foreach (int value in a)
        {
            if (!b.Contains(value))
                return false;
        }

        return true;
    }

    private void GoToPreviousQuiz()
    {
        if (currentQuestionIndex <= 0)
            return;

        currentQuestionIndex--;
        RefreshUI();
    }

    private void GoToNextQuiz()
    {
        int total = QuizMetaBank.Data[currentAnimalId].questions.Length;
        if (currentQuestionIndex >= total - 1)
            return;

        currentQuestionIndex++;
        RefreshUI();
    }

    private void BackToIndividual()
    {
        SceneManager.LoadScene("Individual");
    }

    private string GetLocalized(string tableName, string entryKey)
    {
        return LocalizationSettings.StringDatabase.GetLocalizedString(tableName, entryKey);
    }
}