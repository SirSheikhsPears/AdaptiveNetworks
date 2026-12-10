namespace AdaptiveRoads.UI.Tool {
    using ColossalFramework;
    using ColossalFramework.UI;
    using KianCommons;
    using KianCommons.UI;
    using System;
    using UnityEngine;
    using static KianCommons.ReflectionHelpers;
    using AdaptiveRoads.Manager;
    using static KianCommons.Assertion;
    using System.Linq;
    using AdaptiveRoads.Data.NetworkExtensions;

    public class FlagsPanel : UIPanel, IFittable {
        static string FileName => ModSettings.FILE_NAME;

        public string AtlasName => $"{GetType().FullName}_rev" + this.VersionOf();
        public static readonly SavedFloat SavedX = new SavedFloat(
            "PanelX", FileName, 0, true);
        public static readonly SavedFloat SavedY = new SavedFloat(
            "PanelY", FileName, 150, true);


        private UILabel lblCaption_;
        private UIDragHandle dragHandle_;
        private UIScrollablePanel viewport_;
        private FlagContent content_;
        private float openingHeight_;
        private UIPanel Wrapper => parent as UIPanel;

        private sealed class FlagContent : UIPanel, IFittable {
            public void Fit2Children() => FitChildrenHorizontally();
            public void Fit2Parent() => GetComponentInParent<FlagsPanel>()?.SizeToScreen();
        }

        ushort[] segmentIDs_;
        ushort segmentID_;
        ushort nodeID_;

        internal uint HighlighLaneID { get; private set; }

        bool SegmentEndMode => segmentID_ != 0 && nodeID_ != 0;
        bool SegmentMode => segmentID_ != 0 && nodeID_ == 0;
        bool MultiSegmentMode => SegmentMode && !segmentIDs_.IsNullorEmpty();

        bool NodeMode => segmentID_ == 0 && nodeID_ != 0;


        public static FlagsPanel Create() {
            UIPanel wrapper = UIView.GetAView().AddUIComponent<UIPanel>();
            wrapper.position = default;
            wrapper.size = Vector2.one;
            wrapper.isInteractive = false;
            return wrapper.AddUIComponent(typeof(FlagsPanel)) as FlagsPanel;
        }

        public static FlagsPanel Open(ushort nodeID, ushort segmentID, ushort []selectedSegmentIDs) {
            var panel = Create();
            panel.segmentID_ = segmentID;
            panel.segmentIDs_ = selectedSegmentIDs;
            panel.nodeID_ = nodeID;
            return panel;
        }

        public void Close() => DestroyImmediate(Wrapper.gameObject);

        public override void OnDestroy() {
            this.SetAllDeclaredFieldsToNull();
            base.OnDestroy();
        }

        public override void Awake() {
            try {
                base.Awake();
                LogCalled();
                name = "ARMainPanel";

                backgroundSprite = "MenuPanel2";
                atlas = TextureUtil.Ingame;

                padding = new RectOffset(3, 3, 3, 3);
            } catch (Exception ex) {
                ex.Log();
            }

        }

        public override void Start() {
            try {
                base.Start();
                LogCalled();

                var savedPosition = new Vector3(SavedX, SavedY);

                {
                    dragHandle_ = AddUIComponent<UIDragHandle>();
                    dragHandle_.height = 32;
                    dragHandle_.relativePosition = new Vector3(6, 6);
                    dragHandle_.target = this;

                    lblCaption_ = dragHandle_.AddUIComponent<UILabel>();
                    if (SegmentMode)
                        lblCaption_.text = "AN Custom Segment Flags";
                    else if (NodeMode)
                        lblCaption_.text = "AN Custom Node Flags";
                    else if (SegmentEndMode)
                        lblCaption_.text = "AN Custom SegmentEnd Flags";

                    lblCaption_.name = "AR_caption";
                    lblCaption_.anchor = UIAnchorStyle.CenterHorizontal | UIAnchorStyle.CenterVertical;
                }

                // Scrollable flags content with a fixed header.
                viewport_ = AddUIComponent<UIScrollablePanel>();
                viewport_.relativePosition = new Vector3(6, dragHandle_.height + 9);
                viewport_.clipChildren = viewport_.builtinKeyNavigation = true;
                viewport_.scrollWheelDirection = UIOrientation.Vertical;
                viewport_.autoReset = false;
                KianCommons.UI.MessageBox.MessageBoxBase.AddScrollbar(this, viewport_);

                content_ = viewport_.AddUIComponent<FlagContent>();
                content_.relativePosition = Vector3.zero;
                content_.autoLayoutDirection = LayoutDirection.Vertical;
                content_.autoLayoutPadding = new RectOffset(0, 0, 3, 3);
                content_.autoLayout = content_.autoFitChildrenVertically = true;
                content_.minimumSize = new Vector2(Mathf.Ceil(lblCaption_.width), 0);
                var controls = content_.AddUIComponent<UIPanel>();
                controls.autoLayoutDirection = LayoutDirection.Vertical;
                controls.autoLayoutPadding = new RectOffset(0, 0, 0, 6);
                controls.autoLayout = controls.autoFitChildrenHorizontally = controls.autoFitChildrenVertically = true;
                if(MultiSegmentMode)
                    AddSegmentFlags(controls, content_);
                else if (SegmentMode)
                    AddSegmentFlags(controls, content_);
                else if (SegmentEndMode)
                    AddSegmentEndFlags(controls);
                else if (NodeMode)
                    AddNodeFlags(controls);
                controls.isVisible = controls.childCount != 0;

                AddSpacePanel(content_, 5);
                float controlsWidth = controls.width;
                controls.eventSizeChanged += (_, __) => {
                    float old = controlsWidth;
                    controlsWidth = controls.width;
                    if (content_ != null && old != controlsWidth && Mathf.Ceil(Mathf.Max(old, controlsWidth)) >= Mathf.Floor(content_.width))
                        content_.FitRecursive();
                };

                isVisible = true;
                Refresh();
                absolutePosition = savedPosition;
            } catch (Exception ex) { ex.Log(); }
        }

        public void AddSegmentFlags(UIPanel container) => AddSegmentFlags(container, container);

        void AddSegmentFlags(UIPanel container, UIPanel lanes) {
            Log.Called(segmentID_, segmentIDs_);
            AssertNotNull(container, "container");
            NetUtil.AssertSegmentValid(segmentID_);
            var mask = ARTool.GetUsedFlagsSegment(segmentID_).Segment;
            foreach (var flag in mask.ExtractPow2Flags()) {
                SegmentFlagToggle.Add(container, segmentID_, segmentIDs_, flag);
            }

            var valueNames = segmentID_.ToSegmentExt().NetInfoExt.UserDataNamesSet?.Segment?.ValueNames;
            Log.Debug(valueNames.ToSTR());
            if (valueNames != null) {
                for (int i = 0; i < valueNames.Length; ++i) {
                    SegmentValueSelector.Add(container, segmentID_, segmentIDs_, i);
                }
            }

            foreach (var lane in NetUtil.GetSortedLanes(segmentID_)) {
                var laneMask = segmentID_.ToSegmentExt().NetInfoExt.GetUsedCustomFlagsLane(lane.LaneIndex);

                //Log.Info($"lane:{lane} laneMask:" + laneMask);
                if (laneMask != 0)
                    AddLaneFlags(lanes, lane, laneMask);
            }
        }

        public void AddLaneFlags(UIPanel container, LaneData lane, NetLaneExt.Flags mask) {
            try {
                LogCalled(container, lane.LaneID, mask);
                
                AddSpacePanel(container, 6);
                var lanes = Util.GetSimilarLanes(lane, segmentIDs_).ToArray();
                var laneContainer = LanePanelCollapsable.Add(container, lane, lanes, mask);

                laneContainer.eventMouseEnter += (_, __) => HighlighLaneID = lane.LaneID;
                laneContainer.eventMouseLeave += (_, __) => {
                    if (HighlighLaneID == lane.LaneID)
                        HighlighLaneID = 0;
                };
            } catch (Exception ex) {
                Log.Exception(ex);
            }
        }


        public void AddSegmentEndFlags(UIPanel container) {
            AssertNotNull(container, "container");
            NetUtil.AssertSegmentValid(segmentID_);
            Assertion.Assert(NetUtil.IsNodeValid(nodeID_), $"IsNodeValid({nodeID_})");

            var mask = ARTool.GetUsedFlagsSegmentEnd(segmentID: segmentID_, nodeID: nodeID_);
            foreach (var flag in mask.ExtractPow2Flags()) {
                SegmentEndFlagToggle.Add(container, segmentID: segmentID_, nodeID: nodeID_, flag: flag);
            }

            if(segmentID_.ToSegment().Info.TrackLaneCount() > 0)
                EmbankmentValue.Add(container, segmentID: segmentID_, nodeID: nodeID_)
                    .eventMouseWheel += (_, p) => p.Use();
        }

        public void AddNodeFlags(UIPanel parent) {
            AssertNotNull(parent, "parent");
            Assertion.Assert(NetUtil.IsNodeValid(nodeID_), $"IsNodeValid({nodeID_})");

            var mask = ARTool.GetUsedFlagsNode(nodeID_);
            foreach (var flag in mask.ExtractPow2Flags()) {
                NodeFlagToggle.Add(parent, nodeID_, flag);
            }
        }
        protected override void OnPositionChanged() {
            Assertion.AssertStack();
            base.OnPositionChanged();
            Log.DebugWait("OnPositionChanged called", id: "OnPositionChanged called".GetHashCode(), seconds: 0.2f, copyToGameLog: false);

            ClampPosition();

            SavedX.value = absolutePosition.x;
            SavedY.value = absolutePosition.y;
            Log.DebugWait("absolutePosition: " + absolutePosition, id: "absolutePosition: ".GetHashCode(), seconds: 0.2f, copyToGameLog: false);
        }

        void ClampPosition() {
            Vector2 resolution = GetUIView().GetScreenResolution();
            Vector3 position = absolutePosition;
            var bounded = new Vector3(
                Mathf.Clamp(position.x, 0, Mathf.Max(0, resolution.x - width)),
                Mathf.Clamp(position.y, 0, Mathf.Max(0, resolution.y - height)), position.z);
            if (Mathf.RoundToInt(position.x - bounded.x) != 0 || Mathf.RoundToInt(position.y - bounded.y) != 0)
                absolutePosition = bounded;
        }

        protected override void OnResolutionChanged(Vector2 previousResolution, Vector2 currentResolution) {
            base.OnResolutionChanged(previousResolution, currentResolution);
            SizeToScreen();
        }

        void SizeToScreen() {
            if (content_ == null || openingHeight_ == 0) return;
            var screen = GetUIView().GetScreenResolution();
            float gutter = viewport_.verticalScrollbar.width;
            size = new Vector2(Mathf.Min(content_.width + gutter + 12, screen.x),
                Mathf.Min(openingHeight_, Mathf.Floor(screen.y * (2f / 3f))));
            dragHandle_.width = Mathf.Max(0, width - 12);
            viewport_.size = new Vector2(Mathf.Max(0, dragHandle_.width - gutter),
                Mathf.Max(0, height - dragHandle_.height - 12));
            ClampPosition();
        }

        static UIPanel AddSpacePanel(UIPanel parent, int space) {
            var panel = parent.AddUIComponent<UIPanel>();
            panel.height = space;
            panel.width = 1;
            return panel;
        }


        void Refresh() {
            Log.Called();
            content_.Fit2ChildrenRecursive();
            openingHeight_ = Mathf.Ceil(content_.height) + dragHandle_.height + 12;
            content_.Fit2ParentRecursive();
        }

        void IFittable.Fit2Children() => content_.Fit2ChildrenRecursive();
        void IFittable.Fit2Parent() => content_.Fit2ParentRecursive();
    }
}
