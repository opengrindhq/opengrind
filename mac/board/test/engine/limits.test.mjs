// Tests of src/engine/limits.js (package P3). For every limit of formats/figure.json that counts a list,
// a fixture holding that list is grown one past the limit for each room, and must be refused there.

import assert from "node:assert/strict";
import { readFileSync, readdirSync } from "node:fs";
import path from "node:path";
import { describe, test } from "node:test";
import { fileURLToPath } from "node:url";

import { figure as RULES } from "../../src/engine/formats.js";
import { limitOf, limitRoom, overLimit } from "../../src/engine/limits.js";

const here = path.dirname(fileURLToPath(import.meta.url));
const DIR = path.join(here, "fixtures/resolved");
const FIGURES = readdirSync(DIR).filter((f) => f.endsWith(".json")).map((f) => [f, JSON.parse(readFileSync(path.join(DIR, f), "utf8")).figure]);

/** The first list a count path reaches in a figure, as [holder, key]. */
function firstList(node, steps) {
  const [head, ...rest] = steps;
  if (!node || typeof node !== "object") return null;
  const key = head.replace(/\[\]$/, "");
  const value = node[key];
  if (!rest.length) return Array.isArray(value) ? [node, key] : null;
  if (head.endsWith("[]")) return Array.isArray(value) && value.length ? firstList(value[0], rest) : null;
  return firstList(value, rest);
}

describe("limits", () => {
  test("a debrief counts as a lesson", () => {
    assert.equal(limitRoom("debrief"), "lesson");
    for (const limit of RULES.limits.list) assert.equal(limitOf(limit.id, "debrief"), limit.lesson);
  });

  test("a list one past a room's count limit is refused with too-many in that room", () => {
    let tried = 0;
    for (const limit of RULES.limits.list.filter((l) => l.count && !l.of && l.for === "maker")) {
      for (const room of ["page", "lesson", "interview"]) {
        const most = limit[room];
        if (most > RULES.limits.general.list) continue;
        for (const [file, figure] of FIGURES) {
          const copy = JSON.parse(JSON.stringify(figure));
          const found = firstList(copy, limit.count.split("."));
          if (!found || !found[0][found[1]].length) continue;
          const [holder, key] = found;
          const item = holder[key][0];
          holder[key] = Array.from({ length: most + 1 }, () => JSON.parse(JSON.stringify(item)));
          const over = overLimit(copy, room);
          assert.ok(over, `${file}: ${limit.id} in ${room}`);
          assert.equal(over.code, "too-many", `${file}: ${limit.id}`);
          assert.equal(over.have, most + 1, `${file}: ${limit.id}`);
          tried += 1;
          break;
        }
      }
    }
    assert.ok(tried > 0);
  });

  test("every fixture is within every room's limits", () => {
    for (const [file, figure] of FIGURES) for (const room of ["page", "lesson", "interview"]) assert.equal(overLimit(figure, room), null, `${file} in ${room}`);
  });
});
