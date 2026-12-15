namespace AdaptiveRoads.NSInterface.UI {
    using AdaptiveRoads.Data.NetworkExtensions;
    using AdaptiveRoads.Manager;
    using AdaptiveRoads.Util;
    using ColossalFramework.UI;
    using KianCommons;
    using KianCommons.UI;
    using System;
    using System.Linq;
    using UnityEngine;
    using static KianCommons.Assertion;
    using static KianCommons.ReflectionHelpers;

    public class AR_NS_FlagsPanel : UIPanel {
        internal int HoveredLaneIndex { get; private set; } = -1;
        static ANImplementation Impl => ANImplementation.Instance;
        static NetInfo Prefab => Impl.EditPrefab;
        internal NetInfo Ground;
        internal ARCustomFlags Shared;
        internal ARCustomFlags Model;

        public override void Awake() {
            try {
                base.Awake();
                LogCalled();
                name = "AR_NS_MainPanel";
                atlas = TextureUtil.Ingame;

                autoLayout = true;
                autoLayoutDirection = LayoutDirection.Vertical;
                autoFitChildrenHorizontally = true;
                autoFitChildrenVertically = true;
                autoLayoutPadding = new RectOffset(0, 0, 0, 5);
                padding = default;
            } catch(Exception ex) {
                ex.Log();
            }
        }

        public override void Start() {
            try {
                base.Start();
                LogCalled();
                if (Prefab == null || Model == null || !ReferenceEquals(Model, Impl.ARCustomFlags)) return;
                var slots = new[] { Ground, AssetEditorRoadUtils.TryGetElevated(Ground),
                    AssetEditorRoadUtils.TryGetBridge(Ground), AssetEditorRoadUtils.TryGetSlope(Ground),
                    AssetEditorRoadUtils.TryGetTunnel(Ground) };
                var names = new[] { "Ground", "Elevated", "Bridge", "Slope", "Tunnel" };
                var variants = slots.Where(v => v != null).Distinct().ToArray();
                if (variants.Length > 1) {
                    var list = AddUIComponent<KianCommons.UI.Helpers.UIDropDownExt>();
                    list.width = 220;
                    list.items = variants.Select(v => names[Array.IndexOf(slots, v)]).ToArray();
                    list.selectedIndex = Array.IndexOf(variants, Prefab);
                    list.eventSelectedIndexChanged += (_, i) => {
                        if (ReferenceEquals(Model, Impl.ARCustomFlags) && i >= 0 && i < variants.Length)
                            Impl.SelectElevation(variants[i]);
                    };
                }
                if (Shared.Segment != default) {
                    AddSegmentFlags(this);
                }
                for (int i = 0; i < Shared.Lanes.Length; ++i) {
                    if (Shared.Lanes[i] != 0) AddLaneFlags(this, i, Shared.Lanes[i]);
                }
                if(Shared.SegmentEnd != default) {
                    AddSegmentEndFlags(this);
                }
                if(Shared.Node != default) {
                    AddNodeFlags(this);
                }
                SizeChanged(default, default);
            } catch(Exception ex) { ex.Log(); }
        }

        public void AddSegmentFlags(UIPanel container) {
            LogCalled();
            AssertNotNull(container, "container");

            var subPanel = AddPanel(container, 1);
            var mask = Shared.Segment;
            foreach(var flag in mask.ExtractPow2Flags()) {
                SegmentFlagToggle.Add(subPanel, flag);
            }

        }

        public void AddLaneFlags(UIPanel container, int laneIndex, NetLaneExt.Flags mask) {
            try {
                LogCalled(container, laneIndex, mask);

                var laneContainer = LanePanelCollapsable.Add(container, laneIndex, mask);

                laneContainer.eventMouseEnter += (_, __) => HoveredLaneIndex = laneIndex;
                laneContainer.eventMouseLeave += (_, __) => {
                    if(HoveredLaneIndex == laneIndex)
                        HoveredLaneIndex = -1;
                };
            } catch(Exception ex) {
                Log.Exception(ex);
            }
        }


        public void AddSegmentEndFlags(UIPanel container) {
            AssertNotNull(container, "container");
            var subPanel = AddPanel(container, 1);

            var mask = Shared.SegmentEnd;
            foreach(var flag in mask.ExtractPow2Flags()) {
                SegmentEndFlagToggle.Add(subPanel, flag: flag);
            }
        }

        public void AddNodeFlags(UIPanel container) {
            AssertNotNull(container, "container");
            var subPanel = AddPanel(container, 1);

            var mask = Shared.Node;
            foreach(var flag in mask.ExtractPow2Flags()) {
                NodeFlagToggle.Add(subPanel, flag);
            }
        }

        private void SizeChanged(UIComponent _, Vector2 __) {
            eventSizeChanged -= SizeChanged;
            var lpcs = GetComponentsInChildren<LanePanelCollapsable>();
            if(lpcs.Length > 0) {
                foreach(var lpc in lpcs) lpc.Shrink();
                FitChildren();
                foreach(var lpc in lpcs) lpc.FitParent();
            }
            autoFitChildrenHorizontally = true;
            autoFitChildrenVertically = true;
            eventSizeChanged += SizeChanged;
        }

        public static UIPanel AddPanel(UIPanel parent, int layoutPadding) {
            UIPanel panel = parent.AddUIComponent<UIPanel>();
            panel.autoLayout = true;
            panel.autoFitChildrenHorizontally = panel.autoFitChildrenVertically = true;
            panel.autoLayoutDirection = LayoutDirection.Vertical;
            panel.autoLayoutPadding = new RectOffset(0, 0, 0, 0);
            panel.padding = default;
            return panel;
        }

        static UIPanel AddSpacePanel(UIPanel parent, int space) {
            var panel = parent.AddUIComponent<UIPanel>();
            panel.height = space;
            panel.width = 220;
            return panel;
        }
    }
}