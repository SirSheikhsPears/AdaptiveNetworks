namespace AdaptiveRoads.Patches.AssetPatches {
    using ColossalFramework.IO;
    using ColossalFramework.Packaging;
    using HarmonyLib;
    using KianCommons;
    using LifeCycle;
    using System;
    using System.IO;

    //ColossalFramework.Packaging.Package.Save(string, bool)
    [HarmonyPatch(typeof(Package), nameof(Package.Save),
        new[] { typeof(string), typeof(bool) })]
    public static class SavePostfix {
        public static void Postfix(Package __instance, string path, bool __runOriginal) {
            var saveName = AssetDataExtension.SaveName;
            SimulationManager.instance.m_ThreadingWrapper.QueueMainThread(() => {
                AssetDataExtension.AfterSave();
                try {
                    if (!__runOriginal || saveName == null || !ReferenceEquals(saveName, __instance.packageMainAsset))
                        return;
                    var fileName = PathUtils.AddExtension(PathEscaper.Escape(saveName), PackageManager.packageExtension);
                    if (path != Path.Combine(DataLocation.assetsPath, fileName))
                        return;
                    var data = __instance.Find(LoadingManager.kUserAssetDataRef)?.Instantiate<AssetDataWrapper.UserAssetData>()?.Data;
                    if (data?.ContainsKey(AssetDataExtension.ID_NetInfo) == true)
                        PackageManager.Update(path);
                } catch (Exception ex) {
                    Log.Exception(ex, path, showInPanel: false);
                }
            });
        }
    }
}
