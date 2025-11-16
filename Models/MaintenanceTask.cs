using SQLite;

namespace MaintenanceMinder.Models;

[Table("MaintenanceTasks")]
public class MaintenanceTask
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int ItemId { get; set; }

    [MaxLength(250)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
