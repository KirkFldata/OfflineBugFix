# Instructor notes – 10 seeded bugs

This file lists the 10 intentional bugs currently seeded in the codebase, with reproduction hints. It’s meant for interviewers.

## Bug list (10)

1) **DB stored in cache**
   - Symptom: reminders may disappear between runs.
   - Where: `OfflineBugFix/Data/ReminderDatabase.cs` uses `FileSystem.CacheDirectory`.

2) **Table creation is not awaited**
   - Symptom: first launch may throw or show empty list due to missing table timing.
   - Where: `ReminderDatabase.InitializeAsync()` calls `CreateTableAsync` fire-and-forget.

3) **DB init is fire-and-forget from repository**
   - Symptom: operations can run before initialization is complete.
   - Where: `OfflineBugFix/Data/ReminderRepository.cs` constructor.

4) **Incorrect ordering of reminders**
   - Symptom: reminders sort strangely by due date.
   - Where: `ReminderRepository.GetAllAsync()` orders by `DueAtUtc?.ToString()`.

5) **Update uses Insert**
   - Symptom: toggling completion may create duplicates / not actually update the row.
   - Where: `ReminderRepository.UpdateAsync()` uses `InsertAsync`.

6) **Delete deletes everything**
   - Symptom: deleting a single reminder wipes the whole table.
   - Where: `ReminderRepository.DeleteAsync()` calls `DeleteAllAsync<ReminderItem>()`.

7) **Background thread updates ObservableCollection**
   - Symptom: intermittent UI exceptions/crashes on some platforms, or UI not updating reliably.
   - Where: `OfflineBugFix/ViewModels/MainPageViewModel.cs` `Load()` uses `Task.Run` and updates `Reminders`.

8) **Selected due date is ignored**
   - Symptom: due date always uses “today” even if user picks another day.
   - Where: `MainPageViewModel.AddAsync()` sets `due = DateTime.Today.Add(NewDueTime)`.

9) **UTC field stored as local time**
   - Symptom: timestamps drift / inconsistent display across time zones.
   - Where: `MainPageViewModel.AddAsync()` sets `CreatedAtUtc = DateTime.Now`.

10) **Title input isn’t validated/normalized**
   - Symptom: blank/whitespace titles can be added; title may not clear after adding.
   - Where: `MainPageViewModel.AddAsync()` uses `Title = NewTitle` with no trimming/validation and does not reset `NewTitle`.
