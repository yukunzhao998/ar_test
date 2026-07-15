using UnityEngine;
using UnityEngine.Localization.Settings;

public static class LanguageManager
{
    public static string CurrentLocale { get; private set; } = "zh-HK"; // 默认语言

    public static void SetLocale(string localeIdentifier)
    {
        CurrentLocale = localeIdentifier;
        PlayerPrefs.SetString("Locale", localeIdentifier);
        PlayerPrefs.Save();

        // 更新 Unity 的 LocalizationSettings
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale(localeIdentifier);
    }

    public static void LoadLocale()
    {
        if (PlayerPrefs.HasKey("Locale"))
        {
            CurrentLocale = PlayerPrefs.GetString("Locale");
        }
        else
        {
            CurrentLocale = "zh-HK"; // 默认语言
            SetLocale(CurrentLocale);
        }

        // 更新 Unity 的 LocalizationSettings
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale(CurrentLocale);
    }
}