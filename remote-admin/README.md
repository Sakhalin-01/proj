# Remote Admin — MVP architecture

Goal: owner-authorized unattended administration of Windows 10/11 from a browser, without exposing Windows administrative ports to the Internet.

## Components
- Windows agent (C#/.NET): explicit enrollment by administrator; service for connectivity and a user-session helper for desktop capture/input. Signed releases and visible device registration.
- PHP 8.3 web app: accounts, device inventory, session authorization, audit logs; MFA mandatory for remote sessions.
- PostgreSQL: users, devices, enrollment records, sessions, audit events. No passwords or access tokens in source control.
- Signaling and relay service: WebSocket signaling plus WebRTC data/video channels, TURN relay where direct connectivity fails. This is a separate service, not PHP request handling.
- Browser client: device list, session start/stop, video, mouse and keyboard controls.

## Security boundaries
- Enroll only machines owned or administered with permission. Per-device credentials; revoke access remotely.
- Mutual authentication of agent and backend; short-lived session grants; end-to-end encryption where feasible.
- MFA, rate limiting, explicit audit trails and clear active-session indication.
- No public RDP, SMB or agent-control ports. Use TLS and outbound connections.
- Do not implement hidden persistence, credential capture, or stealth remote access.

## Milestones
1. Bootstrap backend and schema; local development via Docker Compose.
2. Agent enrollment and heartbeat (online/offline status), no remote commands.
3. Authenticated browser session and WebRTC signaling.
4. Desktop stream from user session; evaluate UAC and login-screen limitations.
5. Authorized input control, reconnection, device revocation.
6. File transfer and installer signing after security review.

## First development target
An authenticated PHP dashboard listing enrolled Windows devices, with agent heartbeats and an audit log. This is not yet remote desktop.

## Hosting
Deploy backend on VPS when available. Keep current GitHub Pages LAN Control site untouched until migration is approved.
