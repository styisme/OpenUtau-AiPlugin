using System;
using System.Collections.Generic;
using OpenUtau.Core;
using OpenUtau.Core.Doc;
using OpenUtau.AiPlugin.Views;
using OpenUtau.Core.Editing;

namespace OpenUtau.AiPlugin {
    /// <summary>
    /// The traditional entry point: any DLL in <c>Data/Plugins</c> whose exported types implement
    /// <see cref="BatchEdit"/> shows up in the piano roll's note menus, on every build of OpenUtau.
    /// That makes the assistant usable today, without the Plugins menu or the DllLoader.
    ///
    /// A batch edit is normally a pure function over the selection. These are launchers: they open
    /// the assistant window and return at once, and the edits the assistant makes arrive through the
    /// document commands with their own undo step. Nothing here waits for a model, so the piano roll
    /// never freezes on a request.
    /// </summary>
    public abstract class AiBatchEdit : BatchEdit {
        readonly Action action;

        protected AiBatchEdit(string name, Action action) {
            Name = name;
            this.action = action;
            // The app builds these while its main window is already on screen, so this is a second,
            // later chance to add the main window menu if the startup retries ran out.
            AiMainMenu.EnsureInstalled();
        }

        /// <summary>Shown as is: the app only translates keys it knows, and it cannot know ours.</summary>
        public string Name { get; }

        public void Run(ProjectDoc doc, Guid partId, IReadOnlyList<Guid> selectedNoteIds, DocManager docManager)
            => action();
    }

    public class AiChatBatchEdit : AiBatchEdit {
        public AiChatBatchEdit() : base("AI: Ask the assistant...", AiActions.OpenChat) { }
    }

    public class AiDraftBatchEdit : AiBatchEdit {
        public AiDraftBatchEdit() : base("AI: Draft LRC/SRT...", AiActions.OpenDraft) { }
    }

    public class AiFillBatchEdit : AiBatchEdit {
        public AiFillBatchEdit() : base("AI: Fill lyrics...", AiActions.OpenFill) { }
    }

    public class AiRewriteBatchEdit : AiBatchEdit {
        public AiRewriteBatchEdit() : base("AI: Rewrite lyrics...", AiActions.OpenRewrite) { }
    }

    public class AiSettingsBatchEdit : AiBatchEdit {
        public AiSettingsBatchEdit() : base("AI: Settings...", AiActions.OpenSettings) { }
    }
}
