// The trial call leaves no trace (formats/figure.json engine.trial): two boards take the same tags, replies and erasures, and
// one of them is asked to try random tags before each real one. Their results, reports and every call they make to their
// hosts stay the same, with the fake layout and with the real one. The tags are the conformance set's board sequences.

import assert from "node:assert/strict";
import { existsSync, readFileSync } from "node:fs";
import path from "node:path";
import { describe, test } from "node:test";

import { createBoard } from "../../src/engine/board.js";
import { fakeHost, fakeLayout, fakePlaceMarks } from "./board-fakes.mjs";
import { ROOT } from "./validate.mjs";

const SET = path.join(ROOT, "jobs/verify/conformance");
const FILES = ["board/cases.json", "runs/board.json", "live/board.json"].filter((f) => existsSync(path.join(SET, f)));

/** A small seeded random source, so a failure can be run again. */
function random(seed) {
  let s = seed >>> 0;
  return () => {
    s = (s * 1664525 + 1013904223) >>> 0;
    return s / 2 ** 32;
  };
}

const cases = () => FILES.flatMap((f) => JSON.parse(readFileSync(path.join(SET, f), "utf8")).cases.map((c) => ({ ...c, file: f })));

/** Two boards opened alike on one case's session, each on a host of its own that records every call. */
function twins(parts, c) {
  const open = c.open ?? c.session ?? {};
  const make = () => {
    const gone = new Set();
    const host = fakeHost({ learner: c.learner ?? [], gone });
    const board = createBoard({ ...parts, host });
    board.open({ room: open.room ?? "lesson", facts: open.facts ?? {}, figures: open.figures ?? c.figures ?? [], values: open.values ?? {}, runs: open.runs ?? c.runs ?? [] });
    return { board, host, gone };
  };
  return [make(), make()];
}

const same = (a, b, where) => {
  assert.deepEqual(a.host.calls, b.host.calls, `${where}: host calls`);
  assert.deepEqual(a.board.report(), b.board.report(), `${where}: report`);
};

async function realParts() {
  const { layout } = await import("../../src/engine/layout/index.js");
  const { placeMarks } = await import("../../src/engine/layout/marks.js");
  const { check } = await import("../../src/engine/layout/check.js");
  return { layout, placeMarks, check };
}

async function noTrace(parts, rounds, seed) {
  const next = random(seed);
  let tried = 0;
  for (const c of cases()) {
    const steps = (c.steps ?? []).filter((s) => s.tag || s.reply || s.erase);
    const tags = steps.filter((s) => s.tag).map((s) => s.tag);
    if (!tags.length) continue;
    for (let round = 0; round < rounds; round += 1) {
      const [plain, tryer] = twins(parts, c);
      for (const [i, step] of steps.entries()) {
        const where = `${c.file} ${c.id} round ${round} step ${i}`;
        if (step.erase) {
          plain.gone.add(step.erase);
          tryer.gone.add(step.erase);
        }
        // Before each step: a trial of up to two tags not drawn yet and one more, each any tag of the case.
        const pick = () => tags[Math.floor(next() * tags.length)];
        const pending = Array.from({ length: Math.floor(next() * 3) }, pick);
        tryer.board.trial(pending, pick());
        tried += 1;
        same(plain, tryer, `${where}, after a trial`);
        if (step.reply) assert.deepEqual(tryer.board.reply(step.reply, step.aimed ?? []), plain.board.reply(step.reply, step.aimed ?? []), where);
        else if (step.tag) assert.deepEqual(tryer.board.apply(step.tag, i + 1), plain.board.apply(step.tag, i + 1), where);
        same(plain, tryer, where);
      }
    }
  }
  return tried;
}

describe("trial", () => {
  test("a trial leaves no trace, with the fake layout", async () => {
    const tried = await noTrace({ layout: fakeLayout, placeMarks: fakePlaceMarks(), check: () => [] }, 4, 7);
    assert.ok(tried > 100, `${tried} trials`);
  });

  test("a trial leaves no trace, with the real layout", async () => {
    const tried = await noTrace(await realParts(), 1, 11);
    assert.ok(tried > 50, `${tried} trials`);
  });

  test("a trial answers each tag in order, the new one last, as the cue op would", async () => {
    const c = cases().find((x) => x.steps?.some((s) => s.tag?.cues?.some((cue) => cue.verb === "put")));
    const [plain, tryer] = twins({ layout: fakeLayout, placeMarks: fakePlaceMarks(), check: () => [] }, c);
    const tags = c.steps.filter((s) => s.tag).map((s) => s.tag);
    const tried = tryer.board.trial(tags.slice(0, -1), tags.at(-1));
    const applied = tags.map((t, i) => plain.board.apply(t, i + 1).results);
    assert.deepEqual(tried, applied);
  });

  test("a tag already applied under its seq is not applied again; the answer says what the board had applied", async () => {
    const c = cases().find((x) => x.steps?.filter((s) => s.tag?.cues?.some((cue) => cue.verb === "put")).length >= 1 && x.steps.filter((s) => s.tag).length >= 2);
    const [plain, tryer] = twins({ layout: fakeLayout, placeMarks: fakePlaceMarks(), check: () => [] }, c);
    const tags = c.steps.filter((s) => s.tag).map((s) => s.tag);
    // The first tag reached the page as seq 1 before the trial that still lists it.
    tryer.board.apply(tags[0], 1);
    plain.board.apply(tags[0], 1);
    const tried = tryer.board.trial([tags[0]], tags[1], [1]);
    assert.deepEqual(tried[0], [], "seq 1 is applied: no results");
    assert.deepEqual(tried[1], plain.board.apply(tags[1], 2).results);
    assert.equal(tryer.board.through(), 1);
  });
});
