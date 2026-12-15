namespace AdaptiveRoads.NSInterface.UI {
    using AdaptiveRoads.Manager;
    using ColossalFramework;
    using ColossalFramework.UI;
    using KianCommons;
    using KianCommons.UI;
    using System;
    using AdaptiveRoads.Data.NetworkExtensions;
    public class LaneFlagToggle : UICheckBoxExt {
        int laneIndex_;
        NetLaneExt.Flags flag_;
        static NetInfo Prefab => ANImplementation.Instance.EditPrefab;
        ARCustomFlags ARCustomFlags;

        public static LaneFlagToggle Add(UIPanel parent, int laneIndex, NetLaneExt.Flags flag) {
            var toggle = parent.AddUIComponent<LaneFlagToggle>();
            toggle.flag_ = flag;
            toggle.laneIndex_ = laneIndex;
            toggle.ARCustomFlags = ANImplementation.Instance.ARCustomFlags;
            return toggle;
        }

        public void Refresh() {
            isChecked = ARCustomFlags.Lanes[laneIndex_].IsFlagSet(flag_);
            FitChildrenHorizontally(0);
        }

        public override void Start() {
            base.Start();
            if (!ReferenceEquals(ARCustomFlags, ANImplementation.Instance.ARCustomFlags)) return;
            string name = Prefab.GetCustomFlagName(flag_, laneIndex_);
            this.Label = name ?? flag_.ToString();
            this.tooltip = flag_.ToString();
            Refresh();
        }

        public override void OnCheckChanged(UIComponent component, bool value) {
            try {
                base.OnCheckChanged(component, value);
                Log.Called($"Flag={flag_}", "value=" + value);
                base.OnCheckChanged(component, value);
                if (!ReferenceEquals(ARCustomFlags, ANImplementation.Instance.ARCustomFlags) ||
                    ARCustomFlags.HasFlag(flag_, laneIndex_) == value) return;
                ARCustomFlags.Lanes[laneIndex_] = ARCustomFlags.Lanes[laneIndex_].SetFlags(flag_, value);
                Log.Info($"ARCustomFlags.Lanes[{laneIndex_}] became " + ARCustomFlags.Lanes[laneIndex_]);
                ANImplementation.Instance.Change(flag_, value, laneIndex_);
            } catch(Exception ex) { ex.Log(); }
        }
    }
}
