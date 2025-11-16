using SQLite;

namespace MaintenanceMinder.Models;

[Table("LogEntries")]
public class LogEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int TaskId { get; set; }

    public DateTime CompletedAt { get; set; } = DateTime.Now;

    public int? UsageAtCompletion { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
