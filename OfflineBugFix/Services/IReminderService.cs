using OfflineBugFix.Models;

namespace OfflineBugFix.Services;

public interface IReminderService
{
	Task<IReadOnlyList<ReminderItem>> GetAllAsync();
	Task AddAsync(ReminderItem item);
	Task UpdateAsync(ReminderItem item);
	Task DeleteAsync(ReminderItem item);
}
