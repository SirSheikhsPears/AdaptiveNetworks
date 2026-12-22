# Changelog

## 4.1.0.0 — 2026-12-22 (First Stable release - GitHub install)

The first stable release includes the same features and fixes as [Alpha 4.0.6.23](https://github.com/SirSheikhsPears/AdaptiveNetworks/tree/alpha-4.0.6.23).

- **Version display** [`c96d24b`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/c96d24b929bb4662fa433b529a8be662fb5f23cf) — Show `4.1.0` in the mod name and warning titles.

Build source [`c96d24b`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/c96d24b929bb4662fa433b529a8be662fb5f23cf) · KianCommons `9edb716` · Configuration `STABLE` · `source_state: clean`.

GitHub Release [`v4.1.0.0`](https://github.com/SirSheikhsPears/AdaptiveNetworks/releases/tag/v4.1.0.0) — [Install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/releases/download/v4.1.0.0/ANR-4.1.0.0-INSTALL.zip) / [`.sha256`](https://github.com/SirSheikhsPears/AdaptiveNetworks/releases/download/v4.1.0.0/ANR-4.1.0.0-INSTALL.sha256).

## 4.0.6.23 — 2026-12-22 (Release — GitHub install)

Includes the shared `[ANRCG]` log prefix from 4.0.6.20 [`41ce5fa`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/41ce5fa4e03f8c06065c054609f3e04568321986) and the warning priority fix from 4.0.6.22.

- **Startup language** [`01fb928`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/01fb92813920cb1a4fc8ad45a029b9c68e27b352) — Identify TM:PE by its `TrafficManager` assembly without reading unrelated mods’ names. This preserves the selected language at startup with Extended Game Options.

Build source [`01fb928`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/01fb92813920cb1a4fc8ad45a029b9c68e27b352) · KianCommons `9edb716` · Configuration `ALPHA` · `source_state: clean`.

GitHub [`c02e61b`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/c02e61b6d40e894375158a90441bcca4151f0748) — [Install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.6.23-INSTALL.zip) / [`.sha256`](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.6.23-INSTALL.sha256).

## 4.0.6.22 — 2026-12-21 (Local Alpha)

- **Conflict Guard** [`550fbb6`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/550fbb613813fffef5e0cb5c81d56984f992ef41) — Give the newest ANR version priority when displaying warnings, even if it is OFF.

## 4.0.6.20 — 2026-12-17 (Local Alpha)

- **Conflict Guard — diagnostics** [`41ce5fa`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/41ce5fa4e03f8c06065c054609f3e04568321986) — Use the shared `[ANRCG]` prefix for Conflict Guard and InactiveNotice in `output_log.txt`. Log the conflicting mod’s name, assembly version and local folder name when available.

## 4.0.6.18 — 2026-12-17 (Release — GitHub install)

Includes the Network Skins (NSC) and Conflict Guard changes from 4.0.6.14–4.0.6.17.

- **Conflict Guard — main menu** [`f774826`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/f7748260530d2c698c13d4d681b91899e0be6cde) — Show mod conflict and TM:PE warnings when `IntroScreen` remains the active scene after the main menu loads.

Build source [`f774826`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/f7748260530d2c698c13d4d681b91899e0be6cde) · KianCommons `9edb716` · Configuration `ALPHA` · `source_state: clean`.

GitHub [`427f2e0`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/427f2e0dda44d50081079d18420ffc8e4dfb10ac) — [Install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.6.18-INSTALL.zip) / [`.sha256`](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.6.18-INSTALL.sha256).

## 4.0.6.17 — 2026-12-17 (Local Alpha)

- **Conflict Guard — warnings** [`88badb4`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/88badb4cc0c4429ee22cf2f00361232ac058b3d2) — Remove the warning about additional road models. Clarify that disabling TM:PE may affect network features that depend on it.

## 4.0.6.16 — 2026-12-16 (Local Alpha)

- **NSC — Segment UserValues** [`63985b4`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/63985b4788e84c20250967fb8798b088dcdc7744) — Add dropdowns for segment options defined by the asset. Save selections independently for each elevation and preserve existing segment values when applying older skins without UserValues.

- **NSC — pipette and Node flags** [`63985b4`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/63985b4788e84c20250967fb8798b088dcdc7744) — Pick up the segment’s current UserValues even when it has no skin. Use round checkboxes for Node flags and keep each flag independently selectable.

- **Conflict Guard — messages and diagnostics** [`92b1c63`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/92b1c63bd91982dd69263c7370b76b22e1892656) — Clarify how to resolve conflicts between Adaptive Networks versions and address TM:PE warnings. Log plugin IDs, enabled state and detection method without exposing installation paths.

## 4.0.6.15 — 2026-12-15 (Local Alpha)

- **NSC — panel layout** [`9cda19d`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/9cda19dc4000c13761bcbbb7dd323f880f4317fc) — Scroll the flag list while keeping the elevation selector fixed. Limit panel height to two-thirds of the screen or the available space, whichever is smaller.

- **NSC — Lane groups and elevation dropdown** [`9cda19d`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/9cda19dc4000c13761bcbbb7dd323f880f4317fc) — Reduce layout recalculations when expanding or collapsing Lane groups and fix the position of the elevation dropdown list.

## 4.0.6.14 — 2026-12-15 (Local Alpha)

- **NSC — Custom Flags** [`af361e5`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/af361e50de4301e2a5dd65131b101ff2e18444bf) — Show the flags used by each elevation, including Lane flags on networks without Segment flags. Keep selections independent across elevations.

- **NSC — elevation selection and Network Anarchy integration** [`af361e5`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/af361e50de4301e2a5dd65131b101ff2e18444bf) — Follow forced Ground, Elevated, Bridge and Tunnel modes in Network Anarchy. Import flags from the picked skin only for the selected segment’s elevation.

## 4.0.6.12 — 2026-12-11 (Release — WS Alpha / GitHub install)

- **Custom Flags UI:** [`2ee1872`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/2ee18720ed75336048de0ff7b096eb00090d11b1) — Add vertical scrolling, limit panel height, improve positioning and reduce redundant layout calculations.

- **Lane tooltips and dropdowns:** [`4b8d2bd`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/4b8d2bd7e36917efcba0bfa888eff287df88a452) — Add Lane Index tooltips and restore the Segment Value Selector dropdown atlas.

- **Network and editor fixes:** [`a1918b3`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/a1918b3e1f479e2df97b5ab146802c1ee516a5a5) — Correct editor event unsubscription, simulation-thread network refresh, Lane Prop Flags2 inversion, Track LOD detection and NSC lane index validation.

- **What's New:** [`d39f79c`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/d39f79c28a0f3a716866e56c05f1b1ee67caa6e8) — Add compatibility, feature and bug-fix entries for the 4.0.5 and 4.0.6 series.

Build source: [`d39f79c`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/d39f79c28a0f3a716866e56c05f1b1ee67caa6e8). KianCommons: `9edb716`. Configuration: `ALPHA`, `source_state: clean`.

GitHub: [`b4d1c3e`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/b4d1c3ea4e6dc8c602002faa12bfa623a809ee0c) — merge sources; [`da6209d`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/da6209deb7e89c45b88c529f6ea5ef8ed5dd51c1) — [Install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/master/ANR_A-4.0.6.12-INSTALL.zip) / [`.sha256`](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/master/ANR_A-4.0.6.12-INSTALL.sha256).

## 4.0.6.10 — 2026-12-09 (Release -WS Alpha/ GitHub install 2026-12-09)

- **Road Builder — OBJ compatibility:** [`20d8ecc`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/20d8ecceaaf7187399a6bcbd97659d71833a0f12), [`5e66e90`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/5e66e906bb18aae9b036ed90623cb4338b5292a8) — Fix malformed OBJ face indices in generated meshes and LODs; correctly resolve the Road Builder assembly for Harmony Postfix installation.

- **Options UI — controls and LHT tooltips:** [`4791828`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/4791828f3485a97cc44e1e072ee4df709677f362), [`935af5c`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/935af5cae9120f8072df996fc3000aa52472e76e) — Restore VBS/Vanilla and LHT/Refresh controls in their intended contexts; add correctly formatted LHT tooltips for City and Asset Editor.

- **Asset Editor — Track cross-import:** [`fadc944`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/fadc944b61bebd6e14636a3ef0262a5f776c8c40) — Add null guards for Track, Material and Shader references in both model selection paths.

Build source: [`935af5c`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/935af5cae9120f8072df996fc3000aa52472e76e). KianCommons: `9edb716`. Configuration: `ALPHA`, `source_state: clean`.

Build verification completed. Road Builder integration, Options UI, Track cross-import, CRP loading and City rendering checks passed.

## 4.0.6.7 — 2026-12-07 — LHT node Tail/Head fix (Release — WS Alpha / GitHub install)

- [`e5b1da2`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/e5b1da2e0c9acfbac0fca2ce42adb32b687af5d8) — `CheckFlagsImpl()`: fix ordinary Node Tail/Head in LHT, preserving Direct Connect and explicit LHT conditions.

## 4.0.6.6 — 2026-12-02 (Release — WS Alpha / GitHub install 2026-12-03)

- Optimized ALPHA build containing the accepted 4.0.6.1–4.0.6.5 fixes.
- Source: [`c56c5bd`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/c56c5bd194f3801f788fc993c24efe58d499458f) ([`alpha-4.0.6.6`](https://github.com/SirSheikhsPears/AdaptiveNetworks/tree/alpha-4.0.6.6)).
- [`f271b09`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/f271b096a96705af235ee555d029724f6a0a104c) — [Install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/master/ANR_A-4.0.6.6-INSTALL.zip) / [`.sha256`](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/master/ANR_A-4.0.6.6-INSTALL.sha256).

## 4.0.6.5 — 2026-12-01 (Debug)

Debug build for Cities: Skylines 1.21.2-f5. The date above is the build date.

Build provenance: original `source_commit` `c33c9d99013ab5ffa0be4283528bbc1138c1cc5e` with `source_state: dirty`. Equivalent committed source code: [`9bbfc6f`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/9bbfc6fe1e42c9d323ba4080f3aab1ad9337a1da); KianCommons `9edb71664bfc333cd6aecca6f503d187e58b58ea`. The original Debug ZIP and its internal `BUILD_INFO.md` are unchanged.

## 4.0.6.5 — model search, XML Flags2 and package refresh

- [`b598a53`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/b598a537eccdf6378f0a6c1ac8fba258b27eae0e) — `PopulateModelListPostfix()` / `MatchTerms()`: filter Node, Segment and Track models in *Import from Another Road*.
- [`b9d16e6`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/b9d16e60087c94d1f6fc6226c7762b10ed356124) — `NetInfoDTO.cs`: add four forward/backward Required/Forbidden `NetSegment.Flags2` fields for XML serialization.
- [`9bbfc6f`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/9bbfc6fe1e42c9d323ba4080f3aab1ad9337a1da) — `SavePostfix.Postfix()`: call `PackageManager.Update(path)` after a validated local network CRP save.

## 4.0.6.4 — metadata cloning and road import search

- [`08b828f`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/08b828f76e8633b5621cde8c6641507ff2566e1a) — `NetInfoMetaData.CopyMetadata()`: rebind `Net.Lanes` to target lanes, preserving edit metadata and array bounds.
- [`82ab1a4`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/82ab1a47d4d08d46629bc61090d5ff5a82d6f265) — `Track.Clone()`: clone the `LaneTags` container instead of sharing its reference.
- [`639c7fa`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/639c7fa523602e01fa21e74af9029eca651bab0c) — `TransitionProp.Position`: correct the setter and serialization attributes for `m_position`.
- [`7e94cf7`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/7e94cf77086d377b38bc4631907f9d368401426c) — `UserDataInfo.Clone()`: copy `UserValues[]` and replace shallow cloning in five metadata consumers.
- [`d659415`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/d659415d0fdae7ee067feb56929b4971d977b5a6) — `UserDataNames.Clone()`: clone `ValueNames[]` and nested `Items[]` arrays.
- [`b64ea60`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/b64ea601ebf60f703fabff85795f00664aac515d) — `Track.Clone()`: clone the `Props` array and its `TransitionProp` elements.
- [`52b794b`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/52b794bc4e6bf5394ee3085d6ba3c7900e40035d) — `SetupSearch()` / `AddSearch()`: add road filtering to *Import from Another Road*, with safe model-list selection.

## 4.0.6.3 — CRP save/resave fixes

- [`8f9b944`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/8f9b944d812d46e7f06472e3894255f418dea49d) — `Node` deserialization: initialize `TagsInfo.FlagsRequired` and `FlagsForbidden` with empty `DynamicFlags<NetInfo>`.
- [`f855493`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/f85549322184d4c21003c053ae393fca985e554a) — `CopyLaneNames()` / `Net.Clone()`: preserve and rekey custom lane flag names during cloning and CRP resave.
- [`ba33e4b`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/ba33e4b14ca7b64ffccd6f879a1989b09119d357) — `Net.Clone()`: allocate a new `Tracks` array and clone elements from `Tracks[i]`.
- [`f538f0c`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/f538f0cb5899116eb9a8d76a3f0b49638a03325a) — `VanillaForbiddenAdded`: track native Forbidden bits added by ANR and remove only those during Undo.
- [`107c16d`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/107c16da16a89cd70cef1936b22dd3da5c3d9a4b) — `UndoExtend()`: use `lane.m_laneProps?.m_props` to handle missing lane prop containers.

## 4.0.6.2 — flag selectors and Race Day flags

- [`a613352`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/a6133526c171117306c67149a7d8ea647be52321) — `BitMaskPanel` / `MultiBitMaskPanel`: update only toggled bits, preserving hidden and unedited flags.
- [`8bf9d4a`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/8bf9d4a26c07c2c8422d0fa47e1bbad610c9b5a9) — `NetNodeFlags2` / `NetNodeFlagsLong`: expose five native Race Day event flags in the Asset Editor.

## 4.0.6.1 — lane rendering and inversion

- [`4f8b67c`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/4f8b67c549905d1370e0fae3730a16399b026e99) — `SeedIndex` / `GetSeed()`: unify lane prop random seeds across rendering, group counting and population.
- [`c40d439`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/c40d439ddd5bc03836edf1206f01454474f414e5) — `CheckFlags()` / `StateT.Init()`: pass native `invert` and correct lane direction with `IsGoingBackward() != invert`.

## 4.0.6.0 — 2026-11-25 (Release, WS Alpha) — track rendering, overlays and lifecycle

- [`1ffd3b6`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/1ffd3b69f5ab0de7852275e1c28a2572e9c7f381) — `GenerateRenderData()` / `TrackRenderData.RenderInstance()`: propagate `ObjectColor` and correct LOD batch color assignment.
- [`90842f9`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/90842f9474c8afb90999a4f864303f5121aeeb24) — `CheckFlagsForRender()` / `RenderDirectionPatch.Apply()`: select segment direction using native Fence inversion flags.
- [`a470d2c`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/a470d2c0feeb98de4196c3f2f520174db64a5cd6) — `SegmentOverlay` / `NetSegment.RenderSegments()`: inject overlays after the selected detail-mesh draw, preserving final direction.
- [`f326b74`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/f326b74e53bd751b68a12e143295b042f1827c4a) — `NodeOverlay.PatchOrdinaryBend()` / `BendOverlayPatch`: restore Ordinary Bend overlays in `NetNode.RenderSegments()`.
- [`1a56d54`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/1a56d54e37385130ccffa6d8599df41c2d377160) — `ThreadingExtensions` / `NetworkExtensionManager.RawInstance`: call `SimulationStep()` without recreating the manager.
- [`c520e13`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/c520e130bd5b318aded262a3a02ecb9bc98b8838) — `AdaptiveRoads.csproj`: set the assembly version to `4.0.6.0`.

Source tag: [`alpha-4.0.6.0`](https://github.com/SirSheikhsPears/AdaptiveNetworks/tree/alpha-4.0.6.0).

## 4.0.5.54 — 2026-11-25 (Debug, GitHub install) — track rendering, overlays and lifecycle

- [`a1e0225`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/a1e0225) — `GenerateRenderData()` / `TrackRenderData.RenderInstance()`: propagate `ObjectColor` and correct LOD batch color assignment.
- [`8220afb`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/8220afb) — `CheckFlagsForRender()` / `RenderDirectionPatch.Apply()`: select segment direction using native Fence inversion flags.
- [`edcf786`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/edcf786) — `SegmentOverlay` / `NetSegment.RenderSegments()`: inject overlays after the selected detail-mesh draw, preserving final direction.
- [`76eb676`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/76eb676) — `NodeOverlay.PatchOrdinaryBend()` / `BendOverlayPatch`: restore Ordinary Bend overlays in `NetNode.RenderSegments()`.
- [`372cfc0`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/372cfc0) — `ThreadingExtensions` / `NetworkExtensionManager.RawInstance`: call `SimulationStep()` without recreating the manager.
- [`69b9c17`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/69b9c172cfa3fc41b7d8bbccb63a8659634f42ae) — [Install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.5.54-INSTALL.zip) / [`.sha256`](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.5.54-INSTALL.sha256).

## 4.0.5.47 — 2026-11-15 (Debug, WS Alpha) — junction colors and lifecycle fixes

- [`b61c8a3`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/b61c8a3) — `RefreshJunctionDataPatch`: initialize `m_dataColor1` using `NetAI.GetObjectColor()`.
- [`b7a5d4a`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/b7a5d4a) — `LifeCycle` / `NetworkExtensionManager`: event subscriptions and cleanup; `PWModifier.Release()` correction.
- [`4fcc115`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/4fcc115) — Clean up Conflict Guard comments and `BUILD_INFO.md` generation.
- [`a696e38`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/a696e38) — [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.5.47-INSTALL.zip) / [`.sha256`](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.5.47-INSTALL.sha256).

## 4.0.5.43 — 2026-11-03 (Debug, WS Alpha) — junction patch and mod compatibility

- [`42caf37`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/42caf37dff68114bc323a0e7dca0b6cf78fe21e0) — [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.5.43-INSTALL.zip) / [`.sha256`](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.5.43-INSTALL.sha256): Debug, `clean` sources; ANR [`cdc4840`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/cdc48409a20e0a86b556c4670a496b3b0b3fcd0f), KianCommons [`9edb716`](https://github.com/SirSheikhsPears/KianCommons/commit/9edb71664bfc333cd6aecca6f503d187e58b58ea).
- [`c9047a4` (`master`)](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/c9047a4bb8ea3fcd6e4ae1f0f48b86989aba677a) / [`520a5cd` (`test-builds`)](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/520a5cdf9e0e2fa0d4b40e6741b226d735b1b2e9) — `RefreshJunctionDataPatch.cs`: replace `Ldarga` with `GetLDArg(method, "data")`.
- [`d8754b0` (`master`)](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/d8754b038442e68a50b3a123ddf0f17d059f7437) / [`25996ef` (`test-builds`)](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/25996ef5a59894bbf8a6118d414aaa5589c10ab5) / KianCommons [`9edb716`](https://github.com/SirSheikhsPears/KianCommons/commit/9edb71664bfc333cd6aecca6f503d187e58b58ea) — `GetPlugin()`: update detection for `HideCrosswalksRenewed` and `HideUnconnectedTracksRenewed`; remove obsolete `HideCrosswalksPatch.cs`.
- [`cdc4840` (`master`)](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/cdc48409a20e0a86b556c4670a496b3b0b3fcd0f) / [`737d0ac` (`test-builds`)](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/737d0ac0730cbc33ff3f207f07127e5f17d31c74) — `scripts/anr_build.py` / `scripts/anr_common.py`: update archive manifest validation and install ZIP export.

## 4.0.5.40 — 2026-11-02 (Debug) — Conflict Guard and inactive-mod notices

- [`8249739`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/8249739b5a1265e4ec8c05d6c774ababe85ac2ca) — [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.5.40-INSTALL.zip) / [`.sha256`](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.5.40-INSTALL.sha256): 12 files + `BUILD_INFO.md` in a versioned folder; Debug, `clean` source: ANR [`a5fe0f9`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/a5fe0f9c4ee4794a876b9f4f42ac85a32eed7538), KianCommons [`bc9071b`](https://github.com/SirSheikhsPears/KianCommons/commit/bc9071bcb5c097fb7c3ddad653da70dd882820e2).
- [`20a6958`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/20a6958a03c3843197303155121dbfb2b1c25de6) — `ConflictGuard.RequestEnable()` / `RequestDisable()`, `ConflictGuardDependency.Inspect()`, `ConflictGuardNotice` / `ConflictGuardText`: AN conflict detection, TM:PE dependency checks, guarded initialization, modal warnings and native/Skyve AutoLoad control.
- [`a5fe0f9`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/a5fe0f9c4ee4794a876b9f4f42ac85a32eed7538) — `InactiveNoticeBootstrap.TrySchedule()`, `InactiveNoticeGate.Update()`, `InactiveNotice.TryOpen()`: disabled ANR detection, startup UI readiness, modal notification and Direct Load integration.

## 4.0.5.9 — 2026-10-26 (experimental Debug) — install packaging and source preparation

- [`15a82ab`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/15a82ab5848e8b4e6b14fda1baabdff8449be13b) — [install ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.5.9-INSTALL.zip) / [`.sha256`](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/Alpha-builds/ANR_A-4.0.5.9-INSTALL.sha256): 12 files in a versioned folder; Debug, `clean` source: ANR [`3fc78f1`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/3fc78f1c9f59f053b74941cf3fae15d5ef9fdae6), KianCommons [`bc9071b`](https://github.com/SirSheikhsPears/KianCommons/commit/bc9071bcb5c097fb7c3ddad653da70dd882820e2).
- [`ce9e66c`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/ce9e66c6f5ecdfe3c3443950a2269ea2bee6749c) — `master` merged into `test-builds`; previous test ZIP preserved.
- Source preparation: [`3fc78f1`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/3fc78f1c9f59f053b74941cf3fae15d5ef9fdae6), [`15a6a31`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/15a6a317b5d738cdeacdf185b75e4635ac9a7048), [`a563736`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/a563736b4b163de73245930734c2ecc5e8f429e9), [`07d9864`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/07d98640166d0913316dd1202696d5c49eada925), [`7d8c0b4`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/7d8c0b47640b1ee06c4898530a268415d129862f).

## 4.0.5.0-TEST — 2026-10-08 (experimental Debug)

- [`32a539f`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/32a539f49ad5cc72843b22243317bcb00e241824) — historical [test ZIP](https://github.com/SirSheikhsPears/AdaptiveNetworks/blob/test-builds/AdaptiveNetworks-4.0.5.0-TEST.zip); unchanged. Initial testing for Direct Connect/Bend, TM:PE and Network Skins Continued.

## Race Day port — source changes since TheMadisonian

### 1. DynamicFlags and connection groups

`DynamicFlags<NetInfo>` (`DynamicFlagsUtil`, `DynamicFlags2`, `NetUtil`); `TagBase.Check()` / `CheckOrNone()` intersection checks.

Commits: [`29c13e9`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/29c13e95393bbea507eceda69d2b7644a3f80e22), [`54f8cbb`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/54f8cbbbf367dca58b924ae4fc0616d86fce61d1), [`6d9fb5e`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/6d9fb5e90c3adef686dce107da22213759aae21b); KianCommons [`bc9071b`](https://github.com/SirSheikhsPears/KianCommons/commit/bc9071bcb5c097fb7c3ddad653da70dd882820e2).

### 2. Flags2 and orientation

`Extensions.CheckFlags()` / `CheckSegmentFlagsCommons.CheckFlags()` — bidirectional `Flags2`; `Segment.CheckFlags()` — legacy extended node-end ordering retained.

Commits: [`7562b26`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/7562b26ca895f71e688a3a3fe6e44d3f2f57770c), [`87ed6be`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/87ed6bec55e1d9d449fbe58067fb895adb6c0cc5), [`445da9e`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/445da9e2d03e60ad35633964214262e68c9d8220).

### 3. TM:PE parking

`NetLaneExt.UpdateLane()` — `LaneInfo.m_finalDirection`, original `ParkingMan` guard.

Commits: [`1c7b4e1`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/1c7b4e10aba980f8640b8297e25de88eda59e52f), [`5578d72`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/5578d72e95815ec991559fc0b450cc21c719a478) (comment-only), [`ca42089`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/ca420897385e85acba56597177ebb79df7a246fc).

### 4. Harmony corner patches

`CalculateCorner_SharpPatch.TargetMethod()` / `CalculateCorner_ShiftPatch.TargetMethod()` — Race Day `NetSegment.CalculateCorner()` overloads.

Commits: [`3ecba6a`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/3ecba6a547911049fafae791a14f7505f5af4ed7), [`60eebfe`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/60eebfe3642deff8c4bf222e382d39dbfe3109b6).

### 5. Track object colors

`LaneTransition.GenerateRenderData()`, `NetLaneExt.GenerateRenderData()`, `TrackRenderData.PopulateGroupData()` — `NetAI.GetObjectColorIndex()`.

Commit: [`74b8297`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/74b829704aa37bd1aa65cd69c8fc302c2bec9240).

### 6. Fence rendering

`RenderInstance.Prefix()` — `CheckSegmentFlagsCommons.s_currentSegmentID` for `RefreshRoadFence` paths.

Commit: [`18a50d2`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/18a50d2e58802dfaadaab8d01ee8c7ed31304d12).

### 7. Network Skins identity

`ANImplementation.ID` restored to `"Adaptive Roads"`.

Commit: [`84f1fca`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/84f1fcaf9fd3cf22591ee0080b6617f25f4fa4bd).

### 8. Unified UI

`ARTool.Awake()` / `VBSTool.Awake()` — `UUIHelpers.GetFullPath()`; preview image restored.

Commit: [`0952e85`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/0952e856d40150d5e5eb6c4b447f2018b315e4e8).

### 9. Repository and release preparation

Commits: [`0313cbb`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/0313cbb1afdbba172a3caeffc389c0a94125bf54), [`8fce2b5`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/8fce2b5801e095a32f6e490dfe683e1d0ddda34b), [`d24e728`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/d24e7281faaee70631d12e23d70155e9be508db3), [`d37a28f`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/d37a28fba8a5856d165f6987b25f4829d851d394), [`05bd2f0`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/05bd2f0c161ce6ad4c51fd42ee1fb8e6804e9764), [`7d8c0b4`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/7d8c0b47640b1ee06c4898530a268415d129862f); `test-builds`: [`32a539f`](https://github.com/SirSheikhsPears/AdaptiveNetworks/commit/32a539f49ad5cc72843b22243317bcb00e241824).
