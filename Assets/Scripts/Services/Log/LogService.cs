using UnityEngine;

/// <summary>
/// Servicio para gestionar los logs de la aplicación
/// </summary>
public class LogService : ILogService
{
    public void Add<T>(string message)
    {
        Debug.Log($"[{typeof(T).Name}] {message}");
    }
}
