# Anti Headache

Dalamud-Plugin für FFXIV: blendet Peloton aus, wenn es von einem Spieler auf deiner Liste kommt. Nur lokal, der Buff wirkt weiter.

## Installieren

1. Im Spiel `/xlsettings` öffnen, Reiter „Experimental“, unter „Custom Plugin Repositories“ diese URL eintragen, `+` klicken und speichern:

       https://github.com/XalDesign/anti-headache/releases/latest/download/repo.json

2. `/xlplugins` öffnen, „Anti Headache“ suchen und installieren.
3. Den Spieler anvisieren, `/headache` eingeben, „hinzufügen“ klicken.

## Prüfen

Nach einem Peloton der Person die Zähler im `/headache`-Fenster ansehen:

| Prüfung | Soll | Wenn nicht |
|---|---|---|
| Animation, Effekt, Sound | weg, Zähler „versteckt“ steigt | steht die Person auf der Liste? |
| Symbol in eigener Leiste und Gruppenliste | weg, andere Buffs unverändert | Haken „Buff-Symbol“ und Zähler prüfen |
| Flugtext und Kampflog | keine Peloton-Zeilen | Haken „Flugtext“ prüfen |
| Lauftempo | weiterhin schneller | Haken „Animation“ ausschalten |

Bei Problemen das Plugin in `/xlplugins` deaktivieren. Fehlermeldungen stehen in `/xllog`.

## Entwickeln

Braucht .NET SDK 10 und die Dalamud-Bibliotheken (`DALAMUD_HOME` zeigt auf deren Ordner):

    dotnet run --project AntiHeadache.SelfTest
    dotnet build AntiHeadache -c Release

Release: `Version` in `AntiHeadache/AntiHeadache.csproj` und `CHANGELOG.md` anpassen, committen, Tag `v0.1.0` pushen. GitHub Actions baut ZIP und `repo.json`.
