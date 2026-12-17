using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using OpenUtau.AiPlugin.Views;
using OpenUtau.App.Plugins;
using OpenUtau.Core;
using Serilog;

namespace OpenUtau.AiPlugin {
    /// <summary>
    /// Entry point found by OpenUtau's DllLoader. It adds the AI items to the Plugins menu; every
    /// menu action opens a window from this assembly, and the editing goes through the same
    /// document commands a hand edit uses.
    /// </summary>
    public class AiPlugin : IAppPlugin {
        public string Name => "AI assistant";

        public void Start(IAppPluginHost host) {
            host.AddMenuItem(AiStrings.Get("menu.ai.chat"), () => Open(AiAssistantMode.Chat, null));
            host.AddMenuItem(AiStrings.Get("menu.ai.draft"),
                () => Open(AiAssistantMode.LyricsDraft, AiStrings.Get("ai.intro.draft")));
            host.AddMenuItem(AiStrings.Get("menu.ai.fill"),
                () => Open(AiAssistantMode.FillLyrics, AiStrings.Get("ai.intro.fill")));
            host.AddMenuItem(AiStrings.Get("menu.ai.rewrite"),
                () => Open(AiAssistantMode.RewriteLyrics, AiStrings.Get("ai.intro.rewrite")));
            host.AddMenuItem(AiStrings.Get("menu.ai.settings"), OpenSettings);
        }

        /// <summary>The window the app shows last, which owns a dialog opened from a menu item.</summary>
        static Window? Owner =>
            (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;

        async void OpenSettings() {
            var owner = Owner;
            if (owner == null) {
                return;
            }
            await new AiSettingsWindow().ShowDialog(owner);
        }

        async void Open(AiAssistantMode mode, string? prompt) {
            var owner = Owner;
            if (owner == null || DocManager.Inst.Project == null) {
                return;
            }
            try {
                if (!AiClient.Inst.IsConfigured) {
                    // Sending the user to the settings first is friendlier than an error on send.
                    await new AiSettingsWindow().ShowDialog(owner);
                    if (!AiClient.Inst.IsConfigured) {
                        return;
                    }
                }
                await new AiAssistantWindow(mode, prompt).ShowDialog(owner);
            } catch (Exception e) {
                Log.Error(e, "AI window failed");
            }
        }
    }
}
