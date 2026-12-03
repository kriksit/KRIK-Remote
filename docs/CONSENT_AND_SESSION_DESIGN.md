# Consent-first session design

## Before a session
1. The local Windows user opens KRIK-Remote visibly.
2. The app explains the exact capabilities requested.
3. The local user explicitly approves the specific session.
4. The helper identity and session status are shown.

## During a session
- Keep a persistent, unmistakable active-session indicator.
- Provide a prominent End Session action.
- Never disguise the process as a Windows component.
- Never collect passwords, browser data, or unrelated files.
- No unattended access in the initial prototype.

## Initial prototype
The first version is a local-only UI demonstration: consent screen, session status, active-session indicator, and end-session action. It has no network listener, remote shell, hidden persistence, or remote-control channel. Networked features require a separate security review and must preserve explicit, revocable consent.
