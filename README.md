# OfflineBugFix – Reminder App (Offline-First)

A tiny .NET MAUI Reminder app built around an **offline-first** architecture:

- UI (MainPage) → ViewModel → Service → Repository → local SQLite database
- No network calls required

## Goal

This repo is intended as a candidate exercise.

- The app contains **exactly 10 intentionally-seeded bugs** (logic/runtime issues).
- The task for candidates is to find and fix those bugs.

If you’re an interviewer, see `INSTRUCTOR_BUGS.md` for the authoritative list and how to reproduce each issue.

## Run

From the repo root:

- `dotnet build OfflineBugFix.sln`
- Run from Visual Studio / Rider, or:
  - `dotnet build OfflineBugFix/OfflineBugFix.csproj -f net9.0-maccatalyst`
  - `dotnet build OfflineBugFix/OfflineBugFix.csproj -f net9.0-android`

## App usage

- Add reminders with a title, optional notes, and a due date/time.
- Tap **Reload** to re-query the local database.
- Tap **Done** to toggle completion.
- Tap **Delete** to remove a reminder.
