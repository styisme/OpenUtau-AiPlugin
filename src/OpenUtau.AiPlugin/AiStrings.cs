using System.Collections.Generic;

namespace OpenUtau.AiPlugin {
    /// <summary>
    /// The plugin's own strings. They stay here instead of the app's string tables because the app
    /// does not know this plugin exists; a package is installed and removed on its own.
    /// </summary>
    public static class AiStrings {
        static readonly Dictionary<string, string> strings = new() {
            ["menu.ai"] = "AI",
            ["menu.ai.chat"] = "Free chat...",
            ["menu.ai.draft"] = "Draft LRC/SRT...",
            ["menu.ai.fill"] = "Fill lyrics...",
            ["menu.ai.rewrite"] = "Rewrite lyrics...",
            ["menu.ai.settings"] = "AI settings...",
            ["dialogs.ai.caption"] = "AI assistant",
            ["ai.model"] = "Model",
            ["ai.provider"] = "Provider",
            ["ai.baseurl"] = "Base URL",
            ["ai.keyenv"] = "API key environment variable",
            ["ai.attach"] = "Attach...",
            ["ai.send"] = "Send",
            ["ai.stop"] = "Stop",
            ["ai.clear"] = "Clear",
            ["ai.deepthinking"] = "Deep thinking",
            ["ai.websearch"] = "Web search",
            ["ai.targetpart"] = "Part",
            ["ai.applytopart"] = "Apply to part",
            ["ai.inputwatermark"] = "Ask the assistant, or paste lyrics. Shift+Enter for a new line.",
            ["ai.localmodels"] = "Local models",
            ["ai.downloadlog"] = "Download progress appears here",
            ["ai.downloadrecommended"] = "Download recommended",
            ["ai.downloadselected"] = "Download",
            ["ai.settings"] = "AI settings...",
            ["ai.settings.caption"] = "AI settings",
            ["ai.settings.hint"] = "Local providers need Ollama, llama.cpp or LM Studio with an OpenAI compatible endpoint running. Cloud providers read the key from the named environment variable, so no secret is written to the settings file.",
            ["ai.applied"] = "Applied: {0}",
            ["ai.assistant"] = "Assistant",
            ["ai.system"] = "System",
            ["ai.you"] = "You",
            ["ai.thinking"] = "Thinking...",
            ["ai.stopped"] = "Stopped.",
            ["ai.tool"] = "Tool",
            ["ai.tool.limit"] = "Stopped after too many tool calls.",
            ["ai.empty"] = "(empty reply)",
            ["ai.track"] = "track",
            ["ai.error.noprovider"] = "No AI provider is configured. Open AI settings first.",
            ["ai.error.noproject"] = "Open a project first, then ask the assistant to edit it.",
            ["ai.error.noollama"] = "Ollama was not found on PATH. Install it from ollama.com, then reopen this window.",
            ["ai.filetosend"] = "Choose a lyric or text file",
            ["ai.downloaddone"] = "Downloaded {0}",
            ["ai.downloadfailed"] = "Download failed (exit {0})",
            ["ai.intro.chat"] = "Ask me to edit the project, explain a part, or draft lyrics. I can use the project tools directly.",
            ["ai.intro.draft"] = "I will draft timestamped lyrics for the selected part. Say how many lines, or leave it to me.",
            ["ai.intro.fill"] = "Paste or attach lyrics (LRC, SRT or plain text) and I will fit them onto the notes of the selected part.",
            ["ai.intro.rewrite"] = "Tell me how to rewrite the selected lyrics: language, theme, or keep the syllable count.",
            ["button.ok"] = "Ok",
        };

        public static string Get(string key) => strings.TryGetValue(key, out var value) ? value : key;
    }
}
