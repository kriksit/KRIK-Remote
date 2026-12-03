# KRIK-Remote manual test plan

This checklist applies to the local-only consent demonstration. It does not test or authorize remote access.

## Before testing
- Use a Windows 10/11 x64 computer.
- Download the latest `KRIK-Remote-Windows-x64` artifact from a successful GitHub Actions run.
- Extract the ZIP and launch `KrikRemote.exe`.

## Manual checks
1. On first launch, status reads **not connected** and **Start local demo** is disabled.
2. Check the consent box. **Start local demo** becomes enabled.
3. Start the demo. The status visibly says **DEMO SESSION ACTIVE — local UI only** and the activity log records the start.
4. Click **End session**. Status returns to **not connected** and the log records the end.
5. Start again, then uncheck consent. The demo must end immediately and the log must say consent was withdrawn.
6. Start again, then close the application. Closing the window ends the demo session.
7. Launch again. No previous session should be active.

## Scope boundary
The application is a local UI demonstration only. It must not add hidden startup, stealth, remote command execution, keylogging, credential collection, screen capture, network listeners, or file transfer.
