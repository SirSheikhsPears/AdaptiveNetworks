
namespace AdaptiveRoads.LifeCycle {
    using System;
    using System.Linq;
    using ColossalFramework.Plugins;
    using ColossalFramework.UI;
    using UnityEngine;
    using UnityEngine.SceneManagement;

    internal sealed class InactiveNoticeGate : MonoBehaviour {
        private UserMod self_;
        private PluginManager.PluginInfo? own_;
        private ConflictGuardDependency.Status tm_ = ConflictGuardDependency.Status.Unknown;
        private string? competitor_;
        private string details_ = "; state=Unknown";
        private float deadline_;
        private float readySince_;
        private bool attempted_;
        private float unverifiedSince_ = -1f;

        internal void Initialize(UserMod self) {
            self_ = self;
            deadline_ = Time.realtimeSinceStartup + 1800f;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
            if (scene.name != "MainMenu" ||
                self_ == null ||
                attempted_ ||
                ConflictGuard.State != ConflictGuard.Decision.Pending)
                return;
            Debug.Log("[ANRCG] InactiveNotice MainMenu sceneLoaded; reason=" +
                ConflictGuard.GetStartupAutoLoadReason(self_));
            var result = ConflictGuard.TryCancelStartupAutoLoad(self_, true);
            Debug.Log("[ANRCG] InactiveNotice MainMenu AutoLoad result=" + result);
        }

        private void Update() {
            if (attempted_) return;

            try {
                if (self_ == null ||
                    ConflictGuard.State != ConflictGuard.Decision.Pending) {
                    Finish();
                    return;
                }

                var result = ConflictGuard.TryCancelStartupAutoLoad(self_, false);
                if (result != ConflictGuard.StartupAutoLoadResult.None)
                    Debug.Log("[ANRCG] InactiveNotice Update AutoLoad result=" + result);

                if (Time.realtimeSinceStartup > deadline_) {
                    Finish();
                    return;
                }

                // Check for a blocked peer before leaving for Game or AssetEditor.
                bool firstRead = own_ == null;
                if (firstRead && ConflictGuard.TryReadOwnState(self_, out bool isEnabled, out var own)) {
                    if (isEnabled) { Finish(); return; }
                    own_ = own;
                    if (!ConflictGuardNotice.CanShow) return;
                    ConflictGuard.ANMatch match = default;
                    try {
                        var plugins = PluginManager.instance.GetPluginsInfo().ToArray();
                        var other = ConflictGuard.InspectANCompetitor(plugins, self_, own, out match);
                        tm_ = ConflictGuardDependency.Inspect(plugins, self_, ref match);
                        competitor_ = ConflictGuardText.Competitor(other, match.Version);
                        details_ = ConflictGuard.CompetitorDetails(own, other, match);
                    } catch (Exception ex) {
                        Debug.LogWarning("[ANRCG] InactiveNotice Read-only catalog status unavailable: " +
                            ex.GetType().Name);
                    }
                    var reporter = ConflictGuard.BlockedReporter(match, out var disabled);
                    if (reporter != null) {
                        ConflictGuard.Write("other decision=Blocked; reporter=" + reporter + "; disable=" + disabled + details_);
                        ConflictGuardNotice.Queue(self_, true, disabled, tm_, competitor_, reporter);
                        Finish();
                        return;
                    }
                }

                string scene = SceneManager.GetActiveScene().name;

                if (scene == "Game" || scene == "AssetEditor") {
                    Finish();
                    return;
                }

                if (own_ == null || (scene != "IntroScreen" && scene != "Startup")) {
                    readySince_ = 0f;
                    return;
                }

                if (!LoadingManager.exists ||
                    LoadingManager.instance.m_currentlyLoading) {
                    readySince_ = 0f;
                    return;
                }

                UIView view = UIView.GetAView();
                if (view == null || !UIView.isVisible ||
                    view.defaultFont == null) {
                    readySince_ = 0f;
                    return;
                }

                if (UIView.HasModalInput() ||
                    UIView.GetModalComponent() != null) {
                    readySince_ = 0f;
                    return;
                }

                GameObject news = GameObject.Find(
                    "(Library) WhatsNewPanelPanel");

                if (news != null) {
                    UIPanel panel = news.GetComponent<UIPanel>();
                    if (panel != null && panel.isVisible) {
                        readySince_ = 0f;
                        return;
                    }
                }

                // Keep the menu retry without a second gate lookup on the first frame.
                if (!firstRead) {
                    bool found = ConflictGuard.TryReadOwnState(self_, out isEnabled, out own);
                    if (found && isEnabled) { Finish(); return; }
                    if (!found || !ReferenceEquals(own, own_)) {
                        own_ = null;
                        tm_ = ConflictGuardDependency.Status.Unknown;
                        competitor_ = null;
                        details_ = "; state=Unknown";
                        readySince_ = 0f;
                        return;
                    }
                }

                if (readySince_ == 0f) {
                    readySince_ = Time.realtimeSinceStartup;
                    return;
                }

                if (Time.realtimeSinceStartup - readySince_ < 1f)
                    return;

                // Show "broken off" only after a confirmed Direct Load stop.
                bool direct = ConflictGuard.HasDirectLoadArguments() ||
                    ConflictGuard.AutoLoadStopState != ConflictGuard.StartupAutoLoadStopState.None;
                bool interrupted = direct && ConflictGuard.StartupAutoLoadInterrupted;
                if (direct && !interrupted) {
                    if (unverifiedSince_ < 0f) unverifiedSince_ = Time.realtimeSinceStartup;
                    if (Time.realtimeSinceStartup - unverifiedSince_ < 1.5f) return;
                }
                interrupted = ConflictGuard.AutoLoadConfirmedForNotice;
                if (!ConflictGuardNotice.CanShow ||
                    InactiveNotice.TryOpen(interrupted, direct && !interrupted, tm_, competitor_, details_)) {
                    attempted_ = true;
                    Finish();
                } else {
                    readySince_ = 0f;
                }
            } catch (Exception ex) {
                Debug.LogWarning(
                    "[ANRCG] InactiveNotice Gate failed: " +
                    ex.GetType().Name);
                Finish();
            }
        }

        private void Finish() {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            enabled = false;
            Destroy(gameObject);
        }

        private void OnDestroy() {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
}
