# ADR 0001: key architecture decisions

Status: accepted (December 2026)

## Context

Forgotten subscriptions, quiet price rises and free trials that turn into charges drain money without anyone noticing.

## Decisions

- **Blazor WebAssembly standalone.** C# end to end with static hosting and no server.
- **Decimal money.** No floating point in any amount.
- **Dates counted from the first charge.** Month-end subscriptions do not drift.
- **Invariant globalization.** Smaller download; money is formatted by the app.

## Consequences

- It does not read your bank or cards: you type what you pay.
- It is not financial advice.
- Changing the currency changes the symbol only; amounts are not converted.
- Alerts appear when you open the app; there are no push notifications.
- Clearing the browser data deletes your list, so keep a backup.
- The first visit downloads the .NET runtime; later visits work offline.
