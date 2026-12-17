OpenUtau AI assistant
=====================

An AI assistant for OpenUtau, installed as a package: the app has no knowledge of it beyond the
plugin interface, and deleting this package removes every trace of it.

After installing, the Plugins menu in the main window gains:

  Free chat...        talk to the model; it can read and edit the open project
  Draft LRC/SRT...    write a timed lyric draft from the notes of the selected part
  Fill lyrics...      fit LRC, SRT, plain text or a pasted file onto the notes
  Rewrite lyrics...   change language or theme while keeping the syllable count
  AI settings...      providers, models, and downloading local models with ollama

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
  Menu > Tools > Packages, or delete the package folder: Data/Dependencies/openutau-ai.
  The Plugins menu keeps its items until OpenUtau restarts, because a loaded assembly cannot be
  unloaded in place.
