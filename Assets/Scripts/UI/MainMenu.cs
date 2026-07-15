using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour 
{ 
    [SerializeField] public Button mapButton; 
    [SerializeField] public Button journalButton; 
    [SerializeField] public Button settingsButton;
    [SerializeField] public Button aboutButton;
    [SerializeField] public GameObject settingsPopup;
    [SerializeField] public GameObject aboutPopup;
    [SerializeField] public GameObject creditsPopup1;
    [SerializeField] public GameObject creditsPopup2;
    [SerializeField] public GameObject creditsPopup3;
    [SerializeField] public GameObject modePopup; 
    [SerializeField] public GameObject languagePopup; 
    [SerializeField] public Button closeSettingsButton; 
    [SerializeField] public Button modeButtonOnIsland; 
    [SerializeField] public Button modeButtonNotOnIsland; 
    [SerializeField] public Button languageButton;
    [SerializeField] public Button creditsButton;
    [SerializeField] public Button closeModeButton; 
    [SerializeField] public Button closeLanguageButton;
    [SerializeField] public Button closeAboutButton;
    [SerializeField] public Button closeCreditsButton1;
    [SerializeField] public Button closeCreditsButton2;
    [SerializeField] public Button closeCreditsButton3;
    [SerializeField] public Button previousCreditsButton1;
    [SerializeField] public Button nextCreditsButton1;
    [SerializeField] public Button previousCreditsButton2;
    [SerializeField] public Button nextCreditsButton2;
    [SerializeField] public Button previousCreditsButton3;
    [SerializeField] public Button nextCreditsButton3;
    [SerializeField] public Button onIslandButton; 
    [SerializeField] public Button notOnIslandButton; 
    [SerializeField] public Button chineseButton; 
    [SerializeField] public Button englishButton;
    [SerializeField] public Button resetButton;
    [SerializeField] public GameObject dimmingMask1; 
    [SerializeField] public GameObject dimmingMask2;

    private bool isNotOnIsland;

    void Start()
    {
        mapButton.onClick.AddListener(Map);
        journalButton.onClick.AddListener(Journal);
        settingsButton.onClick.AddListener(OpenSettingsPopup);
        aboutButton.onClick.AddListener(OpenAboutPopup);
        closeSettingsButton.onClick.AddListener(CloseSettingsPopup);
        closeAboutButton.onClick.AddListener(CloseAboutPopup);

        modeButtonOnIsland.onClick.AddListener(OpenModePopup);
        modeButtonNotOnIsland.onClick.AddListener(OpenModePopup);
        languageButton.onClick.AddListener(OpenLanguagePopup);
        creditsButton.onClick.AddListener(OpenCreditsPopup);
        closeModeButton.onClick.AddListener(CloseModePopup);
        closeLanguageButton.onClick.AddListener(CloseLanguagePopup);
        closeCreditsButton1.onClick.AddListener(closeCredits1);
        closeCreditsButton2.onClick.AddListener(closeCredits2);
        closeCreditsButton3.onClick.AddListener(closeCredits3);
        resetButton.onClick.AddListener(OnResetButtonClick);
        previousCreditsButton1.onClick.AddListener(previousCredits1);
        nextCreditsButton1.onClick.AddListener(nextCredits1);
        previousCreditsButton2.onClick.AddListener(previousCredits2);
        nextCreditsButton2.onClick.AddListener(nextCredits2);
        previousCreditsButton3.onClick.AddListener(previousCredits3);
        nextCreditsButton3.onClick.AddListener(nextCredits3);

        onIslandButton.onClick.AddListener(SetOnIsland);
        notOnIslandButton.onClick.AddListener(SetNotOnIsland);
        chineseButton.onClick.AddListener(() => SetLanguage("zh-HK"));
        englishButton.onClick.AddListener(() => SetLanguage("en"));

        LoadState();
        UpdateModeButtons();
        UpdateModeButtonImages();
        UpdateLanguageButtonImages();

        dimmingMask1.SetActive(false);
        dimmingMask2.SetActive(false);
    }

    public void Map()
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

    public void Journal()
    {
        SceneManager.LoadScene("JournalPage1");
    }

    private void OpenSettingsPopup()
    {
        dimmingMask1.SetActive(true);
        settingsPopup.SetActive(true);
    }


    private void OpenAboutPopup()
    {
        dimmingMask1.SetActive(true);
        aboutPopup.SetActive(true);
    }

    private void CloseSettingsPopup()
    {
        dimmingMask1.SetActive(false);
        settingsPopup.SetActive(false);
    }

    private void CloseAboutPopup()
    {
        dimmingMask1.SetActive(false);
        aboutPopup.SetActive(false);
    }

    private void OpenModePopup()
    {
        dimmingMask1.SetActive(false);
        dimmingMask2.SetActive(true);
        modePopup.SetActive(true);
    }

    private void CloseModePopup()
    {
        dimmingMask2.SetActive(false);
        dimmingMask1.SetActive(true);
        modePopup.SetActive(false);
    }

    private void OpenLanguagePopup()
    {
        dimmingMask1.SetActive(false);
        dimmingMask2.SetActive(true);
        languagePopup.SetActive(true);
    }

    private void CloseLanguagePopup()
    {
        dimmingMask2.SetActive(false);
        dimmingMask1.SetActive(true);
        languagePopup.SetActive(false);
    }

    private void OpenCreditsPopup()
    {
        creditsPopup1.SetActive(true);
    }

    private void closeCredits1()
    {
        creditsPopup1.SetActive(false);
    }

    private void closeCredits2()
    {
        creditsPopup2.SetActive(false);
    }

    private void closeCredits3()
    {
        creditsPopup3.SetActive(false);
    }

    private void previousCredits1()
    {
        creditsPopup1.SetActive(false);
        creditsPopup3.SetActive(true);
    }

    private void nextCredits1()
    {
        creditsPopup1.SetActive(false);
        creditsPopup2.SetActive(true);
    }

        private void previousCredits2()
    {
        creditsPopup2.SetActive(false);
        creditsPopup1.SetActive(true);
    }

    private void nextCredits2()
    {
        creditsPopup2.SetActive(false);
        creditsPopup3.SetActive(true);
    }

        private void previousCredits3()
    {
        creditsPopup3.SetActive(false);
        creditsPopup2.SetActive(true);
    }

    private void nextCredits3()
    {
        creditsPopup3.SetActive(false);
        creditsPopup1.SetActive(true);
    }

    private void SetOnIsland()
    {
        isNotOnIsland = false;
        SaveState();
        UpdateModeButtons();
        UpdateModeButtonImages();
    }

    private void SetNotOnIsland()
    {
        isNotOnIsland = true;
        SaveState();
        UpdateModeButtons();
        UpdateModeButtonImages();
    }

    private void UpdateModeButtons()
    {
        modeButtonOnIsland.gameObject.SetActive(!isNotOnIsland);
        modeButtonNotOnIsland.gameObject.SetActive(isNotOnIsland);
    }

    private void UpdateModeButtonImages()
    {
        Sprite selectedSprite = Resources.Load<Sprite>("UI/SETTINGS/SELECTED_BUTTON_V1");
        Sprite unselectedSprite = Resources.Load<Sprite>("UI/SETTINGS/UNSELECTED_BUTTON_V1");

        onIslandButton.GetComponent<Image>().sprite = isNotOnIsland ? unselectedSprite : selectedSprite;
        notOnIslandButton.GetComponent<Image>().sprite = isNotOnIsland ? selectedSprite : unselectedSprite;
    }

    private void SetLanguage(string localeIdentifier)
    {
        LanguageManager.SetLocale(localeIdentifier);

        // 获取 SceneTextUpdater 的实例并调用 UpdateAllTextComponents
        SceneTextUpdater textUpdater = FindObjectOfType<SceneTextUpdater>();
        if (textUpdater != null)
        {
            textUpdater.UpdateAllTextComponents(localeIdentifier);
        }

        UpdateLanguageButtonImages();
    }

    private void UpdateLanguageButtonImages()
    {
        Sprite selectedSprite = Resources.Load<Sprite>("UI/SETTINGS/SELECTED_BUTTON_V1");
        Sprite unselectedSprite = Resources.Load<Sprite>("UI/SETTINGS/UNSELECTED_BUTTON_V1");

        bool isChinese = LanguageManager.CurrentLocale == "zh-HK";

        chineseButton.GetComponent<Image>().sprite = isChinese ? selectedSprite : unselectedSprite;
        englishButton.GetComponent<Image>().sprite = isChinese ? unselectedSprite : selectedSprite;
    }

    private void SaveState()
    {
        PlayerPrefs.SetInt("IsNotOnIsland", isNotOnIsland ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void LoadState()
    {
        if (PlayerPrefs.HasKey("IsNotOnIsland"))
        {
            isNotOnIsland = PlayerPrefs.GetInt("IsNotOnIsland") == 1;
        }
        else
        {
            isNotOnIsland = false; // 默认设置为 false
        }

        LanguageManager.LoadLocale();
    }

    private void OnResetButtonClick()
    {
        // 调用 GameManager 的重置方法
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetUnlockedStates();
        }
    }

}