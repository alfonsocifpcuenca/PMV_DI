using UnityEngine;

public static class Program
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Main()
    {
        // Registramos los servicios necesarios

        // LogService se encarga de gestionar todos los logs de la aplicación
        AppContainer.Register<ILogService>(() => new LogService());

        // ConfigurationService se encarga de gestionar las settings de configuración (key => value)
        AppContainer.Register<IConfigurationService>(() => new ConfigurationService());

        // TranslationService se encarga de leer y servir las traducciones
        AppContainer.Register<ITranslationService>(() =>  new JsonTranslationService());

    }
}
