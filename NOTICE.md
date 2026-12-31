# Third-Party Notices

KernelExtensions is a mod for **Hacknet**. KernelExtensions itself is licensed under the
**MIT No Attribution license (MIT-0)** — see [LICENSE](LICENSE).
`SPDX-License-Identifier: MIT-0`

> **MIT-0 drops the attribution requirement.** You may use, modify and redistribute this
> mod, or code taken from it, without crediting anyone.
>
> The `LICENSE` file is kept as the unmodified MIT-0 template so GitHub can recognize it;
> the non-binding request to mention the origin lives in the README and is repeated here:
> if KernelExtensions or code taken from it ends up in something you publish, a mention
> would be genuinely appreciated — but it is a courtesy, not a condition.

---

## 1. Components embedded in `KernelExtensions.dll`

The following are embedded into `KernelExtensions.dll` by Costura.Fody at build time and
are therefore redistributed as part of this mod. Both are under the MIT License.

| Component | Copyright | Source | Used for |
|---|---|---|---|
| NVorbis 0.10.5 | Copyright (c) 2020 Andrew Ward | https://github.com/NVorbis/NVorbis | Ogg Vorbis decoding |
| Costura.Fody | Copyright (c) 2012 Simon Cropp and contributors; authors geertvanhorrik, simoncropp | https://github.com/Fody/Costura | build-time embedding and runtime loader |

---

## 2. Reference binaries in `libs/`

`libs/` contains compile-time reference assemblies. They are referenced with `Private=false`,
so they are **not** embedded in `KernelExtensions.dll` or in the normal release package, but
they **are committed to this source repository** and are therefore distributed with the
repository. The following notices apply to those files as well.

| File(s) | Component | License | Copyright / attribution | Source |
|---|---|---|---|---|
| `libs/0Harmony.dll`, `libs/0Harmony.xml` | Harmony (0Harmony) | MIT | Copyright (c) 2017 Andreas Pardeike | https://github.com/pardeike/Harmony |
| `libs/PathfinderAPI.dll` | Pathfinder | MIT | Copyright (c) 2021 Benjamin Peyrille, George L. Albany, Aaron Robinson | https://github.com/Arkhist/Hacknet-Pathfinder |
| `libs/Mono.Cecil.dll` | Mono.Cecil | MIT | Copyright (c) 2008-2015 Jb Evain; Copyright (c) 2008-2011 Novell, Inc. | https://github.com/jbevain/cecil |
| `libs/MonoMod.RuntimeDetour.dll`, `libs/MonoMod.RuntimeDetour.xml`, `libs/MonoMod.Utils.dll`, `libs/MonoMod.Utils.xml` | MonoMod | MIT | Copyright (c) 2015-2020 0x0ade | https://github.com/MonoMod/MonoMod |
| `libs/FNA.dll` | FNA 17.2 API **mock/reference stub** | Microsoft Public License (Ms-PL) | Copyright 2009-2017 Ethan Lee and the MonoGame Team; method bodies stubbed | https://github.com/FNA-XNA/FNA |
| `libs/BepInEx.Core.dll` | BepInEx Core 6.0.0-be.423 | GNU LGPL-2.1 | Copyright (c) 2021 BepInEx Team; **actual binary**, source below | https://github.com/BepInEx/BepInEx/tree/2117f326c0d04aa0db24612ad9ef863be1680978 |
| `libs/BepInEx.Hacknet.dll` | BepInEx.Hacknet 5.0.0.0 (internal 5.3.4) | GNU LGPL-2.1 | Copyright (c) 2021 BepInEx Team; **actual binary**, source below | https://github.com/Arkhist/Hacknet-Pathfinder/tree/65b6dd923485d65a1a16d72e2bb73ae6dde8698d/BepInEx.Hacknet |
| `libs/HacknetPathfinder.exe` | Hacknet API **mock/reference stub** | Build-time stub (Hacknet API metadata; no executable game code) | Hacknet is copyright Team Fractal Alligator / Fellow Traveller; method bodies stubbed | see below |

### MIT License (applies to the MIT components listed above, including the embedded components in section 1)

The following copyright notices apply:

- NVorbis: Copyright (c) 2020 Andrew Ward
- Costura.Fody: Copyright (c) 2012 Simon Cropp and contributors
- Harmony: Copyright (c) 2017 Andreas Pardeike
- Pathfinder: Copyright (c) 2021 Benjamin Peyrille, George L. Albany, Aaron Robinson
- Mono.Cecil: Copyright (c) 2008-2015 Jb Evain; Copyright (c) 2008-2011 Novell, Inc.
- MonoMod: Copyright (c) 2015-2020 0x0ade

```
MIT License

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

### FNA — Microsoft Public License (Ms-PL)

`libs/FNA.dll` is a **mock/reference assembly** built from FNA's API surface: all 4,234
method bodies disassemble as `ldnull; throw`, so it is not an executable FNA runtime. The
upstream FNA license and its bundled third-party notices are retained here as a precaution
because the reference API derives from FNA:

- LzxDecoder: dual MSPL/LGPL — see `THIRD_PARTY_LICENSES/FNA-lzxdecoder.LICENSE`
- unxwb: see `THIRD_PARTY_LICENSES/FNA-unxwb.LICENSE`
- Mono.Xna: MIT — see `THIRD_PARTY_LICENSES/FNA-monoxna.LICENSE`
- Full Ms-PL text: `THIRD_PARTY_LICENSES/FNA-Ms-PL.txt`

### BepInEx — GNU LGPL-2.1

- Full LGPL-2.1 text: `THIRD_PARTY_LICENSES/BepInEx-LGPL-2.1.txt`
- `libs/BepInEx.Core.dll` is the **actual BepInEx.Core 6.0.0-be.423** binary (assembly
  version 6.0.0.423). Its `BuildInfoAttribute` contains
  `BLEEDING EDGE Build #423 from 2117f326c0d04aa0db24612ad9ef863be1680978 at master`;
  corresponding source is BepInEx commit
  `2117f326c0d04aa0db24612ad9ef863be1680978`:
  https://github.com/BepInEx/BepInEx/tree/2117f326c0d04aa0db24612ad9ef863be1680978
  (SHA-256 of the DLL: `7606b418041d50494f6142db1e99c5e08e54bc63390edd6578f7f156a12af45a`).
  See `THIRD_PARTY_SOURCE_OFFER.md` for the source offer.
- `libs/BepInEx.Hacknet.dll` is the **actual BepInEx.Hacknet 5.3.4** binary (assembly
  version 5.0.0.0; internal `VERSION = "5.3.4"`), built from Arkhist/Hacknet-Pathfinder
  `v5.3.4`, commit `65b6dd923485d65a1a16d72e2bb73ae6dde8698d`. Its corresponding source
  is the `BepInEx.Hacknet/` directory at that commit:
  https://github.com/Arkhist/Hacknet-Pathfinder/tree/65b6dd923485d65a1a16d72e2bb73ae6dde8698d/BepInEx.Hacknet
  (SHA-256 of the DLL: `a408b74e3107c7babd1d9adbc17f2b7baf90fdbe820ad7bb68d82aca211a5aad`).
  See `THIRD_PARTY_SOURCE_OFFER.md` for the source offer. The binary is unmodified
  upstream output and is distributed under LGPL-2.1; keep this notice, the full LGPL
  text, and the corresponding source available.
- The former `BepInEx.Core.xml` documentation file is not currently included; the
  actual Core binary and its source are recorded above.

### About the mock/reference assemblies

`libs/HacknetPathfinder.exe` and `libs/FNA.dll` are **compile-time stubs**: they carry type
and member metadata so KernelExtensions can compile, but their method bodies are stubbed
(`ldnull; throw`). `HacknetPathfinder.exe` has 2,821 methods, all stubbed; it is not a real
Hacknet game implementation. The Hacknet API metadata is still derived from Hacknet, so
keep the usual game-rights notice in mind if you redistribute the stub; the actual game
runtime is not included here. MIT components (`0Harmony`, `PathfinderAPI`, `Mono.Cecil`,
`MonoMod`) remain actual upstream binaries under their MIT notices; `libs/BepInEx.Core.dll`
and `libs/BepInEx.Hacknet.dll` are actual binaries with the source records above.

---

## 3. Game

**Hacknet** is proprietary software by Team Fractal Alligator (published by Fellow Traveller).
It is not distributed with this mod; a legitimate copy of the game is required to use it.
The `libs/HacknetPathfinder.exe` and `libs/FNA.dll` files are stubbed compile-time
references, not runnable game/runtime binaries; see the mock/reference note above.

---

## 4. This mod's own license

**KernelExtensions** is released under the **MIT No Attribution license (MIT-0)** — see
[LICENSE](LICENSE). MIT-0 is the MIT license with the attribution paragraph removed: use,
modification and redistribution are unrestricted and **no credit is required**. The LICENSE
file is kept as the canonical MIT-0 text; the non-binding request to mention the origin is in
the README and at the top of this file.

Copyright (c) 2026 Team KernelExtensions — see [CONTRIBUTORS.md](CONTRIBUTORS.md).
