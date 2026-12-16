namespace AdaptiveRoads.NSInterface {
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Globalization;
    using AdaptiveRoads.Data;
    using System.Threading;
    using ColossalFramework.Threading;
    using ColossalFramework.UI;
    using NetworkSkins.Helpers;
    using KianCommons;
    using KianCommons.Serialization;
    using AdaptiveRoads.Manager;
    using UnityEngine;
    using NetworkSkins.Persistence;
    using TextureUtil = KianCommons.UI.TextureUtil;
    using AdaptiveRoads.NSInterface.UI;
    using AdaptiveRoads.Data.NetworkExtensions;
    using System.Linq;
    using NetworkSkins.GUI;
    using NetworkSkins.Skins;
    using NetworkSkins.Skins.Modifiers;


    public class ANImplementation : NSIntegrationBase<ANImplementation> {
        public override string ID => "Adaptive Roads";

        public override int Index { get; set; }

        public override void OnSkinApplied(ICloneable data, InstanceID instanceID) {
            if (!LifeCycle.ConflictGuard.CanRun) return;
            try {
                Log.Called(data, instanceID);
                if (instanceID.Type == InstanceType.NetSegment) {
                    ushort segmentID = instanceID.NetSegment;
                    var prefab = segmentID.ToSegment().Info;
                    if (prefab?.GetMetaData() == null) return;
                    var customFlags = data as ARCustomFlags ?? new ARCustomFlags(prefab.m_lanes.Length);

                    if (customFlags.Lanes == null) return;
                    foreach (var lane in NetUtil.IterateLanes(segmentID))
                        if (lane.LaneIndex < 0 || lane.LaneIndex >= customFlags.Lanes.Length) return;
                    ref var segmentExt = ref segmentID.ToSegmentExt();
                    if (customFlags.SegmentUserValues is string encoded &&
                        ValueNames(prefab) is UserValueNames[] names &&
                        DecodeValues(names, encoded) is int[] values)
                        segmentExt.UserData.UserValues = values;
                    segmentExt.m_flags = segmentExt.m_flags.SetMaskedFlags(customFlags.Segment, NetSegmentExt.Flags.CustomsMask);

                    segmentExt.Start.m_flags = segmentExt.Start.m_flags.SetMaskedFlags(customFlags.SegmentEnd, NetSegmentEnd.Flags.CustomsMask);
                    segmentExt.End.m_flags = segmentExt.End.m_flags.SetMaskedFlags(customFlags.SegmentEnd, NetSegmentEnd.Flags.CustomsMask);

                    foreach (var lane in NetUtil.IterateLanes(segmentID)) {
                        ref var laneExt = ref lane.LaneID.ToLaneExt();
                        Log.Debug($"lane:{lane}");
                        Assertion.InRange(customFlags.Lanes, lane.LaneIndex);
                        laneExt.m_flags = laneExt.m_flags.SetMaskedFlags(customFlags.Lanes[lane.LaneIndex], NetLaneExt.Flags.CustomsMask);
                    }
                    Log.Succeeded($"segment:{segmentID} : " + customFlags);

                } else if (instanceID.Type == InstanceType.NetNode) {
                    ushort nodeID = instanceID.NetNode;
                    var prefab = nodeID.ToNode().Info;
                    if (prefab?.GetMetaData() == null) return;
                    var customFlags = data as ARCustomFlags ?? new ARCustomFlags(prefab.m_lanes.Length);

                    ref var nodeExt = ref nodeID.ToNodeExt();
                    nodeExt.m_flags = nodeExt.m_flags.SetMaskedFlags(customFlags.Node, NetNodeExt.Flags.CustomsMask);
                    Log.Succeeded($"node:{nodeID}) : " + customFlags);
                }
            } catch(Exception ex) { ex.Log(); }
        }

        #region persistency
        public override Version DataVersion => this.VersionOf();
        public override string Encode64(ICloneable data) {
            if (!LifeCycle.ConflictGuard.CanRun) return null;
            Log.Called();
            return data is ARCustomFlags customData ? XMLSerializerUtil.Serialize(customData) : null;
        }

        public override ICloneable Decode64(string base64Data, Version dataVersion) {
            if (!LifeCycle.ConflictGuard.CanRun) return null;
            Log.Called();
            return base64Data != null ? XMLSerializerUtil.Deserialize<ARCustomFlags>(base64Data) : null;
        }
        #endregion


        #region GUI

        public override Texture2D Icon {
            get {
                Log.Called();
                return TextureUtil.GetTextureFromFile("NS.png");
            }
        }
        public override string Tooltip => "Adaptive Networks";

        [HarmonyLib.HarmonyPatch, AdaptiveRoads.Patches.InGamePatch]
        private static class NetworkAnarchyMode {
            static FieldInfo? instanceField_;
            static PropertyInfo? active_, mode_;

            static bool Prepare(MethodBase? original) {
                if (original != null) return mode_ != null;
                mode_ = null;
                var type = Type.GetType("NetworkAnarchy.NetworkAnarchy, NetworkAnarchy");
                var mode = type?.GetProperty("mode");
                if (type == null || mode == null) return false;
                var setter = mode.GetSetMethod();
                instanceField_ = type.GetField("instance", BindingFlags.Public | BindingFlags.Static);
                active_ = type.GetProperty("IsActive");
                const BindingFlags fields = BindingFlags.Instance | BindingFlags.NonPublic;
                bool valid = setter != null && !setter.IsStatic && setter.DeclaringType == type &&
                    mode.GetGetMethod() != null && mode.GetIndexParameters().Length == 0 &&
                    mode.PropertyType.IsEnum && Enum.GetUnderlyingType(mode.PropertyType) == typeof(int) &&
                    instanceField_?.FieldType == type && active_?.PropertyType == typeof(bool) &&
                    type.GetField("m_mode", fields)?.FieldType == mode.PropertyType &&
                    type.GetField("_activated", fields)?.FieldType == typeof(bool);
                if (valid) mode_ = mode;
                return valid && NSHelpers.GetSupportedNS()?.isEnabled == true;
            }

            static MethodBase TargetMethod() => mode_!.GetSetMethod();

            static void Prefix(int ___m_mode, bool ____activated, out int? __state) =>
                __state = ____activated && ANImplementation.Instance != null && NSHelpers.HasAPI()
                    ? ___m_mode : (int?)null;

            static void Postfix(object __instance, int ___m_mode, int? __state) {
                if (!__state.HasValue || __state.Value == ___m_mode) return;
                try { ANImplementation.Instance?.QueueMode(__instance); }
                catch (Exception ex) { ex.Log(); }
            }

            internal static NetInfo? ForcedElevation(NetInfo ground, object? sender = null) {
                if (mode_ == null) return null;
                var na = instanceField_?.GetValue(null) as UnityEngine.Object;
                if (na == null || (sender != null && !ReferenceEquals(na, sender)) ||
                    !(active_?.GetValue(na, null) is true)) return null;
                var mode = mode_.GetValue(na, null) as Enum;
                return mode?.ToString() switch {
                    "Ground" => ground,
                    "Elevated" => AssetEditorRoadUtils.TryGetElevated(ground),
                    "Bridge" => AssetEditorRoadUtils.TryGetBridge(ground),
                    "Tunnel" => AssetEditorRoadUtils.TryGetTunnel(ground),
                    _ => null
                };
            }
        }

        private int modeRequest_;

        private void QueueMode(object sender) {
            var main = Dispatcher.mainSafe;
            var panel = subContainer_;
            if (main == null || ReferenceEquals(panel, null)) return;
            int request = Interlocked.Increment(ref modeRequest_);

            bool Current() => request == Thread.VolatileRead(ref modeRequest_) && ReferenceEquals(this, Instance) &&
                LifeCycle.ConflictGuard.CanRun && LifeCycle.LifeCycle.LevelReady && NSHelpers.HasAPI() &&
                panel != null && panel == subContainer_ && panel.isVisible && panel.Ground != null &&
                ReferenceEquals(panel.Model, ARCustomFlags) && panel.Ground == BasePrefab;

            void Schedule() {
                try {
                    if (Current()) panel.StartCoroutine(SelectAfterPicker());
                } catch (Exception ex) { ex.Log(); }
            }

            System.Collections.IEnumerator SelectAfterPicker() {
                yield return null;
                try {
                    if (!Current()) yield break;
                    var target = NetworkAnarchyMode.ForcedElevation(panel.Ground, sender);
                    if (target != null) SelectElevation(target);
                } catch (Exception ex) { ex.Log(); }
            }

            if (Dispatcher.currentSafe == main) Schedule();
            else main.Dispatch(Schedule);
        }

        UIPanel container_;
        AR_NS_FlagsPanel subContainer_;
        private NetInfo? initializedFamily_;
        public override void BuildPanel(UIPanel panel) {
            if (!LifeCycle.ConflictGuard.CanRun || panel == null || EditPrefab == null) return;
            try {
                Log.Called();
                var ground = BasePrefab;
                if (!ReferenceEquals(panel, container_) && ground != null && initializedFamily_ != ground &&
                    LifeCycle.LifeCycle.LevelReady) {
                    initializedFamily_ = ground;
                    try {
                        var target = NetworkAnarchyMode.ForcedElevation(ground);
                        if (target != null) EditPrefab = target;
                    } catch (Exception ex) { ex.Log(); }
                }
                container_ = panel;
                var mask = EditPrefab.GatherARCustomFlags();
                ARCustomFlags = ReadSelection(EditPrefab, out var values, mask) ?? new ARCustomFlags(EditPrefab.m_lanes.Length);
                subContainer_ = panel.AddUIComponent<AR_NS_FlagsPanel>();
                subContainer_.Ground = ground;
                subContainer_.Shared = mask;
                subContainer_.Model = ARCustomFlags;
                subContainer_.Values = values;
                Log.Succeeded();
            } catch (Exception ex) { ex.Log(); }
        }

        public override void RefreshUI() {
            if (!LifeCycle.ConflictGuard.CanRun || container_ == null || EditPrefab == null) return;
            try {
                Log.Called();
                if (subContainer_ != null && subContainer_.Ground == BasePrefab &&
                    ReferenceEquals(subContainer_.Model, ARCustomFlags)) return;
                if (subContainer_ != null) GameObject.Destroy(subContainer_.gameObject);
                BuildPanel(container_);
            } catch (Exception ex) { ex.Log(); }
        }
        #endregion

        #region controller
        internal NetInfo BasePrefab {
            get {
                var host = NetworkSkinPanelController.Instance;
                return host != null && host.CustomPanelControllers.TryGetValue(ID, out var panel)
                    ? panel.Prefab : null;
            }
        }
        internal NetInfo EditPrefab { get; private set; }
        internal ARCustomFlags ARCustomFlags;
        private ARCustomFlags import_;

        internal void SelectElevation(NetInfo info) {
            if (!LifeCycle.ConflictGuard.CanRun || info == null || info == EditPrefab) return;
            var family = BasePrefab;
            if (!family.AllElevations().Contains(info)) return;
            initializedFamily_ = family;
            ARCustomFlags = null;
            EditPrefab = info;
            RefreshUI();
        }

        private static string GetFlagKey(Enum flag) =>
            $"MOD_AR_{flag.GetType().DeclaringType.Name}_{flag}";

        private static string GetFlagKey(Enum flag, int laneIndex) =>
            laneIndex < 0 ? GetFlagKey(flag) : GetLaneFlagKey(laneIndex: laneIndex, flag: flag);

        private static string GetLaneFlagKey(int laneIndex, Enum flag) =>
            $"MOD_AR_lanes[{laneIndex}]_{flag}";
        

        public bool IsDefault => EditPrefab != null &&
            (ARCustomFlags?.IsDefault() ?? (ReadSelection(EditPrefab, out _) == null));

        public override bool Enabled => LifeCycle.ConflictGuard.CanRun &&
            BasePrefab.AllElevations().Any(info => info.QualifiedFlags().Any() || ValueNames(info) != null);

        private const string ValuesKey = "MOD_AR_SegmentUserValues";

        internal static UserValueNames[]? ValueNames(NetInfo info) {
            var names = info?.GetMetaData()?.UserDataNamesSet?.Segment?.ValueNames;
            if (names == null || names.Length == 0) return null;
            foreach (var name in names)
                if (name.Items == null || name.Items.Length == 0 || Array.IndexOf(name.Items, null) >= 0)
                    return null;
            return names;
        }

        private static bool Valid(UserValueNames[] names, int[] values) {
            if (names.Length != values.Length) return false;
            for (int i = 0; i < names.Length; ++i)
                if (values[i] < 0 || values[i] >= names[i].Items.Length) return false;
            return true;
        }

        private static int[]? DecodeValues(UserValueNames[] names, string encoded) {
            var parts = encoded.Split(',');
            if (parts.Length != names.Length) return null;
            var values = new int[names.Length];
            for (int i = 0; i < parts.Length; ++i)
                if (!int.TryParse(parts[i], NumberStyles.None, CultureInfo.InvariantCulture, out values[i]))
                    return null;
            return Valid(names, values) ? values : null;
        }

        private static string EncodeValues(int[] values) =>
            string.Join(",", Array.ConvertAll(values, v => v.ToString(CultureInfo.InvariantCulture)));

        internal void ChangeValue(int[] values, int slot, int value) {
            if (!LifeCycle.ConflictGuard.CanRun || values[slot] == value ||
                !(ValueNames(EditPrefab) is UserValueNames[] names) ||
                value < 0 || value >= names[slot].Items.Length) return;
            values[slot] = value;
            string encoded = EncodeValues(values);
            ActiveSelectionData.Instance.SetValue(EditPrefab, ValuesKey, encoded);
            ARCustomFlags.SegmentUserValues = encoded;
            Change();
        }

        private bool PickValues(ushort id, NetInfo info) {
            var names = ValueNames(info);
            if (names == null) return false;
            var source = id.ToSegmentExt().UserData.UserValues;
            var values = source == null ? new int[names.Length] : (int[])source.Clone();
            if (!Valid(names, values)) return false;
            string encoded = EncodeValues(values);
            var store = ActiveSelectionData.Instance;
            if (store.GetValue(info, ValuesKey) != encoded) {
                store.SetValue(info, ValuesKey, encoded);
                ARCustomFlags = null;
            }
            return true;
        }

        public override void LoadWithData(ICloneable data) {
            if (!LifeCycle.ConflictGuard.CanRun) return;
            Interlocked.Increment(ref modeRequest_);
            import_ = null;
            try {
                var family = BasePrefab;
                if (family == null || !family.AllElevations().Contains(EditPrefab))
                    LoadActiveSelection();
                if (family == null) return;
                var field = ReflectionHelpers.GetField<NetworkSkins.Tool.PipetteTool>(
                    "HoveredSegmentId", throwOnError: false);
                if (!(field?.GetValue(null) is ushort id) || !NetUtil.IsSegmentValid(id)) return;
                var skins = NetworkSkinManager.SegmentSkins;
                if (skins == null || id >= skins.Length) return;
                var skin = skins[id];
                var info = id.ToSegment().Info;
                if (info == null || (skin != null && skin.Prefab != info) ||
                    !family.AllElevations().Contains(info)) return;
                var mod = skin?.Modifiers.OfType<CustomDataCollectionModifier>().FirstOrDefault();
                if (!ReferenceEquals(mod?.Data?[ID], data)) return;
                if (data is ARCustomFlags source && source.Lanes != null) import_ = source.Clone();
                bool picked = false;
                try { picked = PickValues(id, info); }
                catch (Exception ex) { ex.Log(); }
                if (import_ == null && !picked) return;
                initializedFamily_ = family;
                if (EditPrefab != info) ARCustomFlags = null;
                EditPrefab = info;
            } catch (Exception ex) { ex.Log(); }
        }

        public override void LoadActiveSelection() {
            if (!LifeCycle.ConflictGuard.CanRun) return;
            import_ = null;
            initializedFamily_ = null;
            EditPrefab = BasePrefab;
            ARCustomFlags = null;
        }

        private static ARCustomFlags ReadSelection(NetInfo info, out int[]? values, ARCustomFlags mask = null) {
            ARCustomFlags result = null;
            values = null;
            if (ValueNames(info) is UserValueNames[] names &&
                ActiveSelectionData.Instance.GetValue(info, ValuesKey) is string encoded &&
                (values = DecodeValues(names, encoded)) != null)
                result = new ARCustomFlags(info.m_lanes.Length) { SegmentUserValues = encoded };
            foreach (var pair in mask?.IterateAll() ?? info.QualifiedFlags()) {
                string key = GetFlagKey(pair.Key, pair.Value);
                if (ActiveSelectionData.Instance.GetBoolValue(info, key) != true) continue;
                if (result == null) result = new ARCustomFlags(info.m_lanes.Length);
                result.AddFlag(pair.Key, pair.Value);
            }
            return result;
        }

        public override void SaveActiveSelection() {
            var source = import_;
            import_ = null;
            if (!LifeCycle.ConflictGuard.CanRun || source == null) return;
            try {
                foreach (var pair in EditPrefab.QualifiedFlags()) {
                    int i = pair.Value;
                    if (i >= source.Lanes.Length) continue;
                    if (WriteSelection(pair.Key, i, source.HasFlag(pair.Key, i)))
                        ARCustomFlags = null;
                }
            } catch (Exception ex) { ex.Log(); }
        }

        private bool WriteSelection(Enum flag, int i, bool on) {
            var store = ActiveSelectionData.Instance;
            string key = GetFlagKey(flag, i);
            if ((store.GetBoolValue(EditPrefab, key) == true) == on) return false;
            if (on) store.SetBoolValue(EditPrefab, key, true);
            else store.ClearValue(EditPrefab, key);
            return true;
        }

        public override void Reset() {
            if (!LifeCycle.ConflictGuard.CanRun) return;
            try {
                import_ = null;
                ARCustomFlags = null;
                foreach (var info in BasePrefab.AllElevations().Distinct()) {
                    ActiveSelectionData.Instance.ClearValue(info, ValuesKey);
                    foreach (var pair in info.QualifiedFlags())
                        ActiveSelectionData.Instance.ClearValue(info, GetFlagKey(pair.Key, pair.Value));
                }
            } catch (Exception ex) { ex.Log(); }
        }

        public void Change() { if (LifeCycle.ConflictGuard.CanRun) this.OnControllerChanged(); }

        internal void Change(Enum flag, bool value, int i = -1) {
            if (!LifeCycle.ConflictGuard.CanRun) return;
            if (WriteSelection(flag, i, value)) Change();
        }

        public override Dictionary<NetInfo, ICloneable> BuildCustomData() {
            if (!LifeCycle.ConflictGuard.CanRun) return null;
            try {
                Log.Called();
                var ret = new Dictionary<NetInfo, ICloneable>();
                foreach (var elevationInfo in BasePrefab.AllElevations().Distinct()) {
                    var elevationFlag = ReadSelection(elevationInfo, out _);
                    if (elevationFlag != null) {
                        ret[elevationInfo] = elevationFlag;
                    }
                }
                return ret.LogRet();
            } catch(Exception ex) { ex.Log();}
            return null;
        }
    #endregion

    }
}
