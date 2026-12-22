# ZeroDrop: user guide

For anyone who pays monthly or yearly services and wants to see what can be cancelled.

## Get the kit

1. Download [zerodrop.zip](https://github.com/lucianodias-eng-suncode/zerodrop/releases/latest/download/zerodrop.zip) and unzip it.
2. You need .NET 8 SDK.

## Run it on your computer

Open a terminal in the unzipped folder:
```bash
bash build.sh
python3 scripts/serve.py
```
Open http://127.0.0.1:8080.

## Use it

Type the name, price, billing cycle and next charge date, then press `Add`. Mark `Free trial` or untick `I still use it` when that is the case.
The top shows the monthly cost and the yearly amount you could stop paying.
`Export CSV` opens in a spreadsheet. `Backup (JSON)` and `Restore backup` move your list to another device.

## Install it

After publishing on an HTTPS address, choose `Install app` or `Add to Home Screen` in the browser menu.

## Publish (optional)

On Cloudflare Pages use the build command `bash build.sh` and the output directory `output/wwwroot`.

## Help

Open an issue at https://github.com/lucianodias-eng-suncode/zerodrop/issues or write to contact@digitalprojects.dev. Do not send personal data.
