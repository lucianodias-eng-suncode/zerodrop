# ZeroDrop

**Documents, English · Português · Français:** [Project brief](zerodrop-dec-2026.pdf) · [User manual](docs/zerodrop-manual-dec-2026.pdf) · [Quick guide](docs/zerodrop-quick-guide-dec-2026.pdf)

**Find the money leaking through your subscriptions. An offline Blazor WebAssembly PWA in C#.**

[![CI](https://github.com/lucianodias-eng-suncode/zerodrop/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/lucianodias-eng-suncode/zerodrop/actions/workflows/ci.yml) [![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

> **MVP kit:** [download the zip](https://github.com/lucianodias-eng-suncode/zerodrop/releases/latest/download/zerodrop.zip) · **[User guide](docs/USER-GUIDE.md)**

## Overview

- **Problem:** Forgotten subscriptions, quiet price rises and free trials that turn into charges drain money without anyone noticing.
- **Solution:** List each subscription once. ZeroDrop adds up the real yearly cost, warns about trials ending, price rises and unused items, and exports CSV or JSON. Everything stays on the device.
- **Evidence:** Core tests cover exact decimal arithmetic, month-end and leap-day dates, hostile input, damaged backups and spreadsheet formula injection. A browser test runs the published app on Android (Chromium) and iPhone (WebKit) profiles.

## Architecture

```mermaid
flowchart LR
  U[Browser] --> A[Blazor UI]
  A --> C[ZeroDrop.Core rules]
  A <--> S[(localStorage)]
  A --> E[CSV / JSON export]
  W[Service worker] -. offline .-> A
```

## Quick start

Requires .NET 8 SDK.

```bash
bash build.sh
python3 scripts/serve.py
```

## Languages

English (default), Brazilian Portuguese and French, picked from the browser language and changeable on screen. The Portuguese and French texts have not been reviewed by a second native speaker.

## Tests

```bash
dotnet run --project tests/ZeroDrop.Tests
```

## Limits

- It does not read your bank or cards: you type what you pay.
- It is not financial advice.
- Changing the currency changes the symbol only; amounts are not converted.
- Alerts appear when you open the app; there are no push notifications.
- Clearing the browser data deletes your list, so keep a backup.
- The first visit downloads the .NET runtime; later visits work offline.

## Verify the download

```bash
gh attestation verify zerodrop.zip --repo lucianodias-eng-suncode/zerodrop
```

## About

SUN CODE .dev Solutions. A free, technological and educational project, open to dialogue: contact@digitalprojects.dev. Provided as is, under the MIT license.
