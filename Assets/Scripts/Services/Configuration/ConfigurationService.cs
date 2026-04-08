using System.Collections.Generic;

/// <summary>
/// Servicio que gestiona la configuración de la aplicación, 
/// almacenada en formato clave => valor
/// </summary>
public class ConfigurationService : IConfigurationService
{
    private Dictionary<string, string> _keyValuePairs = new Dictionary<string, string>();
    public ConfigurationService()
    {
        // Definimos un language por defecto
        _keyValuePairs.TryAdd("language", "es");
    }

    /// <summary>
    /// Devuelve un valor a partir de la clave indicada, o en su 
    /// defecto devuelve el parámetro _default
    /// </summary>
    /// <param name="key"></param>
    /// <param name="_default"></param>
    /// <returns></returns>
    public string Get(string key, string _default = "")
    {
        if (this._keyValuePairs.TryGetValue(key, out var value))
            return value;

        return _default;
    }
}
