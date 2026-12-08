// Decides when the board tells Swift something. Pure logic with an injectable clock, so the
// timing rules are unit-tested in Node without a DOM or Excalidraw (test/reporter.test.mjs).
// The rules and their reasons are in docs/mac/modules/board.md § Messages to Swift.

/** Timing of outgoing messages, in milliseconds. */
export const DEFAULT_TIMING = Object.freeze({
  /** Quiet period after the last edit before a `change` (the scene JSON) is sent. */
  changeDebounceMs: 500,
  /** Upper bound on how stale Swift's copy of the scene gets while the candidate keeps drawing. */
  changeMaxWaitMs: 5000,
  /** Minimum spacing of `activity` messages. */
  activityIntervalMs: 5000,
  /** How long the board must be still before a picture is taken. */
  stillMs: 2000,
});

/** The real clock. `performance.now()` is monotonic, unlike `Date.now()`. */
export const systemClock = Object.freeze({
  now: () => performance.now(),
  setTimeout: (fn, ms) => setTimeout(fn, ms),
  clearTimeout: (id) => clearTimeout(id),
});

/**
 * Turns the candidate's drawing into the messages Swift receives:
 *
 * - `activity` at the first edit, then at most once per `activityIntervalMs`.
 * - `change` with the scene JSON, debounced and capped by `changeMaxWaitMs`.
 * - `snapshot` (a PNG of the drawing) once the board has been still for `stillMs`, never while
 *   a stroke is in progress, and only if it changed since the last picture. An empty board is
 *   pictured only when the last picture wasn't empty, so the models learn it was cleared.
 *
 * Edits made by Swift (`sceneLoaded`) send nothing and become the new baseline.
 */
export class BoardReporter {
  #post;
  #state;
  #serialize;
  #takeSnapshot;
  #clock;
  #timing;

  #lastActivityAt = -Infinity;
  #changeTimer = null;
  #changePendingSince = null;

  #stillTimer = null;
  #pointerDown = false;
  #inFlight = false;
  #again = false;
  /** What the last picture showed: the scene version, its element count and the PNG. */
  #pictured;
  /** The candidate changed the board since the last picture (not only the interviewer). */
  #candidateEdited = false;

  /**
   * @param {object} options
   * @param {(message: object) => void} options.post Delivers one message to Swift.
   * @param {() => {version: number, elementCount: number}} options.state The scene now (cheap).
   * @param {() => string} options.serialize The scene as `.excalidraw` JSON.
   * @param {() => Promise<{png: string, width: number, height: number, elementCount: number, candidateElements: number}>} options.takeSnapshot
   * @param {{version: number, elementCount: number}} [options.baseline] The scene the page started with.
   * @param {typeof systemClock} [options.clock]
   * @param {Partial<typeof DEFAULT_TIMING>} [options.timing]
   */
  constructor({ post, state, serialize, takeSnapshot, baseline = { version: 0, elementCount: 0 }, clock = systemClock, timing = {} }) {
    this.#post = post;
    this.#state = state;
    this.#serialize = serialize;
    this.#takeSnapshot = takeSnapshot;
    this.#clock = clock;
    this.#timing = { ...DEFAULT_TIMING, ...timing };
    this.#pictured = { version: baseline.version, elementCount: baseline.elementCount, png: null };
  }

  /** The candidate changed the drawing (a stroke, a move, a delete, undo...). */
  userEdited() {
    const now = this.#clock.now();
    this.#candidateEdited = true;
    if (now - this.#lastActivityAt >= this.#timing.activityIntervalMs) {
      this.#lastActivityAt = now;
      this.#post({ type: "activity" });
    }
    this.#scheduleChange(now);
    this.#scheduleStill();
  }

  /**
   * The interviewer drew (`draw`). The models get a picture as for any change, so they see the
   * board as the candidate does, but it isn't the candidate working: no `activity`, and the
   * picture's `byCandidate` is false unless the candidate also changed something since the last.
   */
  interviewerDrew() {
    this.#scheduleChange(this.#clock.now());
    this.#scheduleStill();
  }

  /** True while a pointer is down on the board. */
  get isPointerDown() {
    return this.#pointerDown;
  }

  /** A pointer went down on the board: a stroke or drag may be starting. No picture until it ends. */
  pointerDown() {
    this.#pointerDown = true;
    this.#cancelStill();
  }

  /** The pointer was released: the board may be still from now on. */
  pointerUp() {
    this.#pointerDown = false;
    this.#scheduleStill();
  }

  /**
   * Swift replaced the scene (`load`). Nothing is sent for it: Swift knows what it loaded, and
   * the loaded drawing is the baseline the next picture is compared with.
   */
  sceneLoaded({ version, elementCount }) {
    this.#cancelChangeTimer();
    this.#cancelStill();
    this.#pictured = { version, elementCount, png: null };
  }

  /** Sends the pending `change` now, if there is one. */
  flushChange() {
    if (this.#changePendingSince === null) return;
    this.#cancelChangeTimer();
    const { elementCount } = this.#state();
    this.#post({ type: "change", scene: this.#serialize(), elementCount });
  }

  /** True while a picture is being taken; for tests. */
  get isSnapshotting() {
    return this.#inFlight;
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

  #scheduleStill() {
    this.#cancelStill();
    if (this.#pointerDown) return;
    this.#stillTimer = this.#clock.setTimeout(() => {
      this.#stillTimer = null;
      void this.#still();
    }, this.#timing.stillMs);
  }

  #cancelStill() {
    if (this.#stillTimer !== null) this.#clock.clearTimeout(this.#stillTimer);
    this.#stillTimer = null;
  }

  async #still() {
    if (this.#pointerDown) return;
    if (this.#inFlight) {
      // Picked up when the picture being taken is done.
      this.#again = true;
      return;
    }
    const { version, elementCount } = this.#state();
    if (version === this.#pictured.version) return;
    if (elementCount === 0 && this.#pictured.elementCount === 0) {
      this.#pictured = { version, elementCount, png: null };
      return;
    }
    // Swift's copy of the scene matches the picture that follows.
    this.flushChange();
    this.#inFlight = true;
    try {
      const shot = await this.#takeSnapshot();
      // A picture identical to the last (a move undone, a stroke erased and redrawn the same)
      // tells the models nothing new.
      if (shot.png !== this.#pictured.png) {
        this.#post({
          type: "snapshot",
          png: shot.png,
          width: shot.width,
          height: shot.height,
          elementCount: shot.elementCount,
          candidateElements: shot.candidateElements,
          byCandidate: this.#candidateEdited,
        });
        this.#candidateEdited = false;
      }
      this.#pictured = { version, elementCount: shot.elementCount, png: shot.png };
    } catch (error) {
      this.#post({ type: "error", message: `snapshot failed: ${error?.message ?? error}`, source: "snapshot", line: 0 });
    } finally {
      this.#inFlight = false;
      if (this.#again) {
        this.#again = false;
        void this.#still();
      }
    }
  }
}
