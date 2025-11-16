using SQLite;

namespace MaintenanceMinder.Models;

[Table("Reminders")]
public class Reminder
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int TaskId { get; set; }

    public DateTime NextDueAt { get; set; }

    public int? NextDueUsage { get; set; }

    public bool IsDismissed { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
