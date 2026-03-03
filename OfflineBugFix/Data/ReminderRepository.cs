using OfflineBugFix.Models;

namespace OfflineBugFix.Data;

public sealed class ReminderRepository : IReminderRepository
{
	private readonly ReminderDatabase _database;

	public ReminderRepository(ReminderDatabase database)
	{
		_database = database;
		_ = _database.InitializeAsync();
	}

	public async Task<IReadOnlyList<ReminderItem>> GetAllAsync()
	{
		var rows = await _database.Connection.Table<ReminderItem>().ToListAsync();

		// Sort based on string representation of the date.
		return rows
			.OrderBy(r => r.DueAtUtc?.ToString())
			.ToList();
	}

	public Task AddAsync(ReminderItem item)
		=> _database.Connection.InsertAsync(item);

	public Task UpdateAsync(ReminderItem item)
		=> _database.Connection.InsertAsync(item);

	public Task DeleteAsync(ReminderItem item)
		=> _database.Connection.DeleteAllAsync<ReminderItem>();
}
