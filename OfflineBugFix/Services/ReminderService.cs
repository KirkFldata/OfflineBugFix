using OfflineBugFix.Data;
using OfflineBugFix.Models;

namespace OfflineBugFix.Services;

public sealed class ReminderService : IReminderService
{
	private readonly IReminderRepository _repository;

	public ReminderService(IReminderRepository repository)
	{
		_repository = repository;
	}

	public Task<IReadOnlyList<ReminderItem>> GetAllAsync() => _repository.GetAllAsync();
	public Task AddAsync(ReminderItem item) => _repository.AddAsync(item);
	public Task UpdateAsync(ReminderItem item) => _repository.UpdateAsync(item);
	public Task DeleteAsync(ReminderItem item) => _repository.DeleteAsync(item);
}
