namespace AdaptiveRoads.UI.Tool {
    using ColossalFramework.UI;
    using KianCommons;
    using KianCommons.UI;
    using System.Linq;
    using UnityEngine;
    using AdaptiveRoads.Manager;

    public class LanePanelCollapsable : UIPanel, IFittable {
        private float lastInnerWidth_;
        private float naturalWidth_;

        public override void Awake() {
            base.Awake();
            autoLayout = true;
            autoLayoutDirection = LayoutDirection.Vertical;
            autoFitChildrenHorizontally = true;
            autoFitChildrenVertically = true;
            atlas = TextureUtil.Ingame;
            backgroundSprite = "MenuPanelInfo";
        }

        static UIPanel AddPanel(UIPanel parent) {
            Assertion.AssertNotNull(parent, "parent");
            int padX = 0;
            int padY = 3;
            UIPanel newPanel = parent.AddUIComponent<UIPanel>();
            Assertion.AssertNotNull(newPanel, "newPanel");
            newPanel.autoLayout = true;
            newPanel.autoLayoutDirection = LayoutDirection.Vertical;
            newPanel.autoFitChildrenHorizontally = true;
            newPanel.autoFitChildrenVertically = true;
            newPanel.autoLayoutPadding = new RectOffset(padX, padX, padY, padY);
            newPanel.padding = new RectOffset(padX, padX, padY, padY);

            return newPanel;
        }

        public static LanePanelCollapsable Add(UIComponent parent, LaneData lane, LaneData[] lanes, NetLaneExt.Flags mask) {
            Log.Called();
            Assertion.AssertNotNull(parent, "parent");
            var ret = parent.AddUIComponent<LanePanelCollapsable>();
            Assertion.AssertNotNull(ret, "laneContainer");

            var caption = LaneCaptionButton.Add(ret, lane);

            var innerPanel = AddPanel(ret);
            caption.SetTarget(innerPanel);
            innerPanel.name = "lanePanel";

            var laneIDs = lanes?.Select(item => item.LaneID).ToArray();
            foreach(var flag in mask.ExtractPow2Flags()) {
                LaneFlagToggle.Add(innerPanel, lane.LaneID, laneIDs, flag);
            }

            ret.lastInnerWidth_ = innerPanel.width;
            innerPanel.eventSizeChanged += ret.InnerPanel_eventSizeChanged;
            innerPanel.eventVisibilityChanged += (_, __) => ret.RefitWidth();
            return ret;
        }

        private void InnerPanel_eventSizeChanged(UIComponent innerPanel, Vector2 _) {
            Log.Called();
            if (lastInnerWidth_ == innerPanel.width) return;
            lastInnerWidth_ = innerPanel.width;
            if (innerPanel.isVisible) RefitWidth();
        }

        void RefitWidth() {
            if (parent == null) return;
            float old = naturalWidth_;
            this.Fit2ChildrenRecursive();
            if (old != naturalWidth_ && Mathf.Ceil(Mathf.Max(old, naturalWidth_)) >= Mathf.Floor(parent.width))
                this.FitRoot();
            else
                this.Fit2ParentRecursive();
        }

        void IFittable.Fit2Children() {
            FitChildrenHorizontally();
            naturalWidth_ = isVisibleSelf ? width : 0;
        }
        
        void IFittable.Fit2Parent() {
            autoFitChildrenHorizontally = false;
            autoSize = false;
            width = parent.width - (parent as UIPanel).padding.horizontal;
        }
    }
}
