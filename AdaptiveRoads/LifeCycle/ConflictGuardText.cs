namespace AdaptiveRoads.LifeCycle {
    using System;
    using System.Collections.Generic;

    internal static class ConflictGuardText {
        internal const string AutoLoadStoppedLine =
            "So automatic save loading was stopped.";
        internal const string ConflictAction =
            "Include only one version of Adaptive Networks. Turning a mod OFF can still leave parts of its files loaded and running. " +
            "To use ANR, {exclude or unsubscribe the other version} and make sure {ANR is ON} in Content Manager.";
        // A null conflict marks the inactive notice. Only shared CLR types cross assemblies.
        internal static Dictionary<string, object> Facts(List<string> paragraphs, bool? conflict,
            ConflictGuard.DisableResult disable, ConflictGuardDependency.Status tm,
            ConflictGuard.ANCompetitorPresence other, Version? otherVersion,
            bool editor, bool interrupted, bool forward) {
            return new Dictionary<string, object>(11) {
                { "Paragraphs", paragraphs }, { "Conflict", conflict },
                { "Disabled", disable == ConflictGuard.DisableResult.Disabled }, { "TM", (int)tm },
                { "Other", (int)other }, { "Version", otherVersion },
                { "Editor", editor }, { "Interrupted", interrupted },
                { "Reporter", forward ? UserMod.GuardShortName + " " + UserMod.VersionString : null }
            };
        }

        // Braces mark emphasis spans; they are removed before rendering.
        internal static void Create(Dictionary<string, object> facts) {
            var paragraphs = (List<string>)facts["Paragraphs"];
            var conflict = (bool?)facts["Conflict"];
            var disabled = (bool)facts["Disabled"];
            var tm = (ConflictGuardDependency.Status)(int)facts["TM"];
            var other = (ConflictGuard.ANCompetitorPresence)(int)facts["Other"];
            var version = (Version?)facts["Version"];
            var editor = (bool)facts["Editor"];
            var interrupted = (bool)facts["Interrupted"];
            var reporter = (string?)facts["Reporter"];
            facts["Title"] = (UserMod.GuardShortName == "ANR Alpha" ? "Remain Alpha" : "Remain") +
                " " + UserMod.VersionString + ":";
            string? competitor = other == ConflictGuard.ANCompetitorPresence.None ? null
                : "Another version of Adaptive Networks" + (version == null ? "" : " (" + version + ")")
                    + (other == ConflictGuard.ANCompetitorPresence.Enabled ? " is ON."
                        : " is included in Content Manager, but OFF.");
            facts["Subtitle"] = conflict.HasValue
                ? ConflictText(paragraphs, conflict.Value, disabled, tm, editor, interrupted, reporter, competitor)
                : InactiveNotice.CreateText(paragraphs, tm, editor, interrupted, reporter, competitor);
        }

        private static string ConflictText(List<string> paragraphs, bool conflict, bool disabled,
            ConflictGuardDependency.Status tm, bool editor, bool interrupted, string? reporter, string? cause) {
            string shortName = reporter ?? UserMod.GuardShortName;
            string fullName = reporter ?? UserMod.GuardFullName;
            string subtitle = conflict ? "Mod Conflict"
                : tm == ConflictGuardDependency.Status.NotDetected ? "TM:PE Not Found"
                : tm == ConflictGuardDependency.Status.Disabled ? "TM:PE Disabled"
                : "TM:PE Integration Issue";
            if (conflict && tm == ConflictGuardDependency.Status.Disabled)
                subtitle += " | TM:PE Disabled";
            else if (conflict && tm == ConflictGuardDependency.Status.NotDetected)
                subtitle += " | TM:PE Not Found";
            if (conflict) {
                if (tm == ConflictGuardDependency.Status.Disabled) cause += " {TM:PE is disabled.}";
                else if (tm == ConflictGuardDependency.Status.NotDetected) cause += " {TM:PE was not detected.}";
                else if (tm == ConflictGuardDependency.Status.ConnectionProblem)
                    cause += " {" + shortName + "} detected a problem with {TM:PE}.";
                if (cause != null) paragraphs.Add(cause);
                paragraphs.Add("{" + shortName + "} did not start" +
                    (disabled ? " - it was turned OFF to prevent conflicts." : "."));
            } else if (tm == ConflictGuardDependency.Status.NotDetected) {
                paragraphs.Add("{" + fullName + "} {could not detect TM:PE}, which is required for some network features.");
            } else if (tm == ConflictGuardDependency.Status.Disabled) {
                paragraphs.Add("{" + fullName + "} detected that {TM:PE is disabled.}");
                paragraphs.Add("Some network features related to {TM:PE} may not work properly.");
            } else {
                paragraphs.Add("{" + shortName + "} detected a problem with {TM:PE}. So, some network features related to {TM:PE} may not work correctly.");
            }
            if (interrupted && paragraphs.Count > 0) {
                // Insert after the first sentence, outside a closing emphasis brace.
                string first = paragraphs[0];
                int period = first.IndexOf('.');
                while (period > 0 && period + 1 < first.Length &&
                    char.IsDigit(first[period - 1]) && char.IsDigit(first[period + 1]))
                    period = first.IndexOf('.', period + 1);
                int boundary = period < 0 ? first.Length : period + 1;
                while (boundary < first.Length && first[boundary] == '}') boundary++;
                string tail = first.Substring(boundary).TrimStart();
                paragraphs[0] = first.Substring(0, boundary) + "\n" +
                    AutoLoadStoppedLine +
                    (tail.Length > 0 ? "\n" + tail : "");
            }
            string action = "";
            if (tm == ConflictGuardDependency.Status.NotDetected)
                action = "Check that {TM:PE is installed and turned ON} in Content Manager" +
                    (conflict ? "." : ", then restart the game.");
            else if (tm == ConflictGuardDependency.Status.Disabled)
                action = "{Turn ON TM:PE} in Content Manager" + (conflict ? "." : " and restart the game.");
            else if (tm == ConflictGuardDependency.Status.ConnectionProblem)
                action = "Make sure both mods are up to date. Still broken? Please report it on the ANR Workshop page.";
            if (conflict) paragraphs.Add(ConflictAction);
            if (action.Length != 0) paragraphs.Add(action);
            paragraphs.Add(conflict ? "{Quit to desktop, then restart the game.}" : "{Quit to desktop.}");
            string save = editor ? "Do not save this session now!" : "Do not save your city now!";
            paragraphs.Add("{" + save + "}");
            return subtitle;
        }
    }
}
