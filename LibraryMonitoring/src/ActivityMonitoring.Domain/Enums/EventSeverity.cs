namespace ActivityMonitoring.Domain.Enums;

/// <summary>
/// Важность события. Для библиотеки: обычная операция — Normal,
/// продление — Warning, просрочка — Critical (попадает в "последние критические события").
/// </summary>
public enum EventSeverity
{
    Normal = 0,
    Warning = 1,
    Critical = 2
}
