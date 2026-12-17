using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace OpenUtau.AiPlugin.Views {
    /// <summary>
    /// A one button message. The main window menu can be reached before a project is open — the piano
    /// roll entry cannot — so "nothing happens" is not an acceptable answer there.
    /// Nothing here is modal: the entry points run inside command callbacks that must return.
    /// </summary>
    public static class AiNotice {
        public static void Show(Window owner, string text) {
            var ok = new Button {
                Content = AiStrings.Get("button.ok"),
                HorizontalAlignment = HorizontalAlignment.Right,
            };
            var window = new Window {
                Title = AiStrings.Get("dialogs.ai.caption"),
                Width = 380,
                SizeToContent = SizeToContent.Height,
                CanResize = false,
                ShowInTaskbar = false,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Content = new StackPanel {
                    Margin = new Thickness(16),
                    Spacing = 16,
                    Children = {
                        new TextBlock { Text = text, TextWrapping = Avalonia.Media.TextWrapping.Wrap },
                        ok,
                    },
                },
            };
            ok.Click += (_, _) => window.Close();
            window.Show(owner);
            window.Activate();
        }
    }
}
