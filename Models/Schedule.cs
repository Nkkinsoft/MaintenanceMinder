using SQLite;

namespace MaintenanceMinder.Models;

[Table("Schedules")]
public class Schedule
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int TaskId { get; set; }

    public string ScheduleType { get; set; } = "TimeBased"; // TimeBased or UsageBased

    public int? TimeInterval { get; set; }

    public string? TimeIntervalUnit { get; set; } // days, weeks, months, years

    public int? UsageInterval { get; set; }

    public string? UsageUnit { get; set; }

    public DateTime? LastCompletedAt { get; set; }

    public int? LastCompletedUsage { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
