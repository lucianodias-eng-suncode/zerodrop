# Security

## Reporting a vulnerability

Report it privately to contact@digitalprojects.dev. Please include the steps to reproduce, the affected commit and the impact you see. Do not open a public issue first. Reports are answered in good faith. There is no bug bounty program.

## Supported versions

Only the latest commit on `main` is maintained.

## Scope

In scope: The code in `src/`, `build.sh` and `scripts/`.

Out of scope (documented limits, not vulnerabilities):

- It does not read your bank or cards: you type what you pay.
- It is not financial advice.
- Changing the currency changes the symbol only; amounts are not converted.
- Alerts appear when you open the app; there are no push notifications.
- Clearing the browser data deletes your list, so keep a backup.
- The first visit downloads the .NET runtime; later visits work offline.

## Design

No account, no server, no analytics. Strict Content-Security-Policy, user text rendered as text only, CSV formula characters neutralised, backups validated row by row.
