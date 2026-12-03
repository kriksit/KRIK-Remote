# KRIK-Remote manual test plan

This checklist applies to the local-only consent demonstration. It does not test or authorize remote access.

## Before testing
- Use a Windows 10/11 x64 computer.
- Download the latest `KRIK-Remote-Windows-x64` artifact from a successful GitHub Actions run.
- Extract the ZIP and manually launch `KrikRemote.exe`.

## Manual checks
1. Launch the application. A clearly branded KRIK-Remote permission window appears immediately, before the demo window.
2. Confirm the dialog clearly explains that this build only starts a local demonstration and does not provide remote control.
3. Choose **Deny**. The application exits; no demo session starts.
4. Launch again and choose **Allow**. The main demo window opens and visibly displays **DEMO SESSION ACTIVE — local UI only**.
5. Click **End demo**. Status returns to **not connected** and the activity log records the end.
6. From the main window, click **Request permission** and choose **Deny**. No new session starts.
7. Close the main window while a demo is active. The session ends on application shutdown.
8. Launch again. No previous session should be active.

## Scope boundary
The application is a local UI demonstration only. It must not add hidden startup, stealth, remote command execution, keylogging, credential collection, screen capture, network listeners, or file transfer.
