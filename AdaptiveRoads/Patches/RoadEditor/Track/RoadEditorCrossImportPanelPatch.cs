namespace AdaptiveRoads.Patches.RoadEditor.Track {
    using AdaptiveRoads.Manager;
    using AdaptiveRoads.UI.RoadEditor;
    using static KianCommons.ReflectionHelpers;
    using ColossalFramework;
    using HarmonyLib;
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;
    using KianCommons;
    using ColossalFramework.UI;
    using System.Linq;
    using KianCommons.Patches;
    using NetworkSkins.GUI.UIFastList;
    using System.Reflection;
    using System.Reflection.Emit;
    using AdaptiveRoads.Util;
    using System;

    [HarmonyPatch(typeof(RoadEditorCrossImportPanel))]
    public static class RoadEditorCrossImportPanelPatch {
        [HarmonyPatch("HasModels")]
        [HarmonyPostfix]
        public static void HasModelsPostfix(NetInfo info, ref bool __result) {
            if(__result) return;

            var infoExt = info?.GetMetaData();
            if(infoExt == null) return;

            foreach(var track in infoExt.Tracks) {
                if(track.m_material?.shader) {
                    __result = true;
                    return;
                }
            }
        }

        [HarmonyPatch("PopulateModelList")]
        [HarmonyPrefix]
        private static bool PopulateModelListPrefix(UIListBox ___m_RoadListbox, NetInfo[] ___m_FilteredRoads,
            UIListBox ___m_ModelListbox, UIButton ___m_ImportButton, ref RoadEditorCrossImportPanel.ModelWrapper[] ___m_FilteredModels) {
            int index = ___m_RoadListbox.selectedIndex;
            if (___m_FilteredRoads != null && index >= 0 && index < ___m_FilteredRoads.Length) {
                ___m_ModelListbox.Enable();
                return true;
            }
            ___m_ImportButton.Disable();
            ___m_ModelListbox.Disable();
            ___m_FilteredModels = new RoadEditorCrossImportPanel.ModelWrapper[0];
            ___m_ModelListbox.items = new string[0];
            return false;
        }

        [HarmonyPatch("PopulateModelList")]
        [HarmonyPostfix]
        public static void PopulateModelListPostfix(
            UIListBox ___m_ModelListbox,
            UIListBox ___m_RoadListbox,
            UIButton ___m_ImportButton,
            NetInfo[] ___m_FilteredRoads,
            ref RoadEditorCrossImportPanel.ModelWrapper[] ___m_FilteredModels) {
            int index = ___m_RoadListbox.selectedIndex;
            if (___m_FilteredRoads == null || index < 0 || index >= ___m_FilteredRoads.Length) return;
            NetInfo netInfo = ___m_FilteredRoads[index];

            var infoExt = netInfo?.GetMetaData();
            if((infoExt?.Tracks).IsNullorEmpty()) return;

            var modelWrappers = new List<RoadEditorCrossImportPanel.ModelWrapper>(10);
            var listboxItems = new List<string>(10);
            foreach(var trackInfo in infoExt.Tracks) {
                if(trackInfo.m_material.shader ) {
                    var segmentInfo = new NetInfo.Segment {
                        m_material = trackInfo.m_material,
                        m_mesh = trackInfo.m_mesh,
                        m_lodMaterial = trackInfo.m_lodMaterial,
                        m_lodMesh = trackInfo.m_lodMesh,
                    };
                    var modelWrapper = new RoadEditorCrossImportPanel.ModelWrapper(segmentInfo);
                    modelWrappers.Add(modelWrapper);
                    listboxItems.Add(modelWrapper.Name + " (Track)");
                }
            }
            if(modelWrappers.Count == 0) return;

            ___m_FilteredModels = ___m_FilteredModels.Concat(modelWrappers).ToArray(); ;
            ___m_ModelListbox.items = ___m_ModelListbox.items.Concat(listboxItems).ToArray();

            if(___m_ModelListbox.items.Length > 0) {
                ___m_ModelListbox.selectedIndex = 0;
                ___m_ImportButton.Enable();
            }
        }

        [HarmonyPatch("PopulateRoadList")]
        [HarmonyPostfix]
        public static void PopulateRoadListPostfix(RoadEditorCrossImportPanel __instance, UIListBox ___m_RoadListbox,
            NetInfo[] ___m_FilteredRoads) {
            SetupSearch(__instance, ___m_RoadListbox, ___m_FilteredRoads);
            Log.Called("SelectedInex=" + SelectedInex);
            if (SelectedInex < 0) return;
            if (___m_RoadListbox.items.Length > SelectedInex) {
                ___m_RoadListbox.selectedIndex = SelectedInex;
            } else {
                Log.Error($"Selected index is too large. " +
                    $"SelectedInex={SelectedInex} itemcount={___m_RoadListbox.items.Length} ");
            }
        }

        private static void SetupSearch(RoadEditorCrossImportPanel panel, UIListBox roads, NetInfo[] allRoads) {
            const string name = "ANRImportRoadSearch";
            var search = panel.component.Find<EditorTextField>(name);
            if (search == null) {
                search = AddSearch(roads, name);
                PropertyChangedEventHandler<string> changed = (field, text) => (field.objectUserData as Action<string>)?.Invoke(text);
                search.eventTextChanged += changed;
                search.eventTextCancelled += changed;
                panel.component.eventVisibilityChanged += (_, visible) => { if (!visible) search.objectUserData = null; };
            }

            search.objectUserData = null;
            search.text = string.Empty;
            var allLabels = roads.items;
            var visibleRoads = allRoads;
            string previous = string.Empty;
            roads.isEnabled = allRoads.Length != 0;
            var roadData = GetField<RoadEditorCrossImportPanel>("m_FilteredRoads");
            var changeRoad = (PropertyChangedEventHandler<int>)Delegate.CreateDelegate(typeof(PropertyChangedEventHandler<int>),
                panel, GetMethod(typeof(RoadEditorCrossImportPanel), "PopulateModelList"));
            search.objectUserData = (Action<string>)(query => {
                if (query == previous || !panel.component.isVisible) return;
                int i = roads.selectedIndex;
                var selected = i >= 0 && i < visibleRoads.Length ? visibleRoads[i] : null;
                var nextRoads = allRoads;
                var labels = allLabels;
                if (query.Length != 0) {
                    var hits = new List<NetInfo>();
                    var captions = new List<string>();
                    for (int k = 0; k < allRoads.Length; ++k) {
                        if (allRoads[k].name.IndexOf(query, StringComparison.OrdinalIgnoreCase) < 0) continue;
                        hits.Add(allRoads[k]);
                        captions.Add(allLabels[k]);
                    }
                    nextRoads = hits.ToArray();
                    labels = captions.ToArray();
                }
                int next = Array.FindIndex(nextRoads, road => ReferenceEquals(road, selected));
                roads.eventSelectedIndexChanged -= changeRoad;
                try {
                    roads.items = labels;
                    roadData.SetValue(panel, nextRoads);
                    roads.selectedIndex = next;
                    roads.isEnabled = nextRoads.Length != 0;
                    if (next < 0 && selected != null) changeRoad(roads, -1);
                    visibleRoads = nextRoads;
                    previous = query;
                } finally {
                    roads.eventSelectedIndexChanged += changeRoad;
                }
            });
        }

        private static EditorTextField AddSearch(UIListBox roads, string name) {
            var contents = roads.parent;
            var root = contents.parent;
            var top = contents.relativePosition;
            var field = root.AddUIComponent<EditorTextField>();
            field.cachedName = name;
            var anchor = contents.anchor;
            try {
                contents.anchor = UIAnchorStyle.Left | UIAnchorStyle.Bottom;
                root.height += 28f;
            } finally {
                contents.anchor = anchor;
            }
            contents.relativePosition = top + new Vector3(0f, 28f);
            field.size = new Vector2(roads.width, 24f);
            field.horizontalAlignment = UIHorizontalAlignment.Left;
            field.relativePosition = top + new Vector3(roads.relativePosition.x, 2f);
            field.zOrder = contents.zOrder;
            root.CenterToParent();
            return field;
        }

        [HarmonyPatch("PopulateRoadList")]
        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> PopulateRoadListTranspiler(IEnumerable<CodeInstruction> instructions) {
            foreach (var instruction in instructions) {
                yield return instruction;
                if (instruction.Calls(nameof(FastList<NetInfo>.ToArray))) {
                    MethodInfo mSortRoads = typeof(RoadEditorCrossImportPanelPatch).GetMethod("SortRoads", throwOnError: true);
                    yield return new CodeInstruction(OpCodes.Call, mSortRoads);
                }
            }
        }

        public static int SelectedInex;
        public static NetInfo[] SortRoads(NetInfo[] roads) {
            Log.Called("input road count=" + roads.Length);
            var groups = RoadFamilyUtil.BuildFamilies(roads);

            HashSet<NetInfo> original = new HashSet<NetInfo>(roads);
            HashSet<NetInfo> result = new HashSet<NetInfo>();
            foreach (var family in groups) {
                foreach(NetInfo info in family) {
                    if (original.Contains(info)) {
                        result.Add(info);
                    }
                }
            }

            roads = result.ToArray();
            SelectedInex = roads.FindIndex(item => item == NetUtil.netTool.Prefab);
            Log.Info("output road count=" + roads.Length);
            return roads;
        }
    }
}
