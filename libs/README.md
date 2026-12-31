# `libs/` — build-time references

These files are referenced by `KernelExtensions.csproj` with `Private=false` so they are
not embedded into `KernelExtensions.dll` or included in the normal release package. They
are, however, committed to this source repository, so their license notices apply to the
repository distribution as well.

| File(s) | Component | License | Status |
|---|---|---|---|
| `0Harmony.dll`, `0Harmony.xml` | Harmony | MIT | Actual upstream binary |
| `PathfinderAPI.dll` | Pathfinder | MIT | Actual upstream binary |
| `Mono.Cecil.dll` | Mono.Cecil | MIT | Actual upstream binary |
| `MonoMod.RuntimeDetour.dll`, `MonoMod.Utils.dll`, `*.xml` | MonoMod | MIT | Actual upstream binary |
| `FNA.dll` | FNA 17.2 API | Microsoft Public License (Ms-PL) | **Mock/reference stub** (all method bodies stubbed); see `THIRD_PARTY_LICENSES/` |
| `BepInEx.Core.dll`, `BepInEx.Core.xml` | BepInEx Core 6.0.0-be.423 | GNU LGPL-2.1 | **Actual binary + XML docs** from BepInEx commit `2117f326...`; source offer in `../THIRD_PARTY_SOURCE_OFFER.md` |
| `BepInEx.Hacknet.dll` | BepInEx.Hacknet 5.3.4 | GNU LGPL-2.1 | **Actual binary** from PF v5.3.4 (`65b6dd9...`); source offer in [`THIRD_PARTY_SOURCE_OFFER.md`](../THIRD_PARTY_SOURCE_OFFER.md) |
| `HacknetPathfinder.exe` | Hacknet API | Build-time stub (Hacknet metadata; no executable game code) | **Mock/reference stub** (all 2,821 method bodies stubbed) |

Full notices and MIT license text: [`NOTICE.md`](../NOTICE.md).  
Full non-MIT license texts: [`THIRD_PARTY_LICENSES/`](../THIRD_PARTY_LICENSES/README.md).

## Mock/reference assemblies

`HacknetPathfinder.exe` and `FNA.dll` are compile-time reference assemblies: they expose
the type/member metadata needed to compile, but their method bodies disassemble as
`ldnull; throw`. They are not runnable game or FNA implementations. `BepInEx.Core.dll` and
`BepInEx.Hacknet.dll` are real binaries (6.0.0-be.423 and 5.3.4); `0Harmony`,
`PathfinderAPI`, `Mono.Cecil` and `MonoMod` are real binaries covered by their MIT notices.
