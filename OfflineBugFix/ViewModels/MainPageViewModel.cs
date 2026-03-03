using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OfflineBugFix.Models;
using OfflineBugFix.Services;

namespace OfflineBugFix.ViewModels;

public partial class MainPageViewModel : ObservableObject
{
	private readonly IReminderService _reminderService;

	public ObservableCollection<ReminderItem> Reminders { get; } = new();

	[ObservableProperty]
	private string newTitle = string.Empty;

	[ObservableProperty]
	private string? newNotes;

	[ObservableProperty]
	private DateTime newDueDate = DateTime.Today;

	[ObservableProperty]
	private TimeSpan newDueTime = TimeSpan.Zero;

	public MainPageViewModel(IReminderService reminderService)
	{
		_reminderService = reminderService;
	}

	[RelayCommand]
	private void Load()
	{
		// Load on a background thread and update collection from there.
		Task.Run(async () =>
		{
			var items = await _reminderService.GetAllAsync();
			Reminders.Clear();
			foreach (var item in items)
				Reminders.Add(item);
		});
	}

	[RelayCommand]
	private async Task AddAsync()
	{
		var due = DateTime.Today.Add(NewDueTime);

		var item = new ReminderItem
		{
			Title = NewTitle,
			Notes = NewNotes,
			CreatedAtUtc = DateTime.Now,
			DueAtUtc = due,
			IsCompleted = false,
		};

		await _reminderService.AddAsync(item);

		Reminders.Insert(0, item);
		NewNotes = string.Empty;
	}

	[RelayCommand]
	private async Task ToggleCompletedAsync(ReminderItem item)
	{
		item.IsCompleted = !item.IsCompleted;
		await _reminderService.UpdateAsync(item);
	}

	[RelayCommand]
	private async Task DeleteAsync(ReminderItem item)
	{
		await _reminderService.DeleteAsync(item);
		Reminders.Remove(item);
	}
}
