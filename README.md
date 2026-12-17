# OpenUtau AI assistant

An AI assistant for [OpenUtau](https://github.com/openutau/OpenUtau), shipped as a plugin instead of
a patch to the editor. Install it and the app gains chat, lyric drafting, lyric filling, lyric
rewriting and model settings; remove it and the app is exactly as it was.

It works on today's OpenUtau: the traditional install is a DLL in the `Plugins` folder, which the
app has scanned for years, and it puts an **AI** menu in the main window. The package install adds
the same thing to a build with the plugin host.

## Install

Two ways in. The second one works on every OpenUtau build, including current releases, because it
only uses the plugin mechanism the app has had for years.

**1. As a package (builds that can load UI plugins)**

1. Get `openutau-ai-1.2.0.oudep` from [Releases](../../releases).
2. OpenUtau → **Tools → Packages** → *Install* → pick the file.
3. Restart, then use the new **Plugins** menu.

Needs a build with the `DllLoader` entrypoint ([openutau/OpenUtau#2679](https://github.com/openutau/OpenUtau/pull/2679)).
Any other build logs an unknown loader and leaves the menu empty; use method 2 instead.

**2. As a traditional plugin (every build, today)**

1. Get `OpenUtau.AiPlugin.dll` from the same release.
2. Copy it into the Plugins folder and restart:

   | Platform | Folder |
   | --- | --- |
   | Windows (installed) | `Documents\OpenUtau\Plugins` |
   | Windows (portable) | `Plugins` next to `OpenUtau.exe` |
   | macOS | `~/Library/OpenUtau/Plugins` |
   | Linux | `~/.local/share/OpenUtau/Plugins` (or `$XDG_DATA_HOME/OpenUtau/Plugins`) |

3. The main window gains an **AI** menu just before *Help* — `Free chat...`, `Draft LRC/SRT...`,
   `Fill lyrics...`, `Rewrite lyrics...`, `AI settings...` — so the assistant is reachable without
   opening the piano roll. The piano roll's **Notes** menu lists the same five under the batch edits,
   with an `AI: ` prefix.

The menu is added through Avalonia's visual tree, because a stock build has no plugin API to ask: the
window is an Avalonia window and this is an Avalonia library. No app type is reflected on, nothing is
patched, and the items open the plugin's own windows. On a build with the plugin host the entry is
skipped, since the Plugins menu already lists the same things.

A DLL in that folder is scanned for `BatchEdit` implementations, which is exactly what these five
are: launchers that open the assistant window and return at once, so the piano roll never blocks on
a request. The edits themselves still go through the document commands, one undo step each.

## Models

The assistant speaks the OpenAI chat protocol, so one client covers every backend.

| Local | Cloud |
| --- | --- |
| Ollama `http://localhost:11434/v1` | DeepSeek, Qwen / DashScope |
| llama.cpp server `http://localhost:8080/v1` | OpenAI, Moonshot, Zhipu |
| LM Studio | OpenRouter, any OpenAI compatible URL |

Local and cloud providers sit in the same list and can be switched per window. Keys are read from
an environment variable you name in the settings, so nothing secret is written to disk. The
settings window lists local models with their size and memory need, marks which fit the machine,
and installs the one you pick with `ollama pull`.

## What the assistant can do

It calls the same document operations the editor calls, so an AI edit and a hand edit are the same
edit — including undo: **one tool call is one Ctrl+Z**.

- notes: `add_note`, `add_notes`, `delete_notes`, `move_notes`, `resize_notes`, `set_note_pitch`,
  `set_lyrics`, `apply_timed_lyrics`
- parts: `add_part`, `delete_part`, `move_part`, `resize_part`, `rename_part`, `duplicate_part`
- tracks: `add_track`, `delete_track`, `move_track`, `rename_track`, `set_track` (singer,
  phonemizer, mute, solo, volume, pan, colour)
- project: `set_tempo`, `set_time_signature`, `set_key`, `save_project`
- reading: `get_capabilities`, `get_project_info`, `get_tracks`, `get_parts`, `get_notes`,
  `get_tempo_map`, `search_notes`, `export_lyrics`

## Command line tool

`src/OpenUtau.AiPlugin.Cli` exposes the same tools to an outside agent (an IDE assistant, a script,
another chat window), plus what the UI only does through dialogs: create a project, run a script of
edits with one save, import lyrics into every part, dry run without writing, and export LRC/SRT for
the whole project.

```sh
dotnet build src/OpenUtau.AiPlugin.Cli -p:OpenUtauRoot=/path/to/OpenUtau
openutau-ai-cli new song.ustx --bpm 120
openutau-ai-cli batch song.ustx --file script.json
openutau-ai-cli export-lyrics song.ustx --format lrc --out song.lrc
openutau-ai-cli serve song.ustx          # one JSON request per line
```

`--dry-run` applies everything in memory and never writes. `batch --continue-on-error` keeps going
after a failed item but then does not save, so a partly failed script cannot leave a half-edited
project behind.

## Build the package

The plugin compiles against an OpenUtau checkout, because the app is its host:

```sh
git clone https://github.com/openutau/OpenUtau
git clone https://github.com/styisme/OpenUtau-AiPlugin
cd OpenUtau-AiPlugin
./build.sh                    # ../openutau-pr by default, or set OPENUTAU_ROOT
```

`build.sh` writes `dist/openutau-ai-<version>.oudep`, which is a zip holding `oudep.yaml`, the
plugin assembly and a short readme. OpenUtau.Core and Avalonia are not bundled: the package binds
to the copies the running app already has, so a plugin can never end up with a second, invisible
copy of the editor's types.

## Layout

```
package/oudep.yaml             package metadata: id, version, entrypoints
src/OpenUtau.AiPlugin/         the plugin: AiPlugin entry, agent + tools, windows, settings
src/OpenUtau.AiPlugin.Cli/     the command line front end
build.sh                       release build and .oudep packaging
```

## Settings and uninstall

- Settings: `Data/AiPlugin/settings.json` in the OpenUtau data folder.
- Uninstall (package): **Tools → Packages**, or delete `Data/Dependencies/openutau-ai`. The Plugins
  menu keeps its items until a restart, because a loaded assembly cannot be unloaded in place.
- Uninstall (traditional): delete `OpenUtau.AiPlugin.dll` from the Plugins folder.

## Licence

MIT, see [LICENSE](LICENSE).
