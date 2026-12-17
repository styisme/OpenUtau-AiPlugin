using System;
using System.IO;
using System.Text.Json;
using OpenUtau.Core;
using OpenUtau.Core.Util;
using Serilog;

namespace OpenUtau.AiPlugin {
    /// <summary>
    /// The plugin's own settings file. A package cannot add fields to the app's preferences, so the
    /// provider list lives in <c>Data/AiPlugin/settings.json</c> and is written whenever a window
    /// changes it. Nothing secret is stored: cloud providers read their key from the environment.
    /// </summary>
    public class AiSettingsStore {
        public static AiSettingsStore Inst { get; } = new AiSettingsStore();

        static readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions {
            WriteIndented = true,
        };

        AiSettingsStore() {
            Path = System.IO.Path.Combine(PathManager.Inst.DataPath, "AiPlugin", "settings.json");
            Current = Load(Path);
        }

        public string Path { get; }

        public AiPreferences Current { get; private set; }

        public void Save() {
            try {
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path)!);
                File.WriteAllText(Path, JsonSerializer.Serialize(Current, jsonOptions));
            } catch (Exception e) {
                Log.Error(e, "Failed to save AI settings to {path}", Path);
            }
        }

        /// <summary>Replaces the settings object, e.g. after a window edited the provider list.</summary>
        public void Replace(AiPreferences preferences) {
            Current = preferences;
            Save();
        }

        static AiPreferences Load(string path) {
            try {
                if (!File.Exists(path)) {
                    return new AiPreferences();
                }
                var loaded = JsonSerializer.Deserialize<AiPreferences>(File.ReadAllText(path), jsonOptions);
                if (loaded == null) {
                    return new AiPreferences();
                }
                // A file written by an older version may lack whole lists; the defaults fill in.
                loaded.providers ??= AiCatalog.DefaultProviders();
                return loaded;
            } catch (Exception e) {
                Log.Error(e, "Failed to read AI settings from {path}", path);
                return new AiPreferences();
            }
        }
    }
}
