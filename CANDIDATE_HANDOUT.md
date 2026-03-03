# Candidate Handout – OfflineBugFix (MAUI Reminders)

## What you’re working on

This repo contains a small .NET MAUI **Reminders** app implemented with an **offline-first** architecture:

- UI (XAML page) → ViewModel → Service → Repository → local SQLite database
- The app is intended to work without any network access.

## Your task

The application contains **intentional defects**.

- Find and fix the issues you observe.
- Keep the app offline-first.
- Prefer small, safe changes that improve correctness.

This is not a “feature build” exercise—focus on debugging, reasoning about state, and improving reliability.

## What “done” looks like

A strong solution typically demonstrates:

- Correct CRUD behavior (add / list / update / delete)
- Data persistence that behaves consistently across app restarts
- Stable UI behavior (no random crashes; updates reflect correctly)
- Correct date/time handling (including time zones and selected date/time)
- Clear, maintainable code (good naming, separation of concerns)

## How to run

From the repo root:

- Build everything: `dotnet build OfflineBugFix.sln`

Then run via your IDE (Visual Studio / Rider) on one of:

- Android emulator/device
- iOS simulator
- Mac Catalyst

## App usage

- Add reminders with a title, optional notes, and a due date/time.
- Tap **Reload** to re-query the local database.
- Tap **Done** to toggle completion.
- Tap **Delete** to remove a reminder.

## Constraints

- Stay within the current project; don’t rewrite from scratch.
- Avoid adding unnecessary dependencies.
- Don’t add new screens unless required to fix a bug.

## Optional (nice to show)

If time permits, it’s valuable to:

- Add minimal diagnostics/logging where it helps troubleshooting
- Add a small unit test or two for the data/service layer (only if it’s fast and focused)

## Deliverable

Be prepared to:

- Walk through what you found
- Explain the root cause and the fix
- Describe trade-offs you considered
