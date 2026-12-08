// Rate-limits what the editor tells Swift. Pure logic with an injectable clock, so the
// timing rules are unit-tested in Node without a DOM (see test/reporter.test.mjs).

/** Timing of outgoing messages, in milliseconds. */
export const DEFAULT_TIMING = Object.freeze({
  /** Quiet period after the last edit before a `change` is sent. */
  changeDebounceMs: 300,
  /**
   * Upper bound on how stale Swift's copy of the code can get while the candidate types
   * without pausing. Without it a long burst of typing would send nothing at all.
   */
  changeMaxWaitMs: 2000,
  /** Minimum spacing of `activity` messages. */
  activityIntervalMs: 5000,
  /** Minimum spacing of `cursor` messages; the last position is always delivered. */
  cursorIntervalMs: 150,
});

/** The real clock. `performance.now()` is monotonic, unlike `Date.now()`. */
export const systemClock = Object.freeze({
  now: () => performance.now(),
  setTimeout: (fn, ms) => setTimeout(fn, ms),
  clearTimeout: (id) => clearTimeout(id),
});

/**
 * The first and last line of a selection that spans text, or null for a bare cursor. A selection that ends at the very start of
 * a line (whole lines picked with Shift+Down, or dragged to the next line's start) doesn't take that line in.
 * @param {{lineAt: (pos: number) => {number: number, from: number}}} doc
 * @param {{from: number, to: number, empty: boolean}} range
 * @returns {{first: number, last: number} | null}
 */
export function selectedLines(doc, range) {
  if (range.empty) return null;
  const first = doc.lineAt(range.from).number;
  const end = doc.lineAt(range.to);
  const last = end.from === range.to && end.number > first ? end.number - 1 : end.number;
  return { first, last };
}

/**
 * Turns raw editor events into the messages Swift receives:
 *
 * - `activity` immediately on an edit, then at most once per `activityIntervalMs`.
 *   The interviewer's silence policy only needs "typed recently", not every keystroke.
 * - `change` with the full code, debounced, and capped by `changeMaxWaitMs`.
 * - `cursor` throttled (leading and trailing edge) and de-duplicated, with the selection's lines while it spans text.
 * - `run` carries the code it should run, after flushing any pending `change`,
 *   so Swift never runs something other than what is on screen.
 */
export class Reporter {
  #post;
  #snapshot;
  #clock;
  #timing;

  #changeTimer = null;
  #changePendingSince = null;
  #lastActivityAt = -Infinity;

  #cursorTimer = null;
  #cursorSentAt = -Infinity;
  #pendingCursor = null;
  #lastCursor = null;

  /**
   * @param {object} options
   * @param {(message: object) => void} options.post Delivers one message to Swift.
   * @param {() => {code: string, version: number, path?: string}} options.snapshot Reads the current document. `path` is the
   *   file on screen in a project, and absent for a single document, whose messages stay as they were.
   * @param {typeof systemClock} [options.clock]
   * @param {Partial<typeof DEFAULT_TIMING>} [options.timing]
   */
  constructor({ post, snapshot, clock = systemClock, timing = {} }) {
    this.#post = post;
    this.#snapshot = snapshot;
    this.#clock = clock;
    this.#timing = { ...DEFAULT_TIMING, ...timing };
  }

  /** The candidate changed the document (typing, paste, undo, a Vim command...). */
  userEdited() {
    const now = this.#clock.now();
    if (now - this.#lastActivityAt >= this.#timing.activityIntervalMs) {
      this.#lastActivityAt = now;
      this.#post({ type: "activity" });
    }
    this.#scheduleChange(now);
  }

  /** Sends the pending `change` now, if there is one. */
  flushChange() {
    if (this.#changePendingSince === null) return;
    this.#cancelChangeTimer();
    this.#post({ type: "change", ...this.#snapshot() });
  }

  /**
   * Drops a pending `change` without sending it. Used when Swift replaces the whole
   * document: Swift already knows the new text, and an old edit arriving after its
   * own `setCode` would only be noise.
   */
  discardPendingChange() {
    this.#cancelChangeTimer();
  }

  /**
   * The main cursor moved, or its selection changed. Positions are 1-based.
   * @param {number} line
   * @param {number} column
   * @param {string} [path] The file, in a project.
   * @param {{first: number, last: number} | null} [lines] The selection's first and last line, while it spans text
   *   (`selectedLines`): sent as `firstLine` and `lastLine`, so a Codebase room can cite them or ask about them.
   */
  cursorMoved(line, column, path, lines) {
    const cursor = path === undefined ? { line, column } : { line, column, path };
    if (lines) {
      cursor.firstLine = lines.first;
      cursor.lastLine = lines.last;
    }
    this.#pendingCursor = cursor;
    if (this.#cursorTimer !== null) return; // the trailing send will pick up the latest
    const wait = this.#cursorSentAt + this.#timing.cursorIntervalMs - this.#clock.now();
    if (wait <= 0) {
      this.#sendCursor();
    } else {
      this.#cursorTimer = this.#clock.setTimeout(() => {
        this.#cursorTimer = null;
        this.#sendCursor();
      }, wait);
    }
  }

  /**
   * The candidate pasted `text`. In a project it is sent at once with the whole file, in place of the `change` the paste would have
   * made, so Swift can count the paste (a Codebase room's work log) and has the text it made. A single document's messages stay as
   * they were: the paste reaches Swift as its usual `change`.
   * @param {string} text
   */
  pasted(text) {
    const snapshot = this.#snapshot();
    if (snapshot.path === undefined) return;
    this.#cancelChangeTimer();
    this.#post({ type: "paste", text, ...snapshot });
  }

  /** The candidate asked to run their code (Cmd+Enter). */
  runRequested() {
    this.flushChange();
    this.#post({ type: "run", ...this.#snapshot() });
  }

  #scheduleChange(now) {
    if (this.#changePendingSince === null) this.#changePendingSince = now;
    if (this.#changeTimer !== null) this.#clock.clearTimeout(this.#changeTimer);
    const untilMaxWait = this.#changePendingSince + this.#timing.changeMaxWaitMs - now;
    const wait = Math.max(0, Math.min(this.#timing.changeDebounceMs, untilMaxWait));
    this.#changeTimer = this.#clock.setTimeout(() => this.flushChange(), wait);
  }

  #cancelChangeTimer() {
    if (this.#changeTimer !== null) this.#clock.clearTimeout(this.#changeTimer);
    this.#changeTimer = null;
    this.#changePendingSince = null;
  }

  #sendCursor() {
    const cursor = this.#pendingCursor;
    this.#pendingCursor = null;
    if (!cursor) return;
    const last = this.#lastCursor;
    if (
      last &&
      last.line === cursor.line &&
      last.column === cursor.column &&
      last.path === cursor.path &&
      last.firstLine === cursor.firstLine &&
      last.lastLine === cursor.lastLine
    )
      return;
    this.#lastCursor = cursor;
    this.#cursorSentAt = this.#clock.now();
    this.#post({ type: "cursor", ...cursor });
  }
}
