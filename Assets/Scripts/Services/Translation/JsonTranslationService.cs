using System;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Servicio para gestionar las traducciones a partir de un JSON
/// </summary>
public class JsonTranslationService : ITranslationService
{
    // Objeto para inyectar IConfigurationService
    private readonly IConfigurationService _configurationService;
    private readonly ILogService _logService;

    // Diccionario para almacenar las traducciones con acceso mas eficiente
    private Dictionary<string, string> translationsDictionary = new Dictionary<string, string>();

    public JsonTranslationService()
    {
        // Inyectamos los servicios necesarios
        this._configurationService = AppContainer.Get<IConfigurationService>();
        this._logService = AppContainer.Get<ILogService>();

        // Cambiamos el idioma
        this.ChangeLanguage(this._configurationService.Get("language", "es"));
    }

    public void ChangeLanguage(string language)
    {
        // Cargamos el idioma
        try
        {
            UnityEngine.TextAsset contentJson = Resources.Load<UnityEngine.TextAsset>($"i18n/{language}");
            TranslationsDto translationsDTO = JsonUtility.FromJson<TranslationsDto>(contentJson.text);

            this.translationsDictionary = this.ConvertToDictionary(translationsDTO.translations);

            this._logService.Add<JsonTranslationService>($"Cambiamos el language a `{language}`");
        }
        catch (Exception ex)
        {
            this._logService.Add<JsonTranslationService>($"Error al cargar el resource {language} en `/i18n`");
            this._logService.Add<JsonTranslationService>(ex.Message + ex.InnerException + ex.StackTrace);
        }
    }

    public string Get(string key)
    {
        if (!this.translationsDictionary.TryGetValue(key, out string value))
            return key;

        return value;
    }

    private Dictionary<string, string> ConvertToDictionary(List<TranslateItemDto> translations)
    {
        Dictionary<string, string> result = new Dictionary<string, string>();
        foreach (var translation in translations)
        {
            if (!result.TryAdd(translation.key, translation.value))
            {
                this._logService.Add<JsonTranslationService>($"`{translation.key}` está duplicada");
            }
        }

        return result;
    }

}
