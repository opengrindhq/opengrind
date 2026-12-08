import assert from "node:assert/strict";
import { beforeEach, describe, test } from "node:test";

import { BoardReporter, DEFAULT_TIMING } from "../src/reporter.js";
import { FakeClock } from "./fake-clock.mjs";

/** A stand-in for the board: a scene with a version and an element count, and a camera. */
function harness({ baseline = { version: 0, elementCount: 0 }, pngFor } = {}) {
  const clock = new FakeClock();
  const sent = [];
  const scene = { version: baseline.version, elementCount: baseline.elementCount, candidateElements: 0 };
  let shots = 0;
  let pending = null;
  const camera = { manual: false };
  const reporter = new BoardReporter({
    post: (message) => sent.push({ ...message, at: clock.now() }),
    clock,
    baseline,
    state: () => ({ ...scene }),
    serialize: () => JSON.stringify({ type: "excalidraw", v: scene.version }),
    takeSnapshot: () => {
      shots++;
      const shot = {
        png: pngFor ? pngFor(scene) : `png-${scene.version}`, width: 100, height: 50,
        elementCount: scene.elementCount, candidateElements: scene.candidateElements,
      };
      if (!camera.manual) return Promise.resolve(shot);
      return new Promise((resolve) => (pending = () => resolve(shot)));
    },
  });
  const edit = (count = scene.elementCount) => {
    scene.version++;
    scene.elementCount = count;
    reporter.userEdited();
  };
  return {
    clock, sent, scene, reporter, edit, camera,
    get shots() { return shots; },
    release: () => pending?.(),
    types: () => sent.map((m) => m.type),
    ofType: (type) => sent.filter((m) => m.type === type),
  };
}

/** Lets the snapshot's promise chain run. */
const settle = () => new Promise((resolve) => setImmediate(resolve));

describe("activity", () => {
  test("the first edit at once, then at most one per 5 s", () => {
    const h = harness();
    h.edit(1);
    assert.deepEqual(h.types(), ["activity"]);
    h.clock.advance(4000);
    h.edit();
    assert.equal(h.ofType("activity").length, 1);
    h.clock.advance(1000);
    h.edit();
    assert.equal(h.ofType("activity").length, 2);
    assert.equal(h.ofType("activity")[1].at, 5000);
  });
});

describe("change", () => {
  test("debounced 500 ms after the last edit, with the scene and its element count", () => {
    const h = harness();
    h.edit(1);
    h.clock.advance(400);
    h.edit(2);
    h.clock.advance(400);
    assert.equal(h.ofType("change").length, 0);
    h.clock.advance(100);
    const [change] = h.ofType("change");
    assert.equal(change.at, 900);
    assert.equal(change.elementCount, 2);
    assert.match(change.scene, /"v":2/);
  });

  test("sent at least every 5 s while drawing without a pause", () => {
    const h = harness();
    for (let t = 0; t < 12_000; t += 100) {
      h.edit(1);
      h.clock.advance(100);
    }
    const times = h.ofType("change").map((m) => m.at);
    assert.deepEqual(times, [5000, 10_000]);
  });

  test("timing constants are the documented ones", () => {
    assert.deepEqual({ ...DEFAULT_TIMING }, { changeDebounceMs: 500, changeMaxWaitMs: 5000, activityIntervalMs: 5000, stillMs: 2000 });
  });
});

describe("snapshot", () => {
  test("taken once the board has been still for 2 s", async () => {
    const h = harness();
    h.edit(1);
    h.clock.advance(1500);
    h.edit(2);
    h.clock.advance(1999);
    await settle();
    assert.equal(h.ofType("snapshot").length, 0);
    h.clock.advance(1);
    await settle();
    const [shot] = h.ofType("snapshot");
    assert.equal(shot.at, 3500);
    assert.deepEqual([shot.png, shot.width, shot.height, shot.elementCount], ["png-2", 100, 50, 2]);
  });

  test("the picture says how many of the marks are the candidate's, so none can be credited to them by mistake", async () => {
    const h = harness();
    h.scene.candidateElements = 0;
    h.edit(3);
    h.clock.advance(DEFAULT_TIMING.stillMs);
    await settle();
    assert.equal(h.ofType("snapshot")[0].candidateElements, 0);
    h.scene.candidateElements = 2;
    h.edit(5);
    h.clock.advance(DEFAULT_TIMING.stillMs);
    await settle();
    assert.equal(h.ofType("snapshot")[1].candidateElements, 2);
  });

  test("the scene's change is flushed just before its picture", async () => {
    const h = harness();
    h.edit(1);
    h.clock.advance(2000);
    await settle();
    assert.deepEqual(h.types(), ["activity", "change", "snapshot"]);
    // The flushed change is not sent again by its own timer.
    h.clock.advance(5000);
    assert.equal(h.ofType("change").length, 1);
  });

  test("only if the board changed since the last picture", async () => {
    const h = harness();
    h.edit(1);
    h.clock.advance(2000);
    await settle();
    h.reporter.pointerDown();
    h.reporter.pointerUp(); // a click that changed nothing
    h.clock.advance(5000);
    await settle();
    assert.equal(h.ofType("snapshot").length, 1);
    assert.equal(h.shots, 1, "no picture is even taken for an unchanged scene");
  });

  test("a picture identical to the last isn't sent (a move undone)", async () => {
    const h = harness({ pngFor: () => "same" });
    h.edit(1);
    h.clock.advance(2000);
    await settle();
    h.edit(1);
    h.clock.advance(2000);
    await settle();
    assert.equal(h.shots, 2);
    assert.equal(h.ofType("snapshot").length, 1);
  });

  test("never while a pointer is down, however long the pause", async () => {
    const h = harness();
    h.reporter.pointerDown();
    h.edit(1);
    h.clock.advance(10_000);
    await settle();
    assert.equal(h.ofType("snapshot").length, 0);
    h.reporter.pointerUp();
    h.clock.advance(1999);
    await settle();
    assert.equal(h.ofType("snapshot").length, 0);
    h.clock.advance(1);
    await settle();
    assert.equal(h.ofType("snapshot").length, 1);
  });

  test("a pointer going down cancels a picture about to be taken", async () => {
    const h = harness();
    h.edit(1);
    h.clock.advance(1500);
    h.reporter.pointerDown();
    h.clock.advance(3000);
    await settle();
    assert.equal(h.ofType("snapshot").length, 0);
  });

  test("an emptied board is pictured once, with no elements", async () => {
    const h = harness();
    h.edit(1);
    h.clock.advance(2000);
    await settle();
    h.edit(0);
    h.clock.advance(2000);
    await settle();
    const shots = h.ofType("snapshot");
    assert.equal(shots.length, 2);
    assert.equal(shots[1].elementCount, 0);
    // Drawing and erasing something on an empty board says nothing: it was empty, it is empty.
    h.edit(1);
    h.edit(0);
    h.clock.advance(2000);
    await settle();
    assert.equal(h.ofType("snapshot").length, 2);
  });

  test("an empty board that was never drawn on is never pictured", async () => {
    const h = harness();
    h.edit(1);
    h.edit(0);
    h.clock.advance(5000);
    await settle();
    assert.equal(h.ofType("snapshot").length, 0);
    assert.equal(h.shots, 0);
  });

  test("an edit while a picture is being taken gets its own picture", async () => {
    const h = harness();
    h.camera.manual = true;
    h.edit(1);
    h.clock.advance(2000);
    assert.ok(h.reporter.isSnapshotting);
    h.edit(2);
    h.clock.advance(2000); // the next still fires while the first picture is still being made
    h.camera.manual = false;
    h.release();
    await settle();
    await settle();
    const shots = h.ofType("snapshot");
    assert.equal(shots.length, 2);
    assert.equal(shots[1].elementCount, 2);
  });

  test("a failed picture is reported and retried after the next edit", async () => {
    const clock = new FakeClock();
    const sent = [];
    let fail = true;
    let version = 0;
    const reporter = new BoardReporter({
      post: (m) => sent.push(m),
      clock,
      state: () => ({ version, elementCount: 1 }),
      serialize: () => "{}",
      takeSnapshot: () => (fail ? Promise.reject(new Error("no canvas")) : Promise.resolve({ png: "p", width: 1, height: 1, elementCount: 1 })),
    });
    version = 1;
    reporter.userEdited();
    clock.advance(2000);
    await settle();
    assert.match(sent.find((m) => m.type === "error").message, /snapshot failed: no canvas/);
    fail = false;
    version = 2;
    reporter.userEdited();
    clock.advance(2000);
    await settle();
    assert.equal(sent.filter((m) => m.type === "snapshot").length, 1);
  });
});

describe("sceneLoaded", () => {
  test("sends nothing, cancels what was pending and becomes the baseline", async () => {
    const h = harness();
    h.edit(1);
    h.sent.length = 0;
    h.scene.version = 50;
    h.scene.elementCount = 24;
    h.reporter.sceneLoaded({ version: 50, elementCount: 24 });
    h.clock.advance(10_000);
    await settle();
    assert.deepEqual(h.sent, []);
    // Clearing a loaded board is news: the models never saw it, but it wasn't empty.
    h.edit(0);
    h.clock.advance(2000);
    await settle();
    assert.equal(h.ofType("snapshot")[0].elementCount, 0);
  });

  test("a starting scene is the baseline too", async () => {
    const h = harness({ baseline: { version: 30, elementCount: 5 } });
    h.reporter.pointerUp();
    h.clock.advance(5000);
    await settle();
    assert.equal(h.ofType("snapshot").length, 0);
  });
});

describe("the interviewer's drawing", () => {
  const interviewerDraws = (h, count) => {
    h.scene.version++;
    h.scene.elementCount = count;
    h.reporter.interviewerDrew();
  };

  test("pictured like any change, but not the candidate's: no activity, byCandidate false", async () => {
    const h = harness();
    interviewerDraws(h, 4);
    h.clock.advance(2000);
    await settle();
    assert.deepEqual(h.types(), ["change", "snapshot"]);
    assert.equal(h.ofType("snapshot")[0].byCandidate, false);
  });

  test("a picture with the candidate's edit in it is theirs", async () => {
    const h = harness();
    h.edit(1);
    h.clock.advance(2000);
    await settle();
    assert.equal(h.ofType("snapshot")[0].byCandidate, true);
    interviewerDraws(h, 5);
    h.clock.advance(500);
    h.edit(6);
    h.clock.advance(2000);
    await settle();
    assert.equal(h.ofType("snapshot")[1].byCandidate, true);
    interviewerDraws(h, 9);
    h.clock.advance(2000);
    await settle();
    assert.equal(h.ofType("snapshot")[2].byCandidate, false, "reset after each picture");
  });
});
