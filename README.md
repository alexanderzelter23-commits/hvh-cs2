# HvH Arena

Custom symmetric arena game mode for a privately administered CS2 dedicated server. No client injection or anti-cheat bypass. All participants receive the same rules.

## Build
.NET 10 SDK; run `dotnet build src/HvhArena/HvhArena.csproj -c Release`.

## Install
Install Metamod and CounterStrikeSharp matching the pinned API version. Keep FollowCS2ServerGuidelines enabled. Copy HvhArena.dll into game/csgo/addons/counterstrikesharp/plugins/HvhArena/. Restart the private server. Use css_plugins list to verify loading. Players connect using normal CS2 clients.

## Smoke test
In chat use !arena to display the mode rules. At round start verify the public arena announcement. No gameplay changes are implemented yet.

## Roadmap
Symmetric movement and health presets, round lifecycle, cooldown-based abilities, telemetry and balance tests. Validate every change on an authorized server before release.

## References
https://docs.cssharp.dev/docs/guides/getting-started
https://docs.cssharp.dev/docs/guides/hello-world-plugin.html

Dependency license: CounterStrikeSharp.API is GPL-3.0-only; review distribution obligations before releasing binaries.
