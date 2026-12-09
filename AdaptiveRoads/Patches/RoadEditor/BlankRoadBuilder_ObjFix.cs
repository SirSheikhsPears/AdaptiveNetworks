namespace AdaptiveRoads.Patches.RoadEditor {
    using HarmonyLib;
    using System;
    using System.IO;
    using System.Reflection;
    using System.Text;
    using System.Text.RegularExpressions;

    [HarmonyPatch]
    internal static class BlankRoadBuilder_ObjFix {
        const BindingFlags Flags = BindingFlags.Static |
            BindingFlags.Public | BindingFlags.NonPublic;

        static MethodInfo? ImportFolderGetter(Assembly assembly) =>
            assembly.GetType("BlankRoadBuilder.BlankRoadBuilderMod")
                ?.GetMethod("get_ImportFolder", Flags, null, Type.EmptyTypes, null);

        static bool Prepare() => TargetMethod() != null;

        static MethodBase? TargetMethod() {
            Type? type = null;
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies()) {
                if (assembly.GetName().Name != "BlankRoadBuilder") continue;
                type = assembly.GetType("BlankRoadBuilder.Util.AssetUtil", false);
                if (type != null) break;
            }
            if (type == null || type.Assembly.GetName().Name != "BlankRoadBuilder")
                return null;

            var meshType = type.Assembly.GetType("BlankRoadBuilder.Domain.MeshType");
            if (meshType == null || !meshType.IsEnum ||
                ImportFolderGetter(type.Assembly)?.ReturnType != typeof(string))
                return null;

            var method = type.GetMethod("PrepareFiles", Flags, null,
                new[] { meshType, typeof(string), typeof(string), typeof(float?) }, null);
            return method?.ReturnType == typeof(void) ? method : null;
        }

        static void Postfix(MethodBase __originalMethod, string __2) {
            if (string.IsNullOrEmpty(__2) || !Regex.IsMatch(__2,
                @"\A[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}\.obj\z",
                RegexOptions.IgnoreCase))
                return;

            // Normalize only the generated OBJ and its LOD, before import.
            var folder = (string?)ImportFolderGetter(__originalMethod.DeclaringType!.Assembly)!
                .Invoke(null, null);
            if (string.IsNullOrEmpty(folder)) return;
            Normalize(Path.Combine(folder, __2));
            Normalize(Path.Combine(folder, Path.GetFileNameWithoutExtension(__2) + "_lod.obj"));
        }

        static void Normalize(string path) {
            if (!File.Exists(path)) return;
            var encoding = Encoding.GetEncoding(28591);
            string original = encoding.GetString(File.ReadAllBytes(path));
            string normalized = Regex.Replace(original, @"(?m)^[ \t]*f(?=[ \t])[^\r\n]*", face => {
                int comment = face.Value.IndexOf('#');
                string geometry = comment < 0 ? face.Value : face.Value.Substring(0, comment);
                return Regex.Replace(geometry, @"(?<!\S)([1-9][0-9]*)/\1/\1/\1(?=[ \t]|$)", "$1/$1/$1") +
                    (comment < 0 ? "" : face.Value.Substring(comment));
            });
            if (normalized != original)
                File.WriteAllBytes(path, encoding.GetBytes(normalized));
        }
    }
}
