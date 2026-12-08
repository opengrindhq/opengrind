// The timing of a figure coming in piece by piece (reveal.js), and the laser's path (laser.js).
import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { LASER, entryOf, isLong, laserAt, laserPlan, loopOf } from "../src/laser.js";
import { REVEAL, glideAt, penAt, revealAt, revealTimeline } from "../src/reveal.js";

describe("drawn, not pasted", () => {
  test("within 1.5 s, 60 to 90 ms an element for a small drawing, faster for a big one", () => {
    for (const count of [1, 5, 12, 40, 160]) {
      const t = revealTimeline(count);
      assert.ok(t.end <= REVEAL.total + 1, `${count}: ${t.end}`);
      if (count <= 12) assert.ok(t.step >= 60 && t.step <= 90, `${count}: ${t.step}`);
      assert.equal(revealAt(t, count - 1, t.end), 1, "all in at the end");
      assert.equal(revealAt(t, 0, -1), 0);
    }
    const moving = revealTimeline(3, { moving: true });
    assert.ok(moving.start > 0 && glideAt(moving, REVEAL.glide) === 1 && glideAt(moving, 0) === 0);
  });

  test("the pen-tip dot reaches each element as it appears, then fades", () => {
    const points = [{ x: 0, y: 0 }, { x: 100, y: 0 }, { x: 100, y: 50 }];
    const t = revealTimeline(points.length);
    assert.deepEqual(penAt(points, t, t.start + t.step), { x: 100, y: 0, alpha: 1 });
    const midway = penAt(points, t, t.start + t.step / 2);
    assert.ok(midway.x > 0 && midway.x < 100);
    assert.equal(penAt(points, t, t.end + REVEAL.penFade + 1), null);
    assert.equal(penAt([], t, 0), null);
  });
});

describe("the laser's path", () => {
  const box = { x: 100, y: 100, width: 60, height: 40 };
  const row = { x: 100, y: 300, width: 300, height: 30 };

  test("one target: there in 0.3 s, round it once, gone 1.5 to 2 s after it started", () => {
    const plan = laserPlan(null, [box]);
    assert.ok(plan.end >= 1500 && plan.end <= 2000, `${plan.end}`);
    const start = laserAt(plan, 0);
    assert.ok(Math.abs(start.x - (box.x - LASER.firstFrom)) < 0.01, "from a little left of it");
    const arrived = laserAt(plan, LASER.travel);
    assert.deepEqual({ x: arrived.x, y: arrived.y }, entryOf(box));
    // Round the loop: always well inside the target, back where it began, and at rest there.
    const loop = loopOf(box);
    assert.ok(loop.rx < box.width / 2 && loop.ry < box.height / 2, "just inside the target");
    const well = (p, r) => p.x >= r.x + 3 - 1e-9 && p.x <= r.x + r.width - 3 + 1e-9 && p.y >= r.y + 3 - 1e-9 && p.y <= r.y + r.height - 3 + 1e-9;
    for (let t = LASER.travel; t <= plan.end; t += 30) assert.ok(well(laserAt(plan, t), box), `outside at ${t}`);
    const back = laserAt(plan, LASER.travel + LASER.loop);
    assert.ok(Math.hypot(back.x - arrived.x, back.y - arrived.y) < 0.5);
    assert.equal(laserAt(plan, plan.end).done, true);
    assert.equal(laserAt(plan, plan.end).alpha, 0);
    assert.equal(laserAt(plan, LASER.travel + LASER.loop + 10).alpha, 1, "lingers");
  });

  test("a long thin target is swept under, not looped", () => {
    assert.ok(isLong(row) && !isLong(box));
    const plan = laserPlan(null, [row]);
    assert.ok(plan.legs.some((l) => l.kind === "sweep") && !plan.legs.some((l) => l.kind === "loop"));
    const start = laserAt(plan, LASER.travel);
    const end = laserAt(plan, LASER.travel + LASER.sweep);
    assert.ok(end.x > start.x && end.x < row.x + row.width && end.y > row.y + row.height / 2 && end.y < row.y + row.height, "along its lower part, left to right, inside it");
    assert.deepEqual(laserAt(plan, plan.end - 1).y, end.y, "and it rests there");
  });

  test("several targets in order, one loop each; a new visit leaves from where the dot is", () => {
    const other = { x: 400, y: 120, width: 40, height: 40 };
    const plan = laserPlan(null, [box, other]);
    assert.deepEqual(plan.legs.map((l) => l.kind), ["travel", "loop", "travel", "loop", "linger", "fade"]);
    const from = { x: 10, y: 10 };
    const again = laserPlan(from, [other]);
    assert.deepEqual(laserAt(again, 0).x, from.x);
    // The way there bows, rather than a ruler's line.
    const mid = laserAt(again, LASER.travel / 2);
    const entry = entryOf(other);
    const onLine = from.y + ((entry.y - from.y) * (mid.x - from.x)) / (entry.x - from.x);
    assert.ok(Math.abs(mid.y - onLine) > 3, "a gentle curve");
  });
});
