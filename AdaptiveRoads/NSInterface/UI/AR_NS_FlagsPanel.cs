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
        internal int[]? Values;

        public override void Awake() {
            try {
                base.Awake();
                LogCalled();
                name = "AR_NS_MainPanel";
                atlas = TextureUtil.Ingame;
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
                ElevationList list = null;
                if (variants.Length > 1) {
                    list = AddUIComponent<ElevationList>();
                    list.width = 220;
                    // Route the arrow's bubbling click through ElevationList.OnClick.
                    list.triggerButton = list;
                    list.eventDropdownOpen += PositionPopup;
                    list.eventVisibilityChanged += (sender, visible) => {
                        if (!visible) ((UIDropDown)sender).ClosePopup(false);
                    };
                    list.items = variants.Select(v => names[Array.IndexOf(slots, v)]).ToArray();
                    list.selectedIndex = Array.IndexOf(variants, Prefab);
                    list.eventSelectedIndexChanged += (_, i) => {
                        if (ReferenceEquals(Model, Impl.ARCustomFlags) && i >= 0 && i < variants.Length)
                            Impl.SelectElevation(variants[i]);
                    };
                }

                var viewport = AddUIComponent<UIScrollablePanel>();
                viewport.clipChildren = viewport.builtinKeyNavigation = true;
                viewport.scrollWheelDirection = UIOrientation.Vertical;
                viewport.autoReset = false;
                var content = viewport.AddUIComponent<UIPanel>();
                content.relativePosition = Vector3.zero;
                content.autoLayoutDirection = LayoutDirection.Vertical;
                content.autoLayoutPadding = new RectOffset(0, 0, 0, 5);
                if (Shared.Segment != default) {
                    AddSegmentFlags(content);
                }
                AddValues(content, Prefab);
                for (int i = 0; i < Shared.Lanes.Length; ++i) {
                    if (Shared.Lanes[i] != 0) AddLaneFlags(content, i, Shared.Lanes[i]);
                }
                if(Shared.SegmentEnd != default) {
                    AddSegmentEndFlags(content);
                }
                if(Shared.Node != default) {
                    AddNodeFlags(content);
                }
                content.autoLayout = content.autoFitChildrenVertically = true;
                SizeView(list, viewport, content);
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

        void AddValues(UIPanel content, NetInfo info) {
            var names = ANImplementation.ValueNames(info);
            if (names == null) return;
            var values = Values ?? new int[names.Length];
            for (int i = 0; i < names.Length; ++i) {
                int slot = i;
                var row = AddPanel(content, 0);
                row.AddUIComponent<UILabel>().text = names[i].Title + ":";
                var list = row.AddUIComponent<ValueList>();
                list.items = names[i].Items;
                list.selectedIndex = values[i];
                list.eventSelectedIndexChanged += (_, index) => {
                    if (list.isVisible && list.isEnabled && Impl != null && Prefab == info &&
                        ReferenceEquals(Model, Impl.ARCustomFlags))
                        Impl.ChangeValue(values, slot, index);
                };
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

        void SizeView(UIDropDown list, UIScrollablePanel viewport, UIPanel content) {
            var shell = (UIPanel)parent;
            var host = (UIPanel)shell.parent;
            var corner = host.autoLayoutStart;
            bool bottom = corner == LayoutStart.BottomLeft || corner == LayoutStart.BottomRight;
            float screen = GetUIView().GetScreenResolution().y;
            float y = host.absolutePosition.y;
            float available = bottom ? y + host.height : screen - y;
            float limit = Mathf.Floor(Mathf.Min(2f * screen / 3f, available))
                - shell.padding.vertical - shell.autoLayoutPadding.vertical;
            // A saved toolbar can have its bottom edge below the screen.
            float outside = Mathf.Ceil(Mathf.Max(0f, available - screen));
            float top = bottom ? 0f : outside;
            if (list != null) list.relativePosition = new Vector3(0, top);
            if (content.childCount == 0) {
                if (list != null) size = new Vector2(list.width, outside + list.height);
                return;
            }
            float header = list == null ? 0f : list.height + 5f;
            float body = Mathf.Max(0f, Mathf.Min(Mathf.Ceil(content.height), limit - outside - header));
            height = outside + header + body;
            viewport.relativePosition = new Vector3(0, top + header);
            viewport.height = body;
            var bar = KianCommons.UI.MessageBox.MessageBoxBase.AddScrollbar(this, viewport);

            float Natural(UIComponent item) =>
                item is LanePanelCollapsable lane ? lane.NaturalWidth : item.width;

            void FitWidth() {
                float w = list == null ? 0f : list.width;
                foreach (var item in content.components) w = Mathf.Max(w, Natural(item));
                w = Mathf.Ceil(w);
                if (w == content.width) return;
                content.width = viewport.width = w;
                width = w + bar.width;
                foreach (var item in content.components)
                    if (item is LanePanelCollapsable lane) lane.FitParent();
            }

            foreach (var item in content.components) {
                var source = (item as LanePanelCollapsable)?.Inner ?? item;
                float last = Natural(item);
                void Changed() {
                    float old = last;
                    last = Natural(item);
                    if (old != last && (last > content.width || Mathf.Ceil(old) >= content.width))
                        FitWidth();
                }
                source.eventSizeChanged += (_, __) => Changed();
                if (source != item) source.eventVisibilityChanged += (_, __) => Changed();
            }
            FitWidth();
        }

        // OpenPopup adds a child to the NSC root before eventDropdownOpen.
        private class ElevationList : KianCommons.UI.Helpers.UIDropDownExt {
            static void SkipLayout(UIComponent root, UIComponent child) {
                if (child is UIListBox) {
                    root.eventComponentAdded -= SkipLayout;
                    child.Hide();
                }
            }

            protected override void OnClick(UIMouseEventParameter p) {
                var root = GetRootContainer();
                root.eventComponentAdded += SkipLayout;
                try { base.OnClick(p); }
                finally { root.eventComponentAdded -= SkipLayout; }
            }

            protected override void OnKeyDown(UIKeyEventParameter p) {
                if (p.keycode != KeyCode.Space) {
                    base.OnKeyDown(p);
                    return;
                }
                var root = GetRootContainer();
                root.eventComponentAdded += SkipLayout;
                try { base.OnKeyDown(p); }
                finally { root.eventComponentAdded -= SkipLayout; }
            }
        }

        private sealed class ValueList : ElevationList {
            int original_ = -1;
            readonly System.Collections.Generic.List<UIComponent> watched_ = new();

            public override void Awake() {
                base.Awake();
                width = 220;
                ((UIButton)triggerButton).atlas = atlas;
                triggerButton = this;
                enableMouseWheel = false;
                autoListWidth = true;
                eventDropdownOpen += Open;
                eventDropdownClose += (UIDropDown d, UIListBox p, ref bool handled) => EndPreview();
                eventVisibilityChanged += (_, visible) => { if (!visible) Cancel(); };
                eventIsEnabledChanged += (_, enabled) => { if (!enabled) Cancel(); };
            }

            // The native list previews on mouse-down and arrow keys, even before Escape.
            protected override void OnSelectedIndexChanged() {
                if (original_ >= 0) m_SelectedIndex = original_;
                else base.OnSelectedIndexChanged();
            }

            void Open(UIDropDown list, UIListBox popup, ref bool handled) {
                original_ = selectedIndex;
                popup.eventItemClicked += (_, index) => Accept(index);
                popup.eventKeyDown += (_, key) => {
                    if (key.keycode == KeyCode.Return || key.keycode == KeyCode.Space)
                        Accept(popup.selectedIndex);
                };
                PositionPopup(list, popup, ref handled);
                for (UIComponent c = this; c != null; c = c.parent) {
                    watched_.Add(c);
                    c.eventPositionChanged += Moved;
                }
            }

            void Accept(int index) {
                Cancel();
                if (index >= 0 && index < items.Length) selectedIndex = index;
            }

            void Moved(UIComponent sender, Vector2 position) => Cancel();

            void EndPreview() {
                original_ = -1;
                foreach (var c in watched_) c.eventPositionChanged -= Moved;
                watched_.Clear();
            }

            void Cancel() {
                EndPreview();
                ClosePopup(false);
            }

            public override void OnDisable() {
                EndPreview();
                base.OnDisable();
            }
        }

        static void PositionPopup(UIDropDown list, UIListBox popup, ref bool handled) {
            var view = list.GetUIView();
            popup.parent.RemoveUIComponent(popup);
            view.AttachUIComponent(popup.gameObject);
            var position = list.absolutePosition;
            var screen = view.GetScreenResolution();
            if (list is ValueList) {
                float room = Mathf.Max(position.y, screen.y - position.y - list.height);
                popup.height = Mathf.Min(popup.height, Mathf.Floor(room));
                popup.width = Mathf.Min(popup.width, screen.x);
                position.x = Mathf.Clamp(position.x, 0f, screen.x - popup.width);
                popup.EnsureVisible(list.selectedIndex);
            }
            position.y += position.y + list.height + popup.height <= screen.y
                ? list.height : -popup.height;
            popup.absolutePosition = position;
            popup.Show();
            popup.Focus();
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