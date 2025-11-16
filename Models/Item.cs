using SQLite;

namespace MaintenanceMinder.Models;

[Table("Items")]
public class Item
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(250)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? Category { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
