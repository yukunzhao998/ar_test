using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class SceneTextUpdater : MonoBehaviour
{
    [SerializeField] private FontTable fontTable;

    //private static bool[] engLastTime = new bool[8]; // 假设有8个场景
    private int sceneIndex;

    private void Start()
    {
        sceneIndex = SceneManager.GetActiveScene().buildIndex; // 获取当前场景的索引
        LanguageManager.LoadLocale();
        UpdateAllTextComponents(LanguageManager.CurrentLocale);
    }

    public void UpdateAllTextComponents(string localeIdentifier)
    {
        TMP_FontAsset selectedFont = null;
        float fontSizeMultiplier = 1.0f; // 默认字体大小倍数
        float lineSpacing = 0f; // 默认行间距

        // 找到对应的字体资产
        foreach (var localeFont in fontTable.localeFonts)
        {
            if (localeFont.localeIdentifier == localeIdentifier)
            {
                selectedFont = localeFont.fontAsset;
                break;
            }
        }

        if (selectedFont != null)
        {
            TextMeshProUGUI[] textComponents = FindObjectsOfType<TextMeshProUGUI>(true);

            if (localeIdentifier == "en")
            {
                    fontSizeMultiplier = 0.5f; // 字体大小调整为中文版的1/2
                    lineSpacing = 50f; // 设置行间距为50
                    foreach (var textComponent in textComponents)
                    {
                        textComponent.font = selectedFont; // 设置字体
                        textComponent.lineSpacing = lineSpacing; // 设置行间距

                        // 检查字体名称并设置特定大小
                        if (textComponent.gameObject.name == "titleJournal" || textComponent.gameObject.name == "titleSettings" || textComponent.gameObject.name == "titleText" || textComponent.gameObject.name == "LanguageText" || textComponent.gameObject.name == "ModeText" || textComponent.gameObject.name == "titleAbout" || textComponent.gameObject.name == "aboutTitleText" || textComponent.gameObject.name == "creditsTitle")
                        {
                            textComponent.fontSize = 88f; // 为特定字体设置特定大小
                        }
                        else if (textComponent.gameObject.name == "titleMap")
                        {
                            textComponent.fontSize = 132f;
                        }
                        else if (textComponent.gameObject.name == "languageText" || textComponent.gameObject.name == "modeText" || textComponent.gameObject.name == "restoreText" || textComponent.gameObject.name == "englishButtonText" || textComponent.gameObject.name == "creditsText1" || textComponent.gameObject.name == "creditsText2")
                        {
                            textComponent.fontSize = 36f;
                        }
                        else if (textComponent.gameObject.name == "languageButtonText" || textComponent.gameObject.name == "notOnIslandButtonText" || textComponent.gameObject.name == "onIslandButtonText" || textComponent.gameObject.name == "restoreButtonText"|| textComponent.gameObject.name == "onIslandButtonText" || textComponent.gameObject.name == "notOnIslandButtonText" || textComponent.gameObject.name == "previousCreditsButtonText" || textComponent.gameObject.name == "nextCreditsButtonText" || textComponent.gameObject.name == "creditsPageNum1" || textComponent.gameObject.name == "creditsPageNum2" || textComponent.gameObject.name == "creditsPageNum3" || textComponent.gameObject.name == "creditsText3" || textComponent.gameObject.name == "aboutText" || textComponent.gameObject.name == "warning_text")
                        {
                            textComponent.fontSize = 24f;
                        }
                        else if (textComponent.gameObject.name == "chineseButtonText" )
                        {
                            textComponent.fontSize = 72f;
                        }
                        else if (textComponent.gameObject.name == "creditsButtonText")
                        {
                            textComponent.fontSize = 32f;
                        }
                        else if (textComponent.gameObject.name == "disclaimerText")
                        {
                            textComponent.fontSize = 20f;
                        }
                        else if (textComponent.gameObject.name == "saveSuccessfulText")
                        {
                            textComponent.lineSpacing = 0f;
                        }
                        else{
                            textComponent.fontSize *= fontSizeMultiplier; // 调整字体大小
                        }

                    }
            }
            else if (localeIdentifier == "zh-HK")
            {
                lineSpacing = 0f; // 设置行间距为50
                foreach (var textComponent in textComponents)
                {
                    textComponent.lineSpacing = lineSpacing; // 设置行间距
                    if (textComponent.gameObject.name == "titleJournal" || textComponent.gameObject.name == "titleSettings" || textComponent.gameObject.name == "titleMap" || textComponent.gameObject.name == "titleText" || textComponent.gameObject.name == "LanguageText" || textComponent.gameObject.name == "ModeText" || textComponent.gameObject.name == "aboutTitleText" || textComponent.gameObject.name == "creditsTitle" || textComponent.gameObject.name == "titleAbout")
                    {
                        textComponent.fontSize = 132f; // 为特定字体设置特定大小
                        textComponent.lineSpacing = lineSpacing; // 设置行间距
                    }
                    else if (textComponent.gameObject.name == "languageText" || textComponent.gameObject.name == "modeText" || textComponent.gameObject.name == "restoreText" || textComponent.gameObject.name == "chineseButtonText" )
                    {
                        textComponent.fontSize = 72f;
                    }
                    else if (textComponent.gameObject.name == "languageButtonText" || textComponent.gameObject.name == "notOnIslandButtonText" || textComponent.gameObject.name == "onIslandButtonText" || textComponent.gameObject.name == "restoreButtonText"|| textComponent.gameObject.name == "onIslandButtonText" || textComponent.gameObject.name == "notOnIslandButtonText" || textComponent.gameObject.name == "creditsButtonText" || textComponent.gameObject.name == "nextCreditsButtonText" || textComponent.gameObject.name == "previousCreditsButtonText")
                    {
                        textComponent.fontSize = 48f;
                    }
                    else if (textComponent.gameObject.name == "englishButtonText" || textComponent.gameObject.name == "creditsPageNum1" || textComponent.gameObject.name == "creditsPageNum2" || textComponent.gameObject.name == "creditsPageNum3" || textComponent.gameObject.name == "aboutText")
                    {
                        textComponent.fontSize = 36f;
                    }
                    else if (textComponent.gameObject.name == "creditsText1" || textComponent.gameObject.name == "creditsText2")
                    {
                        textComponent.fontSize = 36f;
                        textComponent.lineSpacing = 50.0f; // 设置行间距
                    }
                    else if (textComponent.gameObject.name == "creditsText3")
                    {
                        textComponent.fontSize = 28f;
                        textComponent.lineSpacing = 50.0f; // 设置行间距
                    }
                    else if (textComponent.gameObject.name == "disclaimerText")
                    {
                        textComponent.fontSize = 20f;
                        textComponent.lineSpacing = 50.0f; // 设置行间距
                    }
                
                }
            }

        }
    }
}