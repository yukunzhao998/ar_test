using UnityEngine;
using TMPro;

[CreateAssetMenu(fileName = "FontTable", menuName = "Localization/FontTable")]
public class FontTable : ScriptableObject
{
    public LocaleFont[] localeFonts;

    [System.Serializable]
    public class LocaleFont
    {
        public string localeIdentifier; // 语言标识符，例如 "en", "zh-Hans"
        public TMP_FontAsset fontAsset; // 对应的字体资产
    }
}