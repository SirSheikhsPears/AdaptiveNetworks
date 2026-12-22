# Adaptive Networks Remain

**Cities: Skylines — Race Day (1.21.2-f5)**

**Adaptive Networks Remain (ANR)** continues Adaptive Networks development, aiming to restore pre-Race Day functionality while preserving existing networks and saved games.

Based on [TheMadisonian's Adaptive Networks](https://github.com/TheMadisonian/AdaptiveNetworks), building on the work of [Kian](https://github.com/kianzarrin/AdaptiveNetworks), [T.D.W.](https://github.com/JadHajjar/AdaptiveNetworks), and [Chamëleon TBN](https://steamcommunity.com/sharedfiles/filedetails/?id=2669938594).

## Current status: Stable

The [first stable release ANR 4.1.0](https://github.com/SirSheikhsPears/AdaptiveNetworks/releases/tag/v4.1.0.0) includes the same features and fixes as [Alpha 4.0.6.23](https://github.com/SirSheikhsPears/AdaptiveNetworks/tree/alpha-4.0.6.23).

### Implemented / tested

- Initial Race Day API migration, including `DynamicFlags<NetInfo>` and `Flags2` handling.
- `TagBase.Check()` / `CheckOrNone()` — fixed custom ConnectGroup matching for Bend and Custom nodes

- Conflict Guard — Improved conflict and TM:PE warnings, fixed missing and duplicate notifications and incorrect game language at startup with certain mod combinations. Introduced version priority, ON/OFF status and shared [ANRCG] diagnostics (4.0.6.16-23)
- Network Skins Continued — Added independent Custom Flags and Segment UserValues for all five elevations, Network Anarchy synchronization and pipette support. Restored missing Lane flags and added panel scrolling and round Node checkboxes (4.0.6.14-16)
- Custom Flags UI — added scrolling, improved panel layout and positioning, Lane Index tooltips and dropdown fixes (4.0.6.12).
- Fixed Track LOD detection, Lane Prop Flags2 inversion, network refresh dispatch, NSC lane index validation and editor event cleanup (4.0.6.12).
- Road Builder — restored road generation by fixing OBJ mesh/LOD face indices and Harmony target lookup (4.0.6.10)
- `CheckFlagsImpl()` — corrected ordinary Node Tail/Head selection in LHT, preserving Direct Connect and explicit LHT conditions (4.0.6.7).
- Asset Editor — fixed CRP metadata cloning/resave, flag selectors, Segment XML `Flags2` and package refresh (through 4.0.6.6).
- *Import from Another Road* — added search for roads and Node/Segment/Track models (through 4.0.6.6).
- TM:PE, Hide TM:PE Crosswalks: Renewed, Hide TM:PE Unconnected Tracks Renewed and Network Skins Continued integration and save/load tests.

### Planned

- DirectConnectRoads (Temporary Fix) integration.

### GitHub branches

- **[`master`](https://github.com/SirSheikhsPears/AdaptiveNetworks/tree/master)** — **ANR** source code and ZIP install.
- **[`Alpha-builds`](https://github.com/SirSheikhsPears/AdaptiveNetworks/tree/Alpha-builds)** — **ANR Alpha** development sources, experimental installs and the [CHANGELOG.md](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/CHANGELOG.md).

### Available builds
- **4.1.0.0 (First Stable release)** — [GitHub Release](https://github.com/SirSheikhsPears/AdaptiveNetworks/releases/tag/v4.1.0.0) · [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/releases/download/v4.1.0.0/ANR-4.1.0.0-INSTALL.zip) ([SHA-256](https://github.com/SirSheikhsPears/AdaptiveNetworks/releases/download/v4.1.0.0/ANR-4.1.0.0-INSTALL.sha256)). Clean STABLE build from [`c96d24b`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/c96d24b929bb4662fa433b529a8be662fb5f23cf).
- **4.0.6.23 (Alpha)** — [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.6.23-INSTALL.zip) ([SHA-256](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.6.23-INSTALL.sha256)). Clean ALPHA build from [`01fb928`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/01fb92813920cb1a4fc8ad45a029b9c68e27b352).
- **4.0.6.18 (Alpha)** — [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.6.18-INSTALL.zip) ([SHA-256](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.6.18-INSTALL.sha256)). Clean ALPHA build from [`f774826`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/f7748260530d2c698c13d4d681b91899e0be6cde).
- **4.0.6.12 (Release)** — [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/master/ANR_A-4.0.6.12-INSTALL.zip) ([SHA-256](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/master/ANR_A-4.0.6.12-INSTALL.sha256)). Clean ALPHA build from [`d39f79c`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/d39f79c28a0f3a716866e56c05f1b1ee67caa6e8).
- **4.0.6.10 (Release)** — [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/master/ANR_A-4.0.6.10-INSTALL.zip) ([SHA-256](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/master/ANR_A-4.0.6.10-INSTALL.sha256)).
- **4.0.6.7 (Release)** — [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/master/ANR_A-4.0.6.7-INSTALL.zip) ([SHA-256](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/master/ANR_A-4.0.6.7-INSTALL.sha256)).
- **4.0.6.6 (Release)** — [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/master/ANR_A-4.0.6.6-INSTALL.zip) ([SHA-256](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/master/ANR_A-4.0.6.6-INSTALL.sha256))
- **4.0.6.0 (Release)** — [tagged source](https://github.com/SirSheikhsPears/AdaptiveNetworks/tree/alpha-4.0.6.0). Contains all fixes from 4.0.5.48–54 in Release build. Published November 25, 2026 on Steam.
- **4.0.5.54 (Debug, experimental)** — [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.5.54-INSTALL.zip) ([SHA-256](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.5.54-INSTALL.sha256)), published November 25, 2026.
- **4.0.5.47 (Debug)**  — [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.5.47-INSTALL.zip) ([SHA-256](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.5.47-INSTALL.sha256)), published November 15, 2026.
- **4.0.5.43 (Debug)** — [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.5.43-INSTALL.zip) ([SHA-256](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.5.43-INSTALL.sha256)), published November 3, 2026.
- **4.0.5.40 (Debug)** — [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.5.40-INSTALL.zip) ([SHA-256](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.5.40-INSTALL.sha256)), published November 2, 2026.
- **4.0.5.9 (Debug)** — [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.5.9-INSTALL.zip) ([SHA-256](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.5.9-INSTALL.sha256)), published October 26, 2026.
- **4.0.5.0-TEST** — [test ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/test-builds/AdaptiveNetworks-4.0.5.0-TEST.zip), published October 8, 2026.

## Compatibility

- **Road Builder** is now fully integrated
- **TM:PE:** required by the current implementation
- **Network Skins Continued:** full integration available
- Include only one version of Adaptive Networks. Exclude or unsubscribe from all other versions, even if they are OFF.

## Changes

See [CHANGELOG.md](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/CHANGELOG.md) for source changes and release history.
