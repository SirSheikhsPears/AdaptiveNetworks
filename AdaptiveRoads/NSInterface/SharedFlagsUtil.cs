namespace AdaptiveRoads.NSInterface {
    using AdaptiveRoads.Manager;
    using ColossalFramework;
    using KianCommons;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Xml.Linq;

    internal static class SharedFlagsUtil {
        public static CustomFlags GatherAllFlags(this NetInfo baseInfo) =>
                baseInfo.AllElevations()
                .Select(info => info?.GetMetaData()?.UsedCustomFlags ?? CustomFlags.None)
                .Or();

        internal static IEnumerable<KeyValuePair<Enum, int>> QualifiedFlags(this NetInfo info) {
            var meta = info?.GetMetaData();
            if (meta == null) yield break;
            foreach (Enum flag in meta.UsedCustomFlags) {
                if (!(flag is NetLaneExt.Flags) && info.GetCustomFlagName(flag) != null)
                    yield return new KeyValuePair<Enum, int>(flag, -1);
            }
            if (meta.UsedCustomFlags.Lane == 0 || meta.CustomLaneFlagNames == null) yield break;
            for (int i = 0; i < info.m_lanes.Length; ++i) {
                var names = meta.CustomLaneFlagNames.GetOrDefault(i);
                if (names == null || names.Count == 0) continue;
                var used = meta.GetUsedCustomFlagsLane(i) & meta.UsedCustomFlags.Lane;
                foreach (NetLaneExt.Flags bit in used.ExtractPow2Flags()) {
                    if (info.GetCustomFlagName(bit, i) != null)
                        yield return new KeyValuePair<Enum, int>(bit, i);
                }
            }
        }

        public static ARCustomFlags GatherARCustomFlags(this NetInfo? info) {
            var mask = new ARCustomFlags(info?.m_lanes.Length ?? 0);
            foreach (var pair in info.QualifiedFlags()) mask.AddFlag(pair.Key, pair.Value);
            return mask;
        }

        public static string GetSharedName(this NetInfo baseInfo, Enum flag) {
            string name = null;
            foreach (NetInfo info in baseInfo.AllElevations()) {
                if (info?.GetCustomFlagName(flag) is string name2) {
                    if(name == null) {
                        name = name2;
                    } else if (!SameName(name, name2)) {
                        return null; // inconsistent
                    }
                }
            }
            return name;
        }

        public static string GetSharedName(this NetInfo baseInfo, NetLaneExt.Flags flag, int laneIndex) {
            string name = null;
            foreach (NetInfo info in baseInfo.AllElevations()) {
                if (info?.GetCustomFlagName(flag, laneIndex) is string name2) {
                    if (name == null) {
                        name = name2;
                    } else if (!SameName(name, name2)) {
                        return null; // inconsistent
                    }
                }
            }
            return name;
        }

        static bool SameName(string a, string b) => a.Remove(" ") == b.Remove(" ");
        
        public static string GetMergedName(this NetInfo baseInfo, Enum flag) {
            var names = new HashSet<string>();
            foreach (NetInfo info in baseInfo.AllElevations()) {
                if (info?.GetCustomFlagName(flag) is string name2) {
                    names.Add(name2);
                }
            }
            return names.Join(" | ");
        }

        public static string GetMergedName(this NetInfo baseInfo, NetLaneExt.Flags flag, int laneIndex) {
            var names = new HashSet<string>();
            foreach (NetInfo info in baseInfo.AllElevations()) {
                if (info?.GetCustomFlagName(flag, laneIndex) is string name2) {
                    names.Add(name2);
                }
            }
            return names.Join(" | ");
        }

        public static string GetCustomFlagName(this NetInfo netInfo, Enum flag) {
            string name = CustomFlagAttribute.GetName(flag, netInfo);
            if (!name.IsNullOrWhiteSpace())
                return name;
            else
                return null;
        }

        public static string GetCustomFlagName(this NetInfo info, NetLaneExt.Flags flag, int laneIndex) {
            string name = info.
                GetMetaData()?.
                CustomLaneFlagNames?.
                GetOrDefault(laneIndex)?.
                GetorDefault(flag);
            if (!name.IsNullOrWhiteSpace())
                return name;
            else return null;
        }

        static T GetOrDefault<T>(this T[] ar, int index) {
            if (ar.Length > index && index >=0)
                return ar[index];
            else 
                return default;
        }

        static void TrySet<T>(this T[] ar, int index, T value) {
            Assertion.GTEq(index, 0, "index:" + index);
            if (ar.Length > index && index >= 0)
                ar[index] = value;
        }
    }
}
