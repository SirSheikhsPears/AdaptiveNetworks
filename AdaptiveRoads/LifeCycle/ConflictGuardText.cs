namespace AdaptiveRoads.LifeCycle {
    using System.Collections.Generic;

    internal static class ConflictGuardText {
        internal const string AutoLoadStoppedLine =
            "So automatic save loading was stopped.";
        internal const string ConflictAction =
            "Include only one version of Adaptive Networks. Turning a mod OFF can still leave parts of its files loaded and running. " +
            "To use ANR, {exclude or unsubscribe the other version} and make sure {ANR is ON} in Content Manager.";
        internal sealed class Message {
            internal string Title;
            internal readonly List<string> Paragraphs = new List<string>();
        }

        internal static string Header => (UserMod.GuardShortName == "ANR Alpha" ? "Remain Alpha" : "Remain") +
            " " + UserMod.VersionString + ":";

        internal static string? Competitor(ConflictGuard.ANCompetitorPresence other, System.Version? version) =>
            other == ConflictGuard.ANCompetitorPresence.None ? null
                : "Another version of Adaptive Networks" + (version == null ? "" : " (" + version + ")")
                    + (other == ConflictGuard.ANCompetitorPresence.Enabled ? " is ON."
                        : " is included in Content Manager, but OFF.");

        // Braces mark emphasis spans; they are removed before rendering.
        internal static Message Create(bool conflict, ConflictGuard.DisableResult disable,
            ConflictGuardDependency.Status tm, bool editor, bool interrupted, string? cause, string? reporter) {
            string shortName = reporter ?? UserMod.GuardShortName;
            string fullName = UserMod.GuardFullName;
            var message = new Message();
            message.Title = conflict ? "Mod Conflict"
                : tm == ConflictGuardDependency.Status.NotDetected ? "TM:PE Not Found"
                : tm == ConflictGuardDependency.Status.Disabled ? "TM:PE Disabled"
                : "TM:PE Integration Issue";
            if (conflict && tm == ConflictGuardDependency.Status.Disabled)
                message.Title += " | TM:PE Disabled";
            else if (conflict && tm == ConflictGuardDependency.Status.NotDetected)
                message.Title += " | TM:PE Not Found";
            if (conflict) {
                if (tm == ConflictGuardDependency.Status.Disabled) cause += " {TM:PE is disabled.}";
                else if (tm == ConflictGuardDependency.Status.NotDetected) cause += " {TM:PE was not detected.}";
                else if (tm == ConflictGuardDependency.Status.ConnectionProblem)
                    cause += " {" + shortName + "} detected a problem with {TM:PE}.";
                if (cause != null) message.Paragraphs.Add(cause);
                message.Paragraphs.Add("{" + shortName + "} did not start" +
                    (disable == ConflictGuard.DisableResult.Disabled ? " - it was turned OFF to prevent conflicts." : "."));
            } else if (tm == ConflictGuardDependency.Status.NotDetected) {
                message.Paragraphs.Add("{" + fullName + "} {could not detect TM:PE}, which is required for some network features.");
            } else if (tm == ConflictGuardDependency.Status.Disabled) {
                message.Paragraphs.Add("{" + fullName + "} detected that {TM:PE is disabled.}");
                message.Paragraphs.Add("Some network features related to {TM:PE} may not work properly.");
            } else {
                message.Paragraphs.Add("{" + shortName + "} detected a problem with {TM:PE}. So, some network features related to {TM:PE} may not work correctly.");
            }
            if (interrupted && message.Paragraphs.Count > 0) {
                // Insert after the first sentence, outside a closing emphasis brace.
                string first = message.Paragraphs[0];
                int period = first.IndexOf('.');
                while (period > 0 && period + 1 < first.Length &&
                    char.IsDigit(first[period - 1]) && char.IsDigit(first[period + 1]))
                    period = first.IndexOf('.', period + 1);
                int boundary = period < 0 ? first.Length : period + 1;
                while (boundary < first.Length && first[boundary] == '}') boundary++;
                string tail = first.Substring(boundary).TrimStart();
                message.Paragraphs[0] = first.Substring(0, boundary) + "\n" +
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
            if (conflict) message.Paragraphs.Add(ConflictAction);
            if (action.Length != 0) message.Paragraphs.Add(action);
            message.Paragraphs.Add(conflict ? "{Quit to desktop, then restart the game.}" : "{Quit to desktop.}");
            string save = editor ? "Do not save this session now!" : "Do not save your city now!";
            message.Paragraphs.Add("{" + save + "}");
            return message;
        }
    }
}
