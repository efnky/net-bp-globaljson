# net-bp-globaljson — Bölüm 5 (buildpack)

Tek web + **global.json SDK pin 9.0.301 (rollForward latestPatch)**. Dockerfile YOK, buildpack ile deploy.
Beklenen ✅: Paketo dotnet-core-sdk buildpack global.json'ı okuyup pinlenen SDK'yı (9.0.3xx) kurar. Log'da 'Selected SDK (using global.json)' görülmeli. Kök endpoint: `net-bp-globaljson (...)`.
