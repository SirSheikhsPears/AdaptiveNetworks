# Adaptive Networks Remain

**Cities: Skylines — Race Day (1.21.2-f5)**

**Adaptive Networks Remain (ANR)** continues Adaptive Networks development, aiming to restore pre-Race Day functionality while preserving existing networks and saved games.

Based on [TheMadisonian's Adaptive Networks](https://github.com/TheMadisonian/AdaptiveNetworks), building on the work of [Kian](https://github.com/kianzarrin/AdaptiveNetworks), [T.D.W.](https://github.com/JadHajjar/AdaptiveNetworks), and [Chamëleon TBN](https://steamcommunity.com/sharedfiles/filedetails/?id=2669938594).

## Current status: Alpha (Experimental)

### Implemented / tested

- Initial Race Day API migration, including `DynamicFlags<NetInfo>` and `Flags2` handling.
- Basic segment/node flags — initially tested.
- `TagBase.Check()` / `CheckOrNone()` — fixed custom ConnectGroup matching *(ie. Porthal North Bridge* Bend/Custom *nodes).*
- `CheckFlagsImpl()` — corrected ordinary Node Tail/Head selection in LHT, preserving Direct Connect and explicit LHT conditions (4.0.6.7).
- Asset Editor — fixed CRP metadata cloning/resave, flag selectors, Segment XML `Flags2` and package refresh (through 4.0.6.6).
- *Import from Another Road* — added search for roads and Node/Segment/Track models (through 4.0.6.6).
- TM:PE, Hide TM:PE Crosswalks: Renewed, Hide TM:PE Unconnected Tracks Renewed and Network Skins Continued integration and save/load tests.

### In testing/development

- Advanced flags, Direct Connect, Bend and segment orientation.
- Harmony patches and network rendering.
- TM:PE parking flags.
- Network Skins Continued deeper integration.
- Asset Editor compatibility.

### Planned

- DirectConnectRoads (Temporary Fix) integration.
- Road Builder integration.
- Further compatibility and regression testing.

## Builds

### GitHub branches

- **[`master`](https://github.com/SirSheikhsPears/AdaptiveNetworks/tree/master)** — **ANR Alpha** source code and ZIP install.
- **[`test-builds`](https://github.com/SirSheikhsPears/AdaptiveNetworks/tree/test-builds)** — **ANR Alpha** development sources, experimental installs and the [central CHANGELOG](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/test-builds/CHANGELOG.md).

*After the first ANR Stable Workshop release, `master` will track Stable sources, a separate `Alpha` source branch will be introduced, and `test-builds` will remain the Alpha test-build distribution branch.*

### Available builds
- **4.0.6.7 (Release)** — current Steam Workshop ANR [Alpha] version — [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/master/ANR_A-4.0.6.7-INSTALL.zip) ([SHA-256](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/master/ANR_A-4.0.6.7-INSTALL.sha256)).
- **4.0.6.6 (Release)** — [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/master/ANR_A-4.0.6.6-INSTALL.zip) ([SHA-256](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/master/ANR_A-4.0.6.6-INSTALL.sha256))
- **4.0.6.0 (Release)** — [tagged source](https://github.com/SirSheikhsPears/AdaptiveNetworks/tree/alpha-4.0.6.0). Contains all fixes from 4.0.5.48–54 in Release build. Published November 25, 2026 on Steam.
- **4.0.5.54 (Debug, experimental)** — [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/test-builds/ANR_A-4.0.5.54-INSTALL.zip) ([SHA-256](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/test-builds/ANR_A-4.0.5.54-INSTALL.sha256)), published November 25, 2026.
- **4.0.5.47 (Debug)**  — [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/test-builds/ANR_A-4.0.5.47-INSTALL.zip) ([SHA-256](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/test-builds/ANR_A-4.0.5.47-INSTALL.sha256)), published November 15, 2026.
- **4.0.5.43 (Debug)** — [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/test-builds/ANR_A-4.0.5.43-INSTALL.zip) ([SHA-256](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/test-builds/ANR_A-4.0.5.43-INSTALL.sha256)), published November 3, 2026.
- **4.0.5.40 (Debug)** — [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/test-builds/ANR_A-4.0.5.40-INSTALL.zip) ([SHA-256](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/test-builds/ANR_A-4.0.5.40-INSTALL.sha256)), published November 2, 2026.
- **4.0.5.9 (Debug)** — [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/test-builds/ANR_A-4.0.5.9-INSTALL.zip) ([SHA-256](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/test-builds/ANR_A-4.0.5.9-INSTALL.sha256)), published October 26, 2026.
- **4.0.5.0-TEST** — [test ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/test-builds/AdaptiveNetworks-4.0.5.0-TEST.zip), published October 8, 2026.

- **ANR Stable** — planned as a separate release following compatibility and regression testing.

## Compatibility

- **TM:PE:** required by the current implementation.
- **Network Skins Continued:** integration available (full regression testing ongoing)
- Do not enable competing Adaptive Networks variants simultaneously.

## Changes

See [CHANGELOG.md](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/test-builds/CHANGELOG.md) for source changes and release history.

**Full Race Day compatibility verification is still in progress.**
