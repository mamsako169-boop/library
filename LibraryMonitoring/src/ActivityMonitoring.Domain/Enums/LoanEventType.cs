namespace ActivityMonitoring.Domain.Enums;

/// <summary>
/// Тип события книговыдачи (адаптация базового ActivityEvent под учёт библиотеки).
/// </summary>
public enum LoanEventType
{
    /// <summary>Книга выдана читателю.</summary>
    BookIssued = 0,

    /// <summary>Книга возвращена.</summary>
    BookReturned = 1,

    /// <summary>Срок выдачи продлён.</summary>
    LoanExtended = 2,

    /// <summary>Просрочка возврата (критическое событие).</summary>
    LoanOverdue = 3
}
