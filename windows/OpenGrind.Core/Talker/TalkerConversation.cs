namespace OpenGrind.Core;

/// The talker's message history: append-only, alternating user and assistant turns, with
/// one turn-scoped system message before each interviewer reply.
///
/// Rules it keeps:
/// - Nothing already sent is ever rewritten, so the prompt cache keeps matching. The
///   interviewer's line is appended only once it is known what the candidate actually heard
///   (barge-in truncation happens before the append, not after).
/// - Candidate speech and bracketed events go in user turns; consecutive user content is
///   merged into one user message as separate text blocks.
/// - Each request ends with a user message (cache breakpoint on its last block) followed by
///   the turn-scoped system message with the live state. A system message is never first
///   and is always last or followed by an assistant message.
/// - A turn-scoped system message is kept in history only if an interviewer reply follows
///   it. After `[WAIT]` it is dropped: it was going to be cleared anyway, it sits after the
///   cache breakpoint, and keeping it would leave a system message followed by a user one.
/// - A turn may keep a shorter form of its state in history (`historyState`): a Codebase round's
///   state carries the whole project, and kept whole it grew every later prompt by its size.
/// - The whiteboard travels as an attachment: only the newest one waits, it goes at the end
///   of the next user turn, and it stays waiting until a request carrying it is committed.
///   Pictures already in history stay there.
public sealed record TalkerConversation
{
    public List<ChatMessage> Messages { get; private set; } = [];
    /// Content for the next user turn that no committed request has consumed yet.
    public List<string> Pending { get; private set; } = [];
    /// What the next user turn ends with, until a request carrying it is committed.
    public AttachmentType? Attachment { get; private set; }

    /// Content that only matters in its newest form (the whiteboard as it is now): a newer one
    /// replaces it rather than following it.
    public sealed record AttachmentType
    {
        /// The caller's tag, to tell one attachment from the next (the board's revision).
        public int Id { get; set; }
        public List<ContentBlock> Content { get; set; }

        public AttachmentType(int id, List<ContentBlock> content)
        {
            Id = id; Content = content;
        }
    }

    /// What a talker request was built from, so the engine can commit or abandon it later.
    public sealed record PreparedTurn
    {
        /// The request messages: history + this turn's user content + the state message.
        public List<ChatMessage> Messages { get; }
        /// The user content this turn adds, exactly as sent.
        public List<ContentBlock> UserContent { get; }
        public ChatMessage StateMessage { get; }
        /// What history keeps of the state once the turn is committed: the state itself unless a shorter form was given.
        public ChatMessage HistoryMessage { get; }
        internal int ConsumedPending { get; }
        internal string? Extra { get; }
        internal int? AttachmentID { get; }

        internal PreparedTurn(
            List<ChatMessage> messages, List<ContentBlock> userContent, ChatMessage stateMessage, ChatMessage historyMessage,
            int consumedPending, string? extra, int? attachmentID)
        {
            Messages = messages; UserContent = userContent; StateMessage = stateMessage; HistoryMessage = historyMessage;
            ConsumedPending = consumedPending; Extra = extra; AttachmentID = attachmentID;
        }
    }

    /// Placeholder user content when a turn has nothing new (keeps the placement rules).
    public const string NoNewInput = "[no new input]";

    public TalkerConversation() { }

    /// Adds candidate speech or an event (`[ran the tests: 5/7 passed]`) to the next user turn.
    public void Add(string text)
    {
        var t = text.Trimmed;
        if (t.Length > 0) Pending.Add(t);
    }

    /// Takes back the last pending `text` no request has consumed: a take-over's `[cuts in]`
    /// once the sound that cut the line turned out not to be speech. Only with no request in
    /// flight: a prepared turn counts the pending items it consumed.
    public void Withdraw(string text)
    {
        var i = Pending.LastIndexOf(text.Trimmed);
        if (i >= 0) Pending.RemoveAt(i);
    }

    /// Sets what the next user turn ends with, replacing an attachment no committed request
    /// has carried yet; null drops it.
    public void Attach(AttachmentType? attachment)
    {
        Attachment = attachment;
    }

    /// Whether history holds a picture (a committed turn carried one).
    public bool HasImages => Messages.Any(m => m.Content.Any(c => c is ContentBlock.Image));

    /// Builds the messages for a talker request without changing the history.
    /// `extra` is the candidate turn being answered, which only becomes history on commit.
    /// `historyState` is what history keeps of the state if the turn is committed; null keeps the state whole.
    public PreparedTurn Prepare(string state, string? historyState = null, string? extra = null)
    {
        var texts = new List<string>(Pending);
        if (extra is not null && extra.Trimmed.Length > 0) texts.Add(extra.Trimmed);
        var blocks = texts.Select(t => (ContentBlock)new ContentBlock.Text(t)).Concat(Attachment?.Content ?? []).ToList();
        if (blocks.Count == 0 && (Messages.Count == 0 || Messages[^1].Role != ChatMessage.RoleType.User)) blocks = [new ContentBlock.Text(NoNewInput)];

        var request = new List<ChatMessage>(Messages);
        AppendUserContent(blocks, request);
        var i = request.FindLastIndex(m => m.Role == ChatMessage.RoleType.User);
        if (i >= 0) request[i] = request[i] with { CacheBreakpoint = true };
        var stateMessage = ChatMessage.System(state, turnScoped: true);
        request.Add(stateMessage);
        return new PreparedTurn(
            request, blocks, stateMessage, historyState is null ? stateMessage : ChatMessage.System(historyState, turnScoped: true),
            Pending.Count, extra is not null && extra.Trimmed.Length > 0 ? extra.Trimmed : null, Attachment?.Id);
    }

    /// Makes a prepared turn history. `interviewerSaid` is what the candidate heard; null or
    /// empty for `[WAIT]` or a line cut off before any word was heard.
    public void Commit(PreparedTurn turn, string? interviewerSaid)
    {
        Pending.RemoveRange(0, Math.Min(turn.ConsumedPending, Pending.Count));
        // A newer attachment that arrived after this turn was prepared still waits.
        if (turn.AttachmentID is { } id && Attachment?.Id == id) Attachment = null;
        AppendUserContent(turn.UserContent, Messages);
        if (interviewerSaid?.Trimmed is { Length: > 0 } said)
        {
            Messages.Add(turn.HistoryMessage);
            Messages.Add(ChatMessage.Assistant(said));
        }
    }

    /// Abandons a prepared turn that was never answered, keeping its candidate text for the
    /// next turn (in order, ahead of anything that arrived since).
    public void Restore(PreparedTurn turn)
    {
        if (turn.Extra is not { } extra) return;
        Pending.Insert(Math.Min(turn.ConsumedPending, Pending.Count), extra);
    }

    /// A message is replaced, never changed in place: a request built earlier still holds the old one.
    private static void AppendUserContent(List<ContentBlock> content, List<ChatMessage> messages)
    {
        if (content.Count == 0) return;
        if (messages.Count > 0 && messages[^1].Role == ChatMessage.RoleType.User)
        {
            messages[^1] = messages[^1] with { Content = [.. messages[^1].Content, .. content] };
        }
        else
        {
            messages.Add(new ChatMessage(ChatMessage.RoleType.User, [.. content]));
        }
    }
}
