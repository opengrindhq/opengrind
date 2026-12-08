import assert from "node:assert/strict";
import { beforeEach, describe, test } from "node:test";

import { EditorSelection, EditorState } from "@codemirror/state";

import { DEFAULT_TIMING, Reporter, selectedLines } from "../src/reporter.js";
import { FakeClock } from "./fake-clock.mjs";

describe("Reporter", () => {
  let clock, sent, doc, reporter;

  beforeEach(() => {
    clock = new FakeClock();
    sent = [];
    doc = { code: "", version: 0 };
    reporter = new Reporter({ post: (m) => sent.push(m), snapshot: () => ({ ...doc }), clock });
  });

  /** Simulates one keystroke: the document changes, then the editor tells the reporter. */
  const type = (text) => {
    doc = { code: doc.code + text, version: doc.version + 1 };
    reporter.userEdited();
  };
  const ofType = (type) => sent.filter((m) => m.type === type);

  test("a paste in a project is sent at once with the whole file, in place of its change", () => {
    doc = { code: "a", version: 1, path: "a.py" };
    reporter.userEdited();
    doc = { code: "a\nb = 2\n", version: 2, path: "a.py" };
    reporter.userEdited();
    reporter.pasted("\nb = 2\n");
    assert.deepEqual(ofType("paste"), [{ type: "paste", text: "\nb = 2\n", code: "a\nb = 2\n", version: 2, path: "a.py" }]);
    clock.advance(DEFAULT_TIMING.changeMaxWaitMs);
    assert.equal(ofType("change").length, 0);
  });

  test("a paste in a single document is its usual change, and no paste message", () => {
    type("a");
    doc = { code: "a\nb = 2\n", version: doc.version + 1 };
    reporter.userEdited();
    reporter.pasted("\nb = 2\n");
    assert.equal(ofType("paste").length, 0);
    clock.advance(DEFAULT_TIMING.changeDebounceMs);
    assert.deepEqual(ofType("change"), [{ type: "change", code: "a\nb = 2\n", version: 2 }]);
  });

  test("the first edit sends activity immediately; change waits for the debounce", () => {
    type("a");
    assert.deepEqual(sent, [{ type: "activity" }]);
    clock.advance(DEFAULT_TIMING.changeDebounceMs - 1);
    assert.equal(ofType("change").length, 0);
    clock.advance(1);
    assert.deepEqual(ofType("change"), [{ type: "change", code: "a", version: 1 }]);
  });

  test("a burst of edits produces one change carrying the latest code", () => {
    for (const ch of "hello") {
      type(ch);
      clock.advance(100);
    }
    clock.advance(DEFAULT_TIMING.changeDebounceMs);
    assert.deepEqual(ofType("change"), [{ type: "change", code: "hello", version: 5 }]);
  });

  test("activity is sent at most once per interval while typing continues", () => {
    // One keystroke every 200 ms for 12 s.
    for (let t = 0; t < 12_000; t += 200) {
      type("x");
      clock.advance(200);
    }
    // Leading edge at 0 s, then on the first keystroke at or after 5 s and 10 s.
    assert.equal(ofType("activity").length, 3);
  });

  test("activity resumes immediately after a quiet spell", () => {
    type("a");
    clock.advance(DEFAULT_TIMING.activityIntervalMs + 1);
    type("b");
    assert.equal(ofType("activity").length, 2);
  });

  test("continuous typing still sends a change by the max wait", () => {
    // Keystrokes every 100 ms never leave a 300 ms gap.
    for (let t = 0; t < 2_500; t += 100) {
      type("x");
      clock.advance(100);
    }
    const changes = ofType("change");
    assert.equal(changes.length, 1, "exactly one forced flush in the first 2.5 s");
    assert.ok(changes[0].version >= 19 && changes[0].version <= 21, `flushed near 2 s, got v${changes[0].version}`);
  });

  test("run flushes the pending change first and carries the code to run", () => {
    type("print(1)");
    reporter.runRequested();
    assert.deepEqual(sent.slice(1), [
      { type: "change", code: "print(1)", version: 1 },
      { type: "run", code: "print(1)", version: 1 },
    ]);
    clock.advance(DEFAULT_TIMING.changeDebounceMs * 2);
    assert.equal(ofType("change").length, 1, "the flushed change is not sent again");
  });

  test("run with nothing pending sends only run", () => {
    reporter.runRequested();
    assert.deepEqual(sent, [{ type: "run", code: "", version: 0 }]);
  });

  test("discarding a pending change sends nothing", () => {
    type("a");
    reporter.discardPendingChange();
    clock.advance(10_000);
    assert.equal(ofType("change").length, 0);
    assert.equal(clock.pendingTimers, 0);
  });

  test("cursor: leading edge, then the latest position after the interval", () => {
    reporter.cursorMoved(1, 1);
    reporter.cursorMoved(1, 2);
    reporter.cursorMoved(1, 3);
    assert.deepEqual(ofType("cursor"), [{ type: "cursor", line: 1, column: 1 }]);
    clock.advance(DEFAULT_TIMING.cursorIntervalMs);
    assert.deepEqual(ofType("cursor").at(-1), { type: "cursor", line: 1, column: 3 });
    assert.equal(ofType("cursor").length, 2);
  });

  test("cursor: an unchanged position is not resent", () => {
    reporter.cursorMoved(4, 2);
    clock.advance(1_000);
    reporter.cursorMoved(4, 2);
    clock.advance(1_000);
    assert.equal(ofType("cursor").length, 1);
  });

  test("cursor: moving away and back within one interval sends nothing new", () => {
    reporter.cursorMoved(2, 1);
    reporter.cursorMoved(3, 1);
    reporter.cursorMoved(2, 1);
    clock.advance(1_000);
    assert.deepEqual(ofType("cursor"), [{ type: "cursor", line: 2, column: 1 }]);
  });

  test("in a project, change, run and cursor carry the file's path", () => {
    doc = { code: "", version: 0, path: "models/spot.py" };
    reporter.userEdited();
    reporter.runRequested();
    reporter.cursorMoved(3, 1, "models/spot.py");
    assert.deepEqual(ofType("change"), [{ type: "change", code: "", version: 0, path: "models/spot.py" }]);
    assert.deepEqual(ofType("run"), [{ type: "run", code: "", version: 0, path: "models/spot.py" }]);
    assert.deepEqual(ofType("cursor"), [{ type: "cursor", line: 3, column: 1, path: "models/spot.py" }]);
  });

  test("cursor: a selection's lines go with it, and a change of selection alone is sent", () => {
    reporter.cursorMoved(43, 5, "zones/zone.py", { first: 40, last: 43 });
    assert.deepEqual(ofType("cursor"), [{ type: "cursor", line: 43, column: 5, path: "zones/zone.py", firstLine: 40, lastLine: 43 }]);
    clock.advance(1_000);
    // The same head with the selection gone: the room must hear it, or it would still offer to cite lines no longer selected.
    reporter.cursorMoved(43, 5, "zones/zone.py", null);
    assert.deepEqual(ofType("cursor").at(-1), { type: "cursor", line: 43, column: 5, path: "zones/zone.py" });
    assert.equal(ofType("cursor").length, 2);
  });

  test("cursor: the same position in another file is sent", () => {
    reporter.cursorMoved(4, 2, "a.py");
    clock.advance(1_000);
    reporter.cursorMoved(4, 2, "b.py");
    assert.equal(ofType("cursor").length, 2);
  });

  test("timing can be overridden", () => {
    reporter = new Reporter({
      post: (m) => sent.push(m),
      snapshot: () => ({ ...doc }),
      clock,
      timing: { changeDebounceMs: 50 },
    });
    type("a");
    clock.advance(50);
    assert.equal(ofType("change").length, 1);
  });
});

describe("selectedLines", () => {
  const doc = EditorState.create({ doc: ["one", "two", "three", "four", ""].join("\n") }).doc;
  const range = (anchor, head) => EditorSelection.range(anchor, head);

  test("a bare cursor has no lines", () => {
    assert.equal(selectedLines(doc, range(5, 5)), null);
  });

  test("a selection gives its first and last line, either way round", () => {
    assert.deepEqual(selectedLines(doc, range(1, 9)), { first: 1, last: 3 });
    assert.deepEqual(selectedLines(doc, range(9, 1)), { first: 1, last: 3 });
    assert.deepEqual(selectedLines(doc, range(4, 6)), { first: 2, last: 2 });
  });

  test("a selection that ends at a line's start leaves that line out", () => {
    // Line 2 whole, its line break too: from its start to line 3's start.
    assert.deepEqual(selectedLines(doc, range(4, 8)), { first: 2, last: 2 });
    // Line 4 whole, to the empty last line's start.
    assert.deepEqual(selectedLines(doc, range(14, 19)), { first: 4, last: 4 });
  });
});
