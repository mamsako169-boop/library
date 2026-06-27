using ActivityMonitoring.Domain.Enums;

namespace ActivityMonitoring.Application.DTO;

/// <summary>Аналитическая сводка по работе библиотеки.</summary>
public record AnalyticsSummaryDto(
    int TotalEvents,
    IReadOnlyList<EventTypeCountDto> TopEventTypes,
    IReadOnlyList<BookStatsDto> PopularBooks,
    IReadOnlyList<UserActivityDto> TopReaders,
    IReadOnlyList<LoanEventDto> LastOverdueEvents);

/// <summary>Количество событий по типу (для диаграммы).</summary>
public record EventTypeCountDto(LoanEventType Type, int Count);

/// <summary>Статистика по книге: выдачи, возвраты, продления, просрочки.</summary>
public record BookStatsDto(
    string BookTitle,
    int Issued,
    int Returned,
    int Extended,
    int Overdue);

/// <summary>Активность по читателю.</summary>
public record UserActivityDto(int UserId, string UserName, int EventCount);
