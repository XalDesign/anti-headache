#!/usr/bin/env bash
# Builds dist/ from the release build: the plugin zip and the list Dalamud reads (repo.json).
# The version comes from the built manifest, so AntiHeadache.csproj is its only source.
set -euo pipefail
out=AntiHeadache/bin/Release/AntiHeadache
zip_url=https://github.com/XalDesign/anti-headache/releases/latest/download/AntiHeadache.zip
mkdir -p dist
cp "$out/latest.zip" dist/AntiHeadache.zip
jq --arg url "$zip_url" --arg now "$(date +%s)" \
  '[. + {DownloadLinkInstall: $url, DownloadLinkUpdate: $url, DownloadLinkTesting: $url, LastUpdate: $now, IsHide: false}]' \
  "$out/AntiHeadache.json" > dist/repo.json
