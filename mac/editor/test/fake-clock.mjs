/** A manual clock with the same shape as `systemClock`, for deterministic timing tests. */
export class FakeClock {
  #now = 0;
  #nextId = 1;
  #timers = new Map();

  now() {
    return this.#now;
  }

  setTimeout(fn, ms) {
    const id = this.#nextId++;
    this.#timers.set(id, { at: this.#now + ms, fn });
    return id;
  }

  clearTimeout(id) {
    this.#timers.delete(id);
  }

  /** Moves time forward, firing due timers in order at their own timestamps. */
  advance(ms) {
    const end = this.#now + ms;
    for (;;) {
      let next = null;
      for (const [id, timer] of this.#timers) {
        if (timer.at <= end && (next === null || timer.at < next[1].at)) next = [id, timer];
      }
      if (next === null) break;
      this.#timers.delete(next[0]);
      this.#now = next[1].at;
      next[1].fn();
    }
    this.#now = end;
  }

  get pendingTimers() {
    return this.#timers.size;
  }
}
