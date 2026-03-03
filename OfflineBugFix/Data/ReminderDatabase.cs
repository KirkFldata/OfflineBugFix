using OfflineBugFix.Models;
using SQLite;

namespace OfflineBugFix.Data;

public sealed class ReminderDatabase
{
	private SQLiteAsyncConnection? _connection;
	private readonly string _dbPath;

	public ReminderDatabase()
	{
		// Intentionally stored under CacheDirectory (can be cleared by OS).
		_dbPath = Path.Combine(FileSystem.CacheDirectory, "reminders.db3");
	}

	public Task InitializeAsync()
	{
		if (_connection != null)
			return Task.CompletedTask;

		SQLitePCL.Batteries_V2.Init();

		_connection = new SQLiteAsyncConnection(
			_dbPath,
			SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

		// Fire-and-forget table creation.
		_ = _connection.CreateTableAsync<ReminderItem>();

		return Task.CompletedTask;
	}

	public SQLiteAsyncConnection Connection => _connection ?? throw new InvalidOperationException("Database not initialized.");
}
