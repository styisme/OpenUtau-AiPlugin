using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Serilog;

namespace OpenUtau.AiPlugin.Views {
    /// <summary>
    /// Adds an AI menu to the main window without any help from the app.
    ///
    /// The packaged install gets a menu handed to it by the plugin host; a stock build offers no such
    /// API. But the main window is an Avalonia window and this assembly speaks Avalonia, so the menu
    /// is added through the visual tree instead of through the app: find the one <see cref="Menu"/> in
    /// the window, put an item in it. Nothing is patched and nothing is reflected on app types, so
    /// this keeps working as long as the window keeps a menu bar — the same assumption the piano roll
    /// batch edit entry already relies on.
    ///
    /// Timing is the only real problem. The assembly is loaded while the app starts, before the main
    /// window is on screen, so installation is retried on the dispatcher until the window appears and
    /// the menu exists. <see cref="EnsureInstalled"/> is idempotent and is also called when the app
    /// builds its batch edit list, so a late load still ends up with the menu.
    /// </summary>
    public static class AiMainMenu {
        /// <summary>Marks the item so a retry, or a second entry point, cannot add a duplicate.</summary>
        const string ItemName = "AiPluginMenu";

        static readonly TimeSpan RetryInterval = TimeSpan.FromSeconds(1);

        /// <summary>About two minutes: long enough for a slow start, short enough to give up quietly.</summary>
        const int MaxAttempts = 120;

        static bool installed;
        static bool queued;
        static bool gaveUp;
        static int attempts;
        static DispatcherTimer? timer;

        /// <summary>
        /// Runs when the assembly loads, that is, while the app scans its plugin folder. That is the
        /// earliest possible moment, and also far too early for the window, hence the retries.
        /// </summary>
        // CA2255 warns about module initializers in libraries. This library is a plugin: the host
        // never calls into it, so loading the assembly is the only start signal it will ever get.
#pragma warning disable CA2255
        [ModuleInitializer]
        internal static void Initialize() => EnsureInstalled();
#pragma warning restore CA2255

        /// <summary>
        /// Installs the menu if it can, and arranges a retry if it cannot. Safe to call any number of
        /// times from any thread.
        /// </summary>
        public static void EnsureInstalled() {
            if (installed || gaveUp) {
                return;
            }
            if (!Dispatcher.UIThread.CheckAccess()) {
                Dispatcher.UIThread.Post(EnsureInstalled, DispatcherPriority.Background);
                return;
            }
            if (TryInstall()) {
                return;
            }
            StartRetrying();
        }

        /// <summary>Builds and inserts the menu. Returns false while the window is not ready yet.</summary>
        static bool TryInstall() {
            if (installed) {
                return true;
            }
            try {
                if (AiActions.Owner is not Window window) {
                    return false;
                }
                // The main window has exactly one menu bar; the filter keeps a stray popup menu from
                // being mistaken for it.
                var menu = window.GetVisualDescendants()
                    .OfType<Menu>()
                    .FirstOrDefault(m => m.IsVisible);
                if (menu == null) {
                    return false;
                }
                if (menu.Items.OfType<MenuItem>().Any(item => item.Name == ItemName)) {
                    installed = true;
                    return true;
                }
                if (menu.Items.OfType<MenuItem>().Any(item => item.Name == "PluginsMenu")) {
                    // A build with the plugin host hands the package route its own menu there, and
                    // that route already lists these five. Adding a second copy would be noise.
                    installed = true;
                    return true;
                }
                var item = Build();
                // Next to Help rather than after it, which is where a plugin menu belongs. The header
                // is looked up as a resource so this still finds Help in a translated build; if the
                // lookup fails the menu simply goes last.
                var helpIndex = HelpIndex(menu);
                if (helpIndex >= 0) {
                    menu.Items.Insert(helpIndex, item);
                } else {
                    menu.Items.Add(item);
                }
                installed = true;
                StopRetrying();
                Log.Information("AI menu added to the main window");
                return true;
            } catch (Exception e) {
                // A window that cannot be reached is not fatal: the piano roll entry still works.
                Log.Error(e, "Could not add the AI menu to the main window");
                return false;
            }
        }

        static MenuItem Build() {
            var ai = new MenuItem {
                Name = ItemName,
                Header = AiStrings.Get("menu.ai"),
            };
            ai.Items.Add(Entry("menu.ai.chat", AiActions.OpenChat));
            ai.Items.Add(Entry("menu.ai.draft", AiActions.OpenDraft));
            ai.Items.Add(Entry("menu.ai.fill", AiActions.OpenFill));
            ai.Items.Add(Entry("menu.ai.rewrite", AiActions.OpenRewrite));
            // The app draws separators as a one pixel tall item with a dash, not as a Separator.
            ai.Items.Add(new MenuItem { Header = "-", Height = 1 });
            ai.Items.Add(Entry("menu.ai.settings", AiActions.OpenSettings));
            return ai;
        }

        static MenuItem Entry(string key, Action action) {
            var item = new MenuItem { Header = AiStrings.Get(key) };
            item.Click += (_, _) => {
                try {
                    action();
                } catch (Exception e) {
                    Log.Error(e, "AI menu action failed");
                }
            };
            return item;
        }

        /// <summary>Index of the Help item, or -1 when the header cannot be identified.</summary>
        static int HelpIndex(Menu menu) {
            var help = Application.Current?.TryFindResource("menu.help", out var value) == true
                ? value as string
                : null;
            if (string.IsNullOrEmpty(help)) {
                return -1;
            }
            var items = menu.Items.OfType<MenuItem>().ToList();
            for (var i = 0; i < items.Count; i++) {
                if (string.Equals(items[i].Header as string, help, StringComparison.Ordinal)) {
                    return menu.Items.IndexOf(items[i]);
                }
            }
            return -1;
        }

        static void StartRetrying() {
            if (queued || installed || gaveUp) {
                return;
            }
            queued = true;
            attempts = 0;
            timer = new DispatcherTimer { Interval = RetryInterval };
            timer.Tick += (_, _) => {
                attempts++;
                if (TryInstall()) {
                    StopRetrying();
                } else if (attempts >= MaxAttempts) {
                    // The piano roll entry is unaffected, so this is a downgrade, not a failure.
                    gaveUp = true;
                    StopRetrying();
                    Log.Warning("Gave up adding the AI menu: the main window has no reachable menu bar");
                }
            };
            timer.Start();
        }

        static void StopRetrying() {
            timer?.Stop();
            timer = null;
            queued = false;
        }
    }
}
