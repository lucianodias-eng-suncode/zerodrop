#!/usr/bin/env bash
# Publishes the app to output/wwwroot. Downloads .NET 8 when it is missing (Cloudflare Pages build image).
set -euo pipefail
cd "$(dirname "$0")"
if ! command -v dotnet >/dev/null 2>&1; then
  curl -sSfL https://dot.net/v1/dotnet-install.sh -o /tmp/dotnet-install.sh
  bash /tmp/dotnet-install.sh --channel 8.0 --install-dir "$HOME/.dotnet"
  export PATH="$HOME/.dotnet:$PATH"
fi
dotnet publish src/ZeroDrop.App -c Release -o output
