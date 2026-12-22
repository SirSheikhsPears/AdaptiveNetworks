namespace AdaptiveRoads.LifeCycle {
    using System;
    using ColossalFramework.Plugins;
    using ICities;

    // Informational startup catalog inspection; never binds or invokes TMPE.API.
    internal static class ConflictGuardDependency {
        internal enum Status { Unknown, NotDetected, Disabled, Active, ConnectionProblem }
        internal static bool IsWarning(Status status) {
            return status == Status.NotDetected || status == Status.Disabled || status == Status.ConnectionProblem;
        }

        internal static Status Inspect(PluginManager.PluginInfo[] plugins, IUserMod self,
            ref ConflictGuard.ANMatch match) {
            bool candidateUncertain = false, unidentified = false, found = false, active = false;
            IUserMod? other = null;
            foreach (var plugin in plugins) {
                if (plugin == null) continue;
                bool candidate = false;
                try {
                    var instance = plugin.instanceCreated ? plugin.userModInstance as IUserMod : null;
                    bool confirmed = false;
                    bool selected = ReferenceEquals(plugin, match.Plugin);
                    foreach (var assembly in plugin.GetAssemblies()) {
                        if (assembly == null) continue;
                        var identity = assembly.GetName();
                        if (selected && ReferenceEquals(assembly, match.Source)) match.Version = identity.Version;
                        if (identity.Name != "TrafficManager") continue;
                        candidate = true;
                        if (ReferenceEquals(assembly, instance?.GetType().Assembly)) confirmed = true;
                    }
                    if (instance == null) {
                        // isEnabled=false alone does not prove a deliberate disable when creation failed.
                        if (candidate) candidateUncertain = true;
                        else unidentified = true;
                        continue;
                    }
                    if (ReferenceEquals(instance, self)) continue;
                    if (!confirmed) {
                        if (candidate) candidateUncertain = true;
                        if (selected && match.InstanceCreated &&
                            ReferenceEquals(instance.GetType().Assembly, match.Source)) other = instance;
                        continue;
                    }
                    found = true;
                    if (plugin.isEnabled) active = true;
                } catch (Exception ex) {
                    if (candidate) candidateUncertain = true;
                    else unidentified = true;
                    ConflictGuard.Write("TMPE catalog record UNKNOWN: " + ex.GetType().Name);
                }
            }
            if (other != null) {
                try { match.Name = other.Name; }
                catch { }
            }
            if (active) return Status.Active;
            if (candidateUncertain) return Status.Unknown;
            // An unrelated uncreated record cannot erase a positively identified TMPE state.
            if (found) return Status.Disabled;
            // Without any identified TMPE, incomplete records still prevent a false Not Found.
            return unidentified ? Status.Unknown : Status.NotDetected;
        }

        // ConnectionProblem is retained for compatibility with existing message handling.
        // No reliable one-shot, side-effect-free API failure detector has been established.
        // Inspect never returns ConnectionProblem.
        // Active describes the plugin catalog only; API health is not verified.
    }
}
