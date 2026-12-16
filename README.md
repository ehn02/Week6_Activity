# Butial Week 6 | Course roster

The starting solution was empty. This standalone example uses Windows SQLite and creates its own tables from the embedded schema.sql on first launch. No separate database server or default account is needed.

## Run

On Windows x64 with the .NET 10 SDK and desktop workload, open Butial_Week6.slnx and run Roster, or use `dotnet run --project Roster.csproj`. Enter a username and a password of at least 12 characters, click Create account, re-enter the password and sign in. Add a fictional student and course. Each account sees its own rows.

On this workstation the locally compiled copy can also be started in PowerShell from the repository with

```powershell
& "$env:ProgramFiles\Microsoft Visual Studio\18\Community\dotnet\net10.0\runtime\dotnet.exe" .\bin\Roster.dll
```

## Verification record | 16 December 2026

Run `dotnet run --project Roster.csproj -- --check` with the SDK or append `--check` to the local command above. Checks.cs uses a temporary directory and random credentials and removes the test files.

- Passed on the local optimized DLL using the bundled runtime. Registration, valid login, wrong password, unknown username, account isolation, database reopen, comma and embedded quote escaping, sample log write, dialog close cancellation, sign-in button, Add student button and course recall passed. The log sample was generated directly by the check.
- Source review found bound user inputs, fixed schema statements and no embedded account credentials. Salt and hash are binary. The salt lets the app repeat the same derivation for one account while giving different accounts independent hashes. Both login failures use the same message to avoid identifying registered names.
- Part A reproduced by replaying the split and formatting. See [spoken briefing](Patch.md).
- Release publish attempted with Visual Studio MSBuild and the Folder profile. MSB4236 prevented setup generation. The SDK download endpoint was unreachable here. Excel, physical X, installed launch and update checks remain pending.

## ClickOnce lab and screen share

1. In Visual Studio Installer add .NET desktop development, .NET 10 SDK and ClickOnce publishing. Open Publish and review Properties/PublishProfiles/Folder.pubxml. Confirm Release, win-x64, framework-dependent, offline availability, version 1.0.0.0 and signing instructions. Use a stable folder for installation and updates. Verify setup.exe, the .application manifest and Application Files.
2. On a new Windows account with the desktop runtime, copy only the publish folder to a permanent location. Run setup.exe. Close login with X and verify exit. Relaunch from Start, register, try a wrong password and an unknown name, then sign in. Add `Reyes, "Jo"` and a course. Reopen to confirm both persist. Repeat the entry to trigger a failed save. Inspect %APPDATA%\ButialRoster for the course text file and events.log. User files live outside the installation so updates can retain them.
3. Export CSV and open in Excel. Verify two headers and the complete name in one cell. If regional settings differ, import as UTF-8 with comma delimiter and record that issue.
4. Change the title, set project Version to 1.0.1 and ApplicationVersion to 1.0.1.0. Publish again and refresh the same installation source. Launch from Start and record whether an update was offered or applied before startup. Verify the new title and saved data.
5. For screen share prepare the repository, installer folder, installed app, redacted log and [maintenance plan](Maintenance.md). Demonstrate steps 2–3 and the version, then explain priority, the pilot and republishing the last good code with a higher version.

| Test | Expected | Actual / date / issue |
|---|---|---|
| Clean account | Setup and Start menu launch | Pending SDK |
| Installed save and error | Course restored and failure logged | Pending install |
| Excel | Name stays in one cell | Pending |
| Upgrade | Updated title and retained rows | Pending second publish |
