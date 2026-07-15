using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.Localization.Settings;

public class QuizResult : MonoBehaviour
{
    [Header("Localization")]
    [SerializeField] private string quizTableName = "Q&A";

    [Header("UI")]
    [SerializeField] private Button backButton;
    [SerializeField] private TMP_Text animalNameText;
    [SerializeField] private TMP_Text scoreText;

    private void Start()
    {
        LanguageManager.LoadLocale();

        backButton.onClick.AddListener(BackToIndividual);
        RefreshUI();
    }

    private void RefreshUI()
    {
        int animalId = GameManager.Instance.ar_id;
        int score = PlayerPrefs.GetInt(QuizMetaBank.GetScoreKey(animalId), 0);
        int total = QuizMetaBank.Data[animalId].questions.Length;

        animalNameText.text = LocalizationSettings.StringDatabase.GetLocalizedString(
            quizTableName,
            QuizMetaBank.Data[animalId].animalNameKey
        );

        scoreText.text = score + "/" + total;
    }

    private void BackToIndividual()
    {
        SceneManager.LoadScene("Individual");
    }
}