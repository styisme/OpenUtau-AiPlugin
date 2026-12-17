OpenUtau AI assistant
=====================

An AI assistant for OpenUtau, installed as a package: the app has no knowledge of it beyond the
plugin interface, and deleting this package removes every trace of it.

Two ways in, depending on the OpenUtau build:

1. Plugins menu (builds that can load UI plugins)
   The main window gains:

     Free chat...        talk to the model; it can read and edit the open project
     Draft LRC/SRT...    write a timed lyric draft from the notes of the selected part
     Fill lyrics...      fit LRC, SRT, plain text or a pasted file onto the notes
     Rewrite lyrics...   change language or theme while keeping the syllable count
     AI settings...      providers, models, and downloading local models with ollama

2. Traditional plugin (every build, including current releases)
   Copy OpenUtau.AiPlugin.dll — not the .Host.dll — into the folder next to the singers and
   renderers, then restart:

     Windows, installed:   Documents\OpenUtau\Plugins
     Windows, portable:    Plugins next to OpenUtau.exe
     macOS:                ~/Library/OpenUtau/Plugins
     Linux:                ~/.local/share/OpenUtau/Plugins (or $XDG_DATA_HOME/OpenUtau/Plugins)

   The main window also gains an AI menu, before Help, with the same five entries, so nothing has to
   be done from the piano roll. And the piano roll's Notes menu lists, under the batch edits:

     AI: Ask the assistant...
     AI: Draft LRC/SRT...
     AI: Fill lyrics...
     AI: Rewrite lyrics...
     AI: Settings...

   These are launchers: they open the assistant window and return, so the piano roll never waits
   on a model. Every edit the assistant makes is its own undo step.

   How the menu gets there: the window is an Avalonia window and the plugin is an Avalonia library, so
   the item is added through the visual tree. Nothing is patched, no app type is reflected on, and the
   entry points are the plugin's own windows.

Models
  Local:   Ollama (http://localhost:11434/v1), llama.cpp server (http://localhost:8080/v1),
           LM Studio. Start one of them first; nothing is bundled and no model is loaded inside
           OpenUtau.
  Cloud:   DeepSeek, Qwen/DashScope, OpenAI, Moonshot, Zhipu, OpenRouter. Each reads its key from
           an environment variable named in the settings, so no secret is written to disk.

What the assistant can do
  It calls the same project operations the editor uses: notes (add, move, resize, delete, pitch,
  lyrics), parts (add, delete, move, resize, rename, duplicate), tracks (add, delete, move, rename,
  singer, phonemizer, mute, solo, volume, pan, colour) and project settings (tempo, time signature,
  key). Every call is one undo step, so Ctrl+Z takes back exactly one tool call.

Settings file
  Data/AiPlugin/settings.json inside the OpenUtau data folder.

Uninstalling
  Package install: Menu > Tools > Packages, or delete Data/Dependencies/openutau-ai.
  Traditional install: delete OpenUtau.AiPlugin.dll from the Plugins folder.
  The Plugins menu keeps its items until OpenUtau restarts, because a loaded assembly cannot be
  unloaded in place.
