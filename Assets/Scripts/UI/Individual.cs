using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Individual : MonoBehaviour
{
    [SerializeField] public Button mapButton;
    [SerializeField] public Button journalButton;
    [SerializeField] public Button learnButton;
    [SerializeField] public Button ARDisplayButton;
    [SerializeField] public Button quizButton;
    [SerializeField] public Button quizResultButton;
    [SerializeField] public Button nextAnimalButton;
    [SerializeField] public Button previousAnimalButton;
    [SerializeField] private GameObject popupPanel; // 提示未解锁动物的面板
    [SerializeField] private GameObject safetyWarningPanel; // 安全警告面板
    [SerializeField] private Button closeButton;
    [SerializeField] private Button acknowledgeButton; // 确认按钮
    [SerializeField] private Button noReminderButton; // 不再提醒按钮
    [SerializeField] private Button cancelButton; // 取消按钮

    public GameObject mudskipper;
    public GameObject crab;
    public GameObject frog;
    public GameObject owl;
    public GameObject bird;

    private GameObject[] animalList; 
    private bool isNotOnIsland;

    void Start()
    {
        animalList = new GameObject[] { mudskipper, crab, frog, owl, bird }; 
        for (int i = 0; i < animalList.Length; i++)
        {
            animalList[i].SetActive(false);
        }
        animalList[GameManager.Instance.ar_id].SetActive(true);

        mapButton.onClick.AddListener(map);
        journalButton.onClick.AddListener(Journal);
        learnButton.onClick.AddListener(Learn);
        ARDisplayButton.onClick.AddListener(ShowSafetyWarning); // 显示安全警告
        quizButton.onClick.AddListener(Quiz);
        quizResultButton.onClick.AddListener(QuizResult);
        nextAnimalButton.onClick.AddListener(nextAnimal);
        previousAnimalButton.onClick.AddListener(previousAnimal);
        closeButton.onClick.AddListener(ClosePopup);

        acknowledgeButton.onClick.AddListener(AcknowledgeWarning); // 确认按钮逻辑
        noReminderButton.onClick.AddListener(NoReminder); // 不再提醒按钮逻辑
        cancelButton.onClick.AddListener(ClosePopup); // 取消按钮逻辑

        LoadState();
    }

    private void ShowSafetyWarning()
    {
        if (GameManager.Instance.hasAcknowledged)
        {
            SceneManager.LoadScene("ARDisplay");
        }
        else
        {
            safetyWarningPanel.SetActive(true); // 显示安全警告面板
        }
    }

    private void AcknowledgeWarning()
    {
        safetyWarningPanel.SetActive(false); // 关闭安全警告面板
        SceneManager.LoadScene("ARDisplay"); // 进入 ARDisplay 场景
    }

    private void NoReminder()
    {
        GameManager.Instance.hasAcknowledged = true;
        PlayerPrefs.SetInt("hasAcknowledged", 1); // 保存状态
        PlayerPrefs.Save();
        safetyWarningPanel.SetActive(false); // 关闭安全警告面板
        SceneManager.LoadScene("ARDisplay"); // 进入 ARDisplay 场景
    }

    private void map()
    {
        if (isNotOnIsland)
        {
            SceneManager.LoadScene("NotOnIslandMap");
        }
        else
        {
            SceneManager.LoadScene("OnIslandMap");
        }
    }

    public void menu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void Journal()
    {
        SceneManager.LoadScene("JournalPage1");
    }

    public void Learn()
    {
        SceneManager.LoadScene("Learn");
    }

    public void nextAnimal()
    {
        if (!unlockedMoreThanOne(GameManager.Instance.unlocked))
        {
            popupPanel.SetActive(true);
            return; 
        }

        animalList[GameManager.Instance.ar_id].SetActive(false);
        int nextIndex = GameManager.Instance.ar_id; 
        do
        {
            nextIndex++; 
            if (nextIndex >= animalList.Length) 
            {
                nextIndex = 0;
            }
        } while (!GameManager.Instance.unlocked[nextIndex]); 

        GameManager.Instance.ar_id = nextIndex;
        animalList[nextIndex].SetActive(true);
    }

    public void previousAnimal()
    {
        if (!unlockedMoreThanOne(GameManager.Instance.unlocked))
        {
            popupPanel.SetActive(true);
            return;
        }

        animalList[GameManager.Instance.ar_id].SetActive(false);
        int previousIndex = GameManager.Instance.ar_id; 
        do
        {
            previousIndex--; 
            if (previousIndex < 0) 
            {
                previousIndex = animalList.Length - 1;
            }
        } while (!GameManager.Instance.unlocked[previousIndex]); 

        GameManager.Instance.ar_id = previousIndex;
        animalList[previousIndex].SetActive(true);
    }

    public bool unlockedMoreThanOne(bool[] boolArray)
    {
        int trueCount = 0; 

        foreach (bool value in boolArray)
        {
            if (value) 
            {
                trueCount++; 
            }
        }

        return trueCount > 1;
    }

    private void ClosePopup()
    {
        popupPanel.SetActive(false);
        safetyWarningPanel.SetActive(false); // 关闭安全警告面板
    }

    private void LoadState()
    {
        if (PlayerPrefs.HasKey("IsNotOnIsland"))
        {
            isNotOnIsland = PlayerPrefs.GetInt("IsNotOnIsland") == 1;
        }
        else
        {
            isNotOnIsland = false; 
        }

        // 加载用户是否已确认的状态
        GameManager.Instance.hasAcknowledged = PlayerPrefs.GetInt("hasAcknowledged", 0) == 1;
    }

    public void Quiz(){
        SceneManager.LoadScene("Quiz");
    }

    public void QuizResult(){
        SceneManager.LoadScene("QuizResult");
    }
}