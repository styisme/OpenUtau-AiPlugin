using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using OpenUtau.AiPlugin.Views;
using OpenUtau.Core;
using Serilog;

namespace OpenUtau.AiPlugin {
    /// <summary>
    /// The five things a person can start. Both entry points of this package — the Plugins menu
    /// (when the app can load UI plugins) and the piano roll's batch edit menu (which every build
    /// has) — call these, so the behaviour cannot drift between them.
    /// </summary>
    public static class AiActions {
        /// <summary>
        /// The main window. Both entry points run on the UI thread and the app has exactly one main
        /// window, so a plugin does not need a reference to it.
        /// </summary>
        public static Window? Owner =>
            (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;

        public static void OpenChat() => Open(AiAssistantMode.Chat, null);

        public static void OpenDraft() => Open(AiAssistantMode.LyricsDraft, AiStrings.Get("ai.intro.draft"));

        public static void OpenFill() => Open(AiAssistantMode.FillLyrics, AiStrings.Get("ai.intro.fill"));

        public static void OpenRewrite() => Open(AiAssistantMode.RewriteLyrics, AiStrings.Get("ai.intro.rewrite"));

        public static void OpenSettings() {
            var owner = Owner;
            if (owner == null) {
                return;
            }
            try {
                var window = new AiSettingsWindow();
                window.Show(owner);
                window.Activate();
            } catch (Exception e) {
                Log.Error(e, "AI settings window failed");
            }
        }

        static void Open(AiAssistantMode mode, string? prompt) {
            var owner = Owner;
            if (owner == null) {
                // No main window means the app is shutting down; nothing to put the window in.
                return;
            }
            try {
                if (!AiClient.Inst.IsConfigured) {
                    // Sending the user to the settings first is friendlier than an error on send.
                    OpenSettings();
                    return;
                }
                if (DocManager.Inst.Project == null) {
                    // Reachable from the main window menu, where there is no part to work on yet.
                    AiNotice.Show(owner, AiStrings.Get("ai.error.noproject"));
                    return;
                }
                var window = new AiAssistantWindow(mode, prompt);
                // Not ShowDialog: a batch edit runs inside a command and cannot await a modal loop.
                window.Show(owner);
                window.Activate();
            } catch (Exception e) {
                Log.Error(e, "AI window failed");
            }
        }
    }
}
