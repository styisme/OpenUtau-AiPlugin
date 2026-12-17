using OpenUtau.App.Plugins;

namespace OpenUtau.AiPlugin.Host {
    /// <summary>
    /// What the DllLoader finds. It only names the actions; the assistant itself stays in the core
    /// assembly so the same code also runs as a traditional plugin on builds without a Plugins menu.
    /// </summary>
    public class AiPlugin : IAppPlugin {
        public string Name => "AI assistant";

        public void Start(IAppPluginHost host) {
            host.AddMenuItem(AiStrings.Get("menu.ai.chat"), AiActions.OpenChat);
            host.AddMenuItem(AiStrings.Get("menu.ai.draft"), AiActions.OpenDraft);
            host.AddMenuItem(AiStrings.Get("menu.ai.fill"), AiActions.OpenFill);
            host.AddMenuItem(AiStrings.Get("menu.ai.rewrite"), AiActions.OpenRewrite);
            host.AddMenuItem(AiStrings.Get("menu.ai.settings"), AiActions.OpenSettings);
        }
    }
}
