namespace AdaptiveRoads.NSInterface.UI {
    using ColossalFramework;
    using ColossalFramework.UI;
    using KianCommons.UI;
    using AdaptiveRoads.Manager;
    using KianCommons;
    using System;
    using AdaptiveRoads.Data.NetworkExtensions;


    public class SegmentFlagToggle : UICheckBoxExt {
        private NetSegmentExt.Flags flag_;
        ANImplementation Impl => ANImplementation.Instance;
        ARCustomFlags ARCustomFlags;

        public static SegmentFlagToggle Add(UIPanel parent, NetSegmentExt.Flags flag) {
            var toggle = parent.AddUIComponent<SegmentFlagToggle>();
            toggle.flag_ = flag;
            toggle.ARCustomFlags = ANImplementation.Instance.ARCustomFlags;
            return toggle;
        }

        public override void Start() {
            base.Start();
            if (!ReferenceEquals(ARCustomFlags, Impl.ARCustomFlags)) return;
            string name = Impl.EditPrefab.GetCustomFlagName(flag_);
            this.Label = name ?? flag_.ToString();
            this.tooltip = flag_.ToString();
            Refresh();
        }

        public override void OnCheckChanged(UIComponent component, bool value) {
            try {
                Log.Called($"Flag={flag_}", "value="+value);
                base.OnCheckChanged(component, value);
                if (!ReferenceEquals(ARCustomFlags, Impl.ARCustomFlags) ||
                    ARCustomFlags.HasFlag(flag_) == value) return;
                ARCustomFlags.Segment = ARCustomFlags.Segment.SetFlags(flag_, value);
                Log.Info("ARCustomFlags.Segment became " + ARCustomFlags.Segment);
                Impl.Change(flag_, value);
            } catch(Exception ex) { ex.Log(); }
        }

        public void Refresh() {
            isChecked = ARCustomFlags.Segment.IsFlagSet(flag_);
            FitChildrenHorizontally(0);
        }
    }
}
