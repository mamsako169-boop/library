using ActivityMonitoring.Application.Interfaces;
using ActivityMonitoring.Domain.Entities;
using ActivityMonitoring.Domain.Enums;
using ActivityMonitoring.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ActivityMonitoring.Infrastructure.Generators;

/// <summary>
/// Генератор тестовой нагрузки: создаёт случайные события книговыдачи
/// по реальным названиям книг и типам событий, чтобы наполнить базу для аналитики.
/// </summary>
public class EventGeneratorService : IEventGeneratorService
{
    private static readonly string[] Books =
    {
        "Война и мир", "Преступление и наказание", "Мастер и Маргарита",
        "Чистый код", "C# 12 и .NET 8", "Алгоритмы. Построение и анализ",
        "1984", "三体 (Задача трёх тел)", "Совершенный код"
    };

    private static readonly LoanEventType[] Types =
    {
        LoanEventType.BookIssued, LoanEventType.BookIssued, LoanEventType.BookIssued,
        LoanEventType.BookReturned, LoanEventType.BookReturned,
        LoanEventType.LoanExtended, LoanEventType.LoanOverdue
    }; // выдача и возврат встречаются чаще

    private readonly AppDbContext _db;
    private readonly IAnalyticsService _analytics;
    private readonly ILogger<EventGeneratorService> _logger;

    public EventGeneratorService(AppDbContext db, IAnalyticsService analytics, ILogger<EventGeneratorService> logger)
    {
        _db = db;
        _analytics = analytics;
        _logger = logger;
    }

    public async Task<int> GenerateAsync(int count, CancellationToken ct = default)
    {
        if (count < 1) count = 1;
        if (count > 10_000) count = 10_000;

        var userIds = await _db.Users.Select(u => u.Id).ToListAsync(ct);
        if (userIds.Count == 0)
            throw new InvalidOperationException("Нет пользователей в базе. Сначала выполните миграции и сидинг.");

        var rnd = Random.Shared;
        var batch = new List<LoanEvent>(count);

        for (int i = 0; i < count; i++)
        {
            var type = Types[rnd.Next(Types.Length)];
            batch.Add(new LoanEvent
            {
                UserId = userIds[rnd.Next(userIds.Count)],
                BookTitle = Books[rnd.Next(Books.Length)],
                EventType = type,
                Severity = type switch
                {
                    LoanEventType.LoanOverdue => EventSeverity.Critical,
                    LoanEventType.LoanExtended => EventSeverity.Warning,
                    _ => EventSeverity.Normal
                },
                Source = "generator",
                CreatedAt = DateTime.UtcNow.AddMinutes(-rnd.Next(0, 60 * 24 * 30)) // за последний месяц
            });
        }

        await _db.LoanEvents.AddRangeAsync(batch, ct);
        await _db.SaveChangesAsync(ct);
        _analytics.InvalidateCache();

        _logger.LogInformation("Сгенерировано {Count} событий книговыдачи.", count);
        return count;
    }
}
