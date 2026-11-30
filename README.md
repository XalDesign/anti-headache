# Anti Headache

A Dalamud plugin for FFXIV that hides Peloton when it is cast by a player on your list. It only changes what you see and hear; the buff still works.

## Install

1. In game, open `/xlsettings`, go to "Experimental", add this URL under "Custom Plugin Repositories", click `+` and save:

       https://github.com/XalDesign/anti-headache/releases/latest/download/repo.json

2. Open `/xlplugins`, search for "Anti Headache" and install it.
3. Target the player, type `/headache` and click "Add".
4. Tick what you want to hide. Everything is off by default.

## Check that it works

After that player casts Peloton, check the following:

| Check | Expected | If not |
|---|---|---|
| Animation, effect, sound | gone, "Pelotons hidden" in the `/headache` window goes up | is the player on your list? |
| Icon in your status bar and party list | gone, other buffs unchanged | check the "Buff icon" box |
| Flying text and battle log | no Peloton lines | check the "Flying text" box |
| Movement speed | still faster | turn off "Animation, effect and sound" |

If something goes wrong, disable the plugin in `/xlplugins`. Errors are shown in `/xllog`. For a bug report, click "Copy diagnostics" in the `/headache` window; it contains only version, settings and status, no player names or IDs.

Known limit: for up to 35 seconds after the hidden buff was last seen, Peloton texts from other players are hidden too.

## Development

Requires the .NET 10 SDK and the Dalamud libraries (`DALAMUD_HOME` points to their folder):

    dotnet run --project AntiHeadache.SelfTest
    dotnet build AntiHeadache -c Release

To release: update `Version` in `AntiHeadache/AntiHeadache.csproj` and `CHANGELOG.md`, commit, and push a matching tag (version `1.0.0.0` is tag `v1.0.0`). GitHub Actions builds the zip and `repo.json`.
