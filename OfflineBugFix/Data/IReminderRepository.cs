using OfflineBugFix.Models;

namespace OfflineBugFix.Data;

public interface IReminderRepository
{
	Task<IReadOnlyList<ReminderItem>> GetAllAsync();
	Task AddAsync(ReminderItem item);
	Task UpdateAsync(ReminderItem item);
	Task DeleteAsync(ReminderItem item);
}
