using System.Globalization;
using System.Text;
using ActivityMonitoring.Application.Interfaces;
using ActivityMonitoring.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ActivityMonitoring.Infrastructure.Reports;

/// <summary>
/// Формирование CSV-отчёта по событиям книговыдачи.
/// В отчёт добавлена колонка BookTitle (новое поле адаптации).
/// </summary>
public class CsvReportService : IReportService
{
    private readonly AppDbContext _db;
    public CsvReportService(AppDbContext db) => _db = db;

    public async Task<byte[]> BuildEventsCsvAsync(CancellationToken ct = default)
    {
        var rows = await _db.LoanEvents
            .Include(e => e.User)
            .AsNoTracking()
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync(ct);

        var sb = new StringBuilder();
        sb.AppendLine("Id;UserName;BookTitle;EventType;Severity;CreatedAt;Source");

        foreach (var e in rows)
        {
            string user = Escape(e.User?.UserName ?? string.Empty);
            string book = Escape(e.BookTitle);
            string created = e.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            sb.AppendLine($"{e.Id};{user};{book};{e.EventType};{e.Severity};{created};{Escape(e.Source)}");
        }

        var preamble = Encoding.UTF8.GetPreamble();
        var body = Encoding.UTF8.GetBytes(sb.ToString());
        return preamble.Concat(body).ToArray();
    }

    private static string Escape(string value)
    {
        if (value.Contains(';') || value.Contains('"') || value.Contains('\n'))
            return $"\"{value.Replace("\"", "\"\"")}\"";
        return value;
    }
}
