using SQLite;

namespace OfflineBugFix.Models;

[Table("Reminders")]
public sealed class ReminderItem
{
	[PrimaryKey, AutoIncrement]
	public int Id { get; set; }

	[MaxLength(200)]
	public string Title { get; set; } = string.Empty;

	public string? Notes { get; set; }

	public DateTime CreatedAtUtc { get; set; }

	public DateTime? DueAtUtc { get; set; }

	public bool IsCompleted { get; set; }
}
