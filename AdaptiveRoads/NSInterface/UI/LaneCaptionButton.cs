namespace AdaptiveRoads.NSInterface.UI {
    using ColossalFramework;
    using ColossalFramework.UI;
    using KianCommons;
    using KianCommons.UI;
    using System;
    using UnityEngine;
    using System.Collections.Generic;
    using System.Linq;
    using static KianCommons.ReflectionHelpers;
    using AdaptiveRoads.Manager;
    using static KianCommons.Assertion;

    public class LaneCaptionButton : UIButtonExt {
        UIPanel panel_;
        internal float NaturalWidth { get; private set; }

        int laneIndex_;
        static NetInfo Prefab => ANImplementation.Instance.EditPrefab;
        NetInfo.Lane LaneInfo => Prefab.m_lanes[laneIndex_];

        public static LaneCaptionButton Add(UIPanel parent,  int laneIndex) {
            var ret = parent.AddUIComponent<LaneCaptionButton>();
            ret.laneIndex_ = laneIndex;
            ret.Init();
            return ret;
        }

        public void SetTarget(UIPanel panel) => panel_ = panel;

        void Init() {
            this.ParentWith = false;
            var laneType = LaneInfo.m_laneType;
            var vehicleTypes = LaneInfo.m_vehicleType;
            text = $"▲ [{laneType}] : {vehicleTypes}";

            var padding = spritePadding;
            padding.bottom = -3;
            spritePadding = padding;
            autoSize = true;
            NaturalWidth = width;
        }

        protected override void OnClick(UIMouseEventParameter p) {
            base.OnClick(p);
            bool open = panel_.isVisibleSelf;
            text = open ? text.Replace("▲", "▼") : text.Replace("▼", "▲");
            autoSize = true;
            NaturalWidth = width;
            autoSize = false;
            width = parent.width;
            panel_.isVisible = !open;
        }
    }

}
