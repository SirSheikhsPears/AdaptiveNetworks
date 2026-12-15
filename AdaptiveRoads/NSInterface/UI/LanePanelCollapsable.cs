namespace AdaptiveRoads.NSInterface.UI {
    using ColossalFramework;
    using ColossalFramework.UI;
    using KianCommons;
    using KianCommons.UI;
    using UnityEngine;
    using AdaptiveRoads.Manager;

    public class LanePanelCollapsable : UIPanel {
        LaneCaptionButton caption_;
        internal UIPanel Inner { get; private set; }
        internal float NaturalWidth => Mathf.Max(caption_.NaturalWidth, Inner.isVisibleSelf ? Inner.width : 0f);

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

        public static LanePanelCollapsable Add(UIComponent parent, int laneIndex, NetLaneExt.Flags mask) {
            Log.Called();
            Assertion.AssertNotNull(parent, "parent");
            var ret = parent.AddUIComponent<LanePanelCollapsable>();
            Assertion.AssertNotNull(ret, "laneContainer");

            ret.caption_ = LaneCaptionButton.Add(ret, laneIndex);

            var innerPanel = AddPanel(ret);
            ret.Inner = innerPanel;
            ret.caption_.SetTarget(innerPanel);
            innerPanel.name = "lanePanel";

            foreach (var flag in mask.ExtractPow2Flags()) {
                LaneFlagToggle.Add(innerPanel, laneIndex , flag);
            }

            return ret;
        }

        public void Shrink() {
            var caption = GetComponentInChildren<LaneCaptionButton>();
            autoSize = caption.autoSize = true;
        }

        public void FitParent() {
            autoFitChildrenHorizontally = false;
            caption_.autoSize = false;
            var p = parent as UIPanel;
            width = p.width - p.padding.horizontal - p.autoLayoutPadding.horizontal;
            caption_.width = width;
        }
    }
}
