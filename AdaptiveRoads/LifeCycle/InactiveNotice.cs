namespace AdaptiveRoads.LifeCycle {
    using System;
    using System.Collections.Generic;
    using System.IO;
    using ColossalFramework.Plugins;
    using ColossalFramework.UI;
    using UnityEngine;
    using UnityEngine.SceneManagement;

    // information-only notice for ANR disabled before startup.
    internal sealed class InactiveNotice : GuardNoticePanel {
        internal const string SessionKey = "AdaptiveNetworksRemain.InactiveNotice.Shown";
        private static bool reportedFailure_;
        private bool pushed_, closing_, finishing_;
        private Scene scene_;
        private UIView view_;
        private Texture2D whiteTexture_, iconTexture_, atlasTexture_;
        private Material material_;
        private readonly List<string> paragraphs_ = new List<string>();

        // Called by InactiveNoticeGate.Update(), already on the Unity main thread.
        // Return true only when this notice owns an actually pushed modal.
        internal static bool TryOpen(bool directLoadInterrupted, bool directLoadUnverified,
            ConflictGuardDependency.Status tm, string? competitor, string details) {

            GameObject go = null;
            try {
                if (ConflictGuard.State != ConflictGuard.Decision.Pending) return false;
                if (SceneManager.GetActiveScene().name != "IntroScreen" &&
                    SceneManager.GetActiveScene().name != "Startup") return false;
                UIView view = UIView.GetAView();
                if (view == null || !UIView.isVisible || view.defaultFont == null
                    || UIView.HasModalInput() || UIView.GetModalComponent() != null) return false;

                go = new GameObject("ANR Inactive Notice");
                UnityEngine.Object.DontDestroyOnLoad(go);
                var notice = go.AddComponent<InactiveNotice>();
                notice.Open(view, directLoadInterrupted, directLoadUnverified, tm, competitor, details);
                if (!notice.pushed_) throw new InvalidOperationException("Inactive modal not acquired");
                return true;
            } catch (Exception ex) {
                if (!reportedFailure_) {
                    reportedFailure_ = true;
                    Debug.LogWarning("[ANRCG] InactiveNotice Open unavailable: " + ex.GetType().Name);
                }
                if (go != null) UnityEngine.Object.Destroy(go);
                return false;
            }
        }

        private void Open(UIView view, bool directLoadInterrupted,
            bool directLoadUnverified, ConflictGuardDependency.Status tm,
            string? competitor, string details) {
            view_ = view;
            scene_ = SceneManager.GetActiveScene();
            regular_ = FindFont("OpenSans-Regular", view.defaultFont);
            semibold_ = FindFont("OpenSans-Semibold", view.defaultFont);
            if (regular_ == null || semibold_ == null)
                throw new InvalidOperationException("No usable UI font");

            string fullName = UserMod.GuardFullName;
            paragraphs_.Add("{" + fullName + "} is OFF in Content Manager." +
                (directLoadInterrupted ? "\n" + ConflictGuardText.AutoLoadStoppedLine : ""));
            if (tm != ConflictGuardDependency.Status.Unknown || competitor != null) {
                if (competitor != null) paragraphs_.Add(competitor);
                if (tm == ConflictGuardDependency.Status.Disabled)
                    paragraphs_.Add("{TM:PE is disabled.} Turn it ON in Content Manager.");
                else if (tm == ConflictGuardDependency.Status.NotDetected)
                    paragraphs_.Add("{TM:PE was not detected.} Check your subscription and turn {TM:PE ON} in Content Manager.");
                else if (tm != ConflictGuardDependency.Status.Active)
                    paragraphs_.Add("TM:PE status could not be verified. Check your subscription and Content Manager settings.");
            }
            paragraphs_.Add(competitor == null
                ? "Turn {" + fullName + "} ON in Content Manager."
                : ConflictGuardText.ConflictAction);
            paragraphs_.Add("{Quit to desktop, then restart the game.}");
            bool assetEditorRequested = ConflictGuard.IsEditorDirectLoadRequested();

            paragraphs_.Add(assetEditorRequested
                ? "{Do not save your session!}"
                : "{Do not save your city now!}");

            CreateAtlas(view);
            panel_ = (UIPanel)view.AddUIComponent(typeof(UIPanel));
            panel_.name = "ANR_InactiveNotice_Panel";
            CreateControls(tm == ConflictGuardDependency.Status.Disabled
                ? "Not Enabled | TM:PE Disabled"
                : tm == ConflictGuardDependency.Status.NotDetected
                    ? "Not Enabled | TM:PE Not Found"
                    : "Not Enabled");
            ok_.eventClicked += Acknowledge;

            Layout();
            if (ConflictGuard.State != ConflictGuard.Decision.Pending
                || !SceneManager.GetActiveScene().Equals(scene_)
                || UIView.HasModalInput() || UIView.GetModalComponent() != null)
                throw new InvalidOperationException("Main Menu is no longer available");

            panel_.isVisible = true;
            panel_.BringToFront();
            UIView.PushModal(panel_, component => { pushed_ = false; closing_ = true; });
            ConflictGuardNotice.Shown = pushed_ = true;
            SceneManager.activeSceneChanged += SceneChanged;
            if (directLoadUnverified)
                Debug.LogWarning("[ANRCG] InactiveNotice Direct Load stop not confirmed; standard notice shown; stopState=" +
                    ConflictGuard.AutoLoadStopState);
            try { ok_.Focus(); } catch { }
            Debug.Log("[ANRCG] InactiveNotice Modal opened in IntroScreen; ANR=AlreadyOff; TMPE=" + tm + details);
        }

        private static UIFont FindFont(string name, UIFont fallback) {
            foreach (var font in Resources.FindObjectsOfTypeAll<UIFont>())
                if (font != null && font.name == name && font.isValid && font.size > 0) return font;
            return fallback != null && fallback.isValid && fallback.size > 0 ? fallback : null;
        }

        private void CreateAtlas(UIView view) {
            whiteTexture_ = new Texture2D(16, 16, TextureFormat.ARGB32, false);
            var whitePixels = new Color[16 * 16];
            for (int i = 0; i < whitePixels.Length; i++)
                whitePixels[i] = Color.white;
            whiteTexture_.SetPixels(whitePixels);
            whiteTexture_.Apply();
            whiteTexture_.name = "White";
            iconTexture_ = TryLoadOwnIcon();
            atlas_ = ScriptableObject.CreateInstance<UITextureAtlas>();
            material_ = new Material(view.defaultAtlas.material);
            atlasTexture_ = new Texture2D(2, 2, TextureFormat.ARGB32, false);
            material_.mainTexture = atlasTexture_;
            atlas_.material = material_;
            atlas_.AddTextures(new[] { whiteTexture_, iconTexture_ });
            atlas_.material.mainTexture.filterMode = FilterMode.Point;
        }

        private static Texture2D TryLoadOwnIcon() {
            try {
                if (!PluginManager.exists) return null;
                foreach (var p in PluginManager.instance.GetPluginsInfo()) {
                    if (p == null || !p.instanceCreated || String.IsNullOrEmpty(p.modPath)
                        || !p.ContainsAssembly(typeof(UserMod).Assembly)) continue;
                    string path = Path.Combine(p.modPath, "uui_ar.png");
                    if (!File.Exists(path))
                        path = Path.Combine(Path.Combine(p.modPath, "Resources"), "uui_ar.png");
                    if (!File.Exists(path)) return null;
                    var texture = new Texture2D(2, 2, TextureFormat.ARGB32, false);
                    if (texture.LoadImage(File.ReadAllBytes(path))
                        && texture.width == 40 && texture.height == 40) {
                        texture.name = "ANRIcon";
                        return texture;
                    }
                    UnityEngine.Object.Destroy(texture);
                    return null;
                }
            } catch (Exception) { /* Use title without an icon. */ }
            return null;
        }

        private void Layout() {
            width_ = view_.fixedWidth;
            height_ = view_.fixedHeight;
            float startX = 80f;
            float nameWidth = Measure(semibold_, 25f, title_.text, 10000f, false).x;
            float subtitleWidth = Measure(semibold_, 21f, subtitle_.text, 10000f, false).x;
            float subtitleGap = 1f + Measure(semibold_, 25f, " ", 10000f, false).x;
            float requiredWidth = startX + nameWidth + subtitleGap + subtitleWidth + 16f;
            float width = Math.Min(Math.Max(720f, requiredWidth), width_ - 24f);
            float maxHeight = height_ - 24f;
            if (width < 240f || maxHeight < 220f)
                throw new InvalidOperationException("UI viewport too small");

            bool stacked = nameWidth + subtitleGap + subtitleWidth > width - startX - 12f;
            float titleHeight = Math.Max(25f,
                Measure(semibold_, 25f, title_.text, 10000f, false).y + 4f);
            float subtitleHeight = Math.Max(21f,
                Measure(semibold_, 21f, subtitle_.text, 10000f, false).y + 4f);
            float headerHeight = stacked
                ? Math.Max(78f, titleHeight + subtitleHeight + 12f)
                : Math.Max(56f, titleHeight + 16f);

            header_.size = new Vector2(width, headerHeight);
            header_.relativePosition = Vector3.zero;

            separator_.size = new Vector2(width, 1f);
            separator_.relativePosition = new Vector3(0f, headerHeight);

            float titleY = stacked ? 8f : (headerHeight - titleHeight) / 2f + 3f;
            icon_.relativePosition = new Vector3(35f, stacked ? titleY + (titleHeight - 40f) / 2f : (headerHeight - 40f) / 2f);
            title_.size = new Vector2(
                Math.Max(1f, Math.Min(nameWidth + 1f, width - startX - 12f)),
                titleHeight);
            title_.relativePosition = new Vector3(startX, titleY);

            float subtitleX = stacked ? startX : startX + nameWidth + subtitleGap;
            float subtitleY = stacked
                ? titleY + titleHeight + 4f
                : titleY + titleHeight - subtitleHeight;
            subtitle_.size = new Vector2(
                Math.Max(1f, Math.Min(subtitleWidth + 1f, width - subtitleX - 12f)),
                subtitleHeight);
            subtitle_.relativePosition = new Vector3(subtitleX, subtitleY);

            LayoutBody(width, maxHeight, headerHeight, "No room for readable text");
        }

        protected override float Flow(UIPanel container, float width) {
            float line = (float)Math.Ceiling(Math.Max(
                regular_.lineHeight * 16f / regular_.size,
                semibold_.lineHeight * 16f / semibold_.size)) + 3f;
            float y = 0f;
            foreach (string paragraph in paragraphs_) {
                float x = 0f;
                bool bold = false;
                foreach (string raw in paragraph.Replace("\n", " \n ").Split(' ')) {
                    if (raw == "\n") {
                        x = 0f;
                        y += line;
                        continue;
                    }
                    if (raw.Length == 0) continue;
                    bool wordBold = bold || raw.IndexOf('{') >= 0;
                    if (raw.IndexOf('{') >= 0) bold = true;
                    string word = raw.Replace("{", "").Replace("}", "");
                    UIFont font = wordBold ? semibold_ : regular_;
                    float size = (float)Math.Ceiling(Measure(font, 16f, word, 10000f, false).x) + 1f;
                    if (size > width) throw new InvalidOperationException("Word exceeds readable width");
                    if (x > 0f && x + size > width) { x = 0f; y += line; }
                    var label = Label(container, font, 16f,
                        wordBold ? new Color32(255, 255, 255, 255) : new Color32(223, 230, 230, 255));
                    label.text = word;
                    label.size = new Vector2(size + 1f, line);
                    label.relativePosition = new Vector3(x, y);
                    x += size + Measure(font, 16f, " ", 10000f, false).x;
                    if (raw.IndexOf('}') >= 0) bold = false;
                }
                y += line + 12f;
            }
            return Math.Max(line, y - 12f);
        }

        private void Acknowledge(UIComponent component, UIMouseEventParameter p) {
            if (!pushed_ || !ReferenceEquals(UIView.GetModalComponent(), panel_)) return;
            closing_ = true;
            TryFinish();
        }
        private void SceneChanged(Scene previous, Scene current) {
            if (!current.Equals(scene_)) { closing_ = true; TryFinish(); }
        }
        private void Update() {
            try {
                if (closing_) { TryFinish(); return; }
                if (view_ == null || panel_ == null
                    || !SceneManager.GetActiveScene().Equals(scene_)
                    || !panel_.isVisible) {
                    closing_ = true;
                    TryFinish();
                } else if (width_ != view_.fixedWidth || height_ != view_.fixedHeight) {
                    Layout();
                }
            } catch (Exception ex) {
                Debug.LogWarning("[ANRCG] InactiveNotice Update failed: " + ex.GetType().Name);
                closing_ = true;
                TryFinish();
            }
        }
        private void TryFinish() {
            if (finishing_) return;
            if (pushed_ && view_ != null
                && !ReferenceEquals(UIView.GetModalComponent(), panel_)) return;
            try {
                if (pushed_ && view_ != null) UIView.PopModal();
            } catch (Exception ex) {
                Debug.LogWarning("[ANRCG] InactiveNotice Modal release: " + ex.GetType().Name);
                if (view_ != null && ReferenceEquals(UIView.GetModalComponent(), panel_)) return;
            }
            pushed_ = false;
            finishing_ = true;
            SceneManager.activeSceneChanged -= SceneChanged;
            if (scroll_ != null) scroll_.eventValueChanged -= Scrolled;
            if (leftScroll_ != null) leftScroll_.eventValueChanged -= Scrolled;
            if (viewport_ != null) viewport_.eventMouseWheel -= Wheel;
            if (ok_ != null) ok_.eventClicked -= Acknowledge;
            if (panel_ != null) { panel_.isVisible = false; Destroy(panel_.gameObject); }
            if (atlas_ != null) Destroy(atlas_);
            if (material_ != null) Destroy(material_);
            if (atlasTexture_ != null) Destroy(atlasTexture_);
            if (iconTexture_ != null) Destroy(iconTexture_);
            if (whiteTexture_ != null) Destroy(whiteTexture_);
            enabled = false;
            Destroy(gameObject);
        }
        private void OnDestroy() {
            SceneManager.activeSceneChanged -= SceneChanged;
            if (!finishing_) { closing_ = true; TryFinish(); }
        }
    }
}
