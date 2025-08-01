
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class LanguageManager
{
  
    public static string fallbackLanguage = "en_US";
    //private string currentLanguage = "";

   // private static ASignal onChangeLanguage;
    public static string currentLanguage
    {
        get { return PlayerPrefs.GetString("currentLanguage", ""); }
        set { PlayerPrefs.SetString("currentLanguage", value); }
    }

    public static string currentLanguageCode
    {
        get { return PlayerPrefs.GetString("currentLanguageCode", "en"); }
        set { PlayerPrefs.SetString("currentLanguageCode", value); }
    }

    static Dictionary<string, Dictionary<string, string>> translations = new Dictionary<string, Dictionary<string, string>>() {
        { "English", EnUS.enUS },
        { "French", FrenchFr.frenchFr },
        { "Arabic", ArabicSa.arabicSa }
    };

    public static void AwakeLanguageManager()
    {
        

        if (!PlayerPrefs.HasKey("currentLanguage"))
        {
            currentLanguage = GetSystemLanguage().ToString();
            currentLanguageCode = GetLanguageCode(GetSystemLanguage());
        }


        if (!translations.ContainsKey(currentLanguage))
        {
            currentLanguage = fallbackLanguage;
        }

       // onChangeLanguage = Signals.Get<OnLanguageChange>();

    }

    public static void SetLanguage(SystemLanguage languageCode)
    {
        if (translations.ContainsKey(languageCode.ToString()))
        {
            currentLanguage = languageCode.ToString();
            currentLanguageCode = GetLanguageCode(languageCode);
        }
        else
        {
            Debug.LogWarningFormat("Language code {0} not found, falling back to {1}", languageCode, fallbackLanguage);
            currentLanguage = fallbackLanguage;
        }

      //  onChangeLanguage.Dispatch();
    }

    public static string GetTranslation(string key)
    {
        if (translations.ContainsKey(currentLanguage) && translations[currentLanguage].ContainsKey(key))
        {
            return translations[currentLanguage][key];
        }
        else
        {
            Debug.LogWarningFormat("Translation for key {0} not found in language {1}", key, currentLanguage);
            return key;
        }

    }

    private static SystemLanguage GetSystemLanguage()
    {
        if (Application.systemLanguage != SystemLanguage.English || Application.systemLanguage != SystemLanguage.French || Application.systemLanguage != SystemLanguage.German || Application.systemLanguage != SystemLanguage.Spanish)
        {
            return SystemLanguage.English;
        }
        else
        {
            return Application.systemLanguage;
            
        }

        //return SystemLanguage.Arabic;
    }

    private static readonly Dictionary<SystemLanguage, string> languageCodeMap =
        new Dictionary<SystemLanguage, string>()
        {
            { SystemLanguage.Afrikaans, "af" },
            { SystemLanguage.Arabic, "ar" },
            { SystemLanguage.Basque, "eu" },
            { SystemLanguage.Belarusian, "be" },
            { SystemLanguage.Bulgarian, "bg" },
            { SystemLanguage.Catalan, "ca" },
            { SystemLanguage.French, "fr" },

        };

    public static string GetLanguageCode(SystemLanguage systemLanguage)
    {
        if (languageCodeMap.TryGetValue(systemLanguage, out string languageCode))
        {
            return languageCode;
        }
        else
        {
            // Handle cases where the system language is not in the map
            Debug.LogWarning($"Language code not found for SystemLanguage: {systemLanguage}");
            return "en"; // Or a default language code
        }
    }

}
