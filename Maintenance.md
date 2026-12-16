# Course roster maintenance plan

## Release history

16 December 2026 • 1.0.0 candidate. Initial WinForms roster with local registration, login, student entry, last course recall, CSV export and diagnostics. Compiled and exercised with bundled Roslyn and the Visual Studio .NET 10 runtime. ClickOnce publication is blocked by missing SDK (MSB4236). No installed release yet.

## How users get updates

The proposed x64 Release build requires the .NET 10 Windows Desktop Runtime. Keep the complete publish folder in a stable location, install from setup.exe and retain that location for updates. The Folder profile requests offline access and a foreground update check before launch. Raise the four-part publish version manually on each release. Confirm the source and update behavior on the test account before distribution.

## Reporting a problem

Send a private message to the project maintainer through the class channel. Include the title-bar version, Windows version, time, steps, expected and actual outcome and a redacted log excerpt. Use fictional student data. Never send credentials or the database.

## Priority

I will acknowledge suspected data loss, unauthorized access or a login outage within two hours, pause rollout and provide containment guidance the same day. I will triage broken exports or settings within one school day and review cosmetic issues weekly.

## Patch procedure

1. Reproduce with synthetic records and capture a failing check. Trace the operation from the form to storage. Open separate issues for unrelated findings.
2. Branch from the released tag. Make the smallest correction, review parameter binding and log contents, and run the checks in README plus a regression case.
3. Close all instances. Back up the entire user data directory to restricted storage and verify a copy opens. Archive the previous publish folder and Git tag.
4. Raise product and publish versions, tag the reviewed commit and publish Release to staging. Check signing per instructor guidance. Test fresh install and upgrade before replacing the distribution files. Watch the pilot for one day.

## Rollback

Stop rollout on lost records, failed sign-in or corrupt exports. Save current data first. Rebuild the last good tag with a higher ClickOnce version under the same application identity and signing key. Test it against a copy of current data, publish to the same location and verify login, row count and export. If a schema change prevents rollback, reconcile newer records against the verified backup before restoring with the owner's approval. For the first release, withdraw the installer and preserve user files until corrected.

## Monitoring

I will review redacted reports daily for the first week and weekly thereafter. %APPDATA%\ButialRoster\events.log contains local timestamps with offset, severity, product version, operation and username for failed logins and saves. Look for repeated failures after upgrades. Never log passwords, salts, hashes or student rows. A blocked folder can prevent logging and trigger a warning.

## Known risks and owners

- Build maintainer — install the missing SDK and ClickOnce tools, confirm signing, then verify install and update. The current profile is unsigned for practice.
- Tester — check CSV in Excel under the target regional settings. Automated checks cover the file contents only.
- Data owner — restrict access to the Windows profile and exported files. SQLite data is local and unencrypted. Users sharing one Windows account can access the underlying file.
- Maintainer — review duplicate names in one course before real use. The current uniqueness rule can reject two different students with identical names.
