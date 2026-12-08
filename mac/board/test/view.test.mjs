// Tests of src/view.js: where the teacher's figures go, and where the view goes after a cue.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import STYLE from "../src/engine/layout/style.json" with { type: "json" };
import { FIRST_GAP, GAP, MARGIN, NOTE_GAP, READABLE, freeArea, freeAreas, placeAgainst, placeFirst, placeNext, planShow } from "../src/view.js";

// The board in the app: 900 × 640, the tool bar's island and the menu button over the top, the zoom and undo buttons at
// the bottom left over the app's dock (measured on the page).
const CHROME = { top: [[223, 16, 678, 58], [16, 16, 52, 52]], bottom: [[16, 504, 230, 540]], inset: 84 };
const at = (zoom = 1, scrollX = 0, scrollY = 0) => ({ width: 900, height: 640, zoom, scrollX, scrollY });
const FREE = freeArea(at(), CHROME);

const onScreen = (box, v) => [(box[0] + v.scrollX) * v.zoom, (box[1] + v.scrollY) * v.zoom, (box[2] + v.scrollX) * v.zoom, (box[3] + v.scrollY) * v.zoom];
const inside = (a, b) => a[0] >= b[0] - 0.01 && a[1] >= b[1] - 0.01 && a[2] <= b[2] + 0.01 && a[3] <= b[3] + 0.01;
const seen = (s, v) => s[0] < v.width && s[2] > 0 && s[1] < v.height && s[3] > 0;
/** Wholly in the free area, or wholly out of the view. */
const whole = (box, v) => {
  const s = onScreen(box, v);
  return inside(s, FREE) || !seen(s, v);
};
const after = (view, plan) => (plan ? { ...view, ...plan } : view);

describe("the free area", () => {
  test("is the view below the tool bar and above the zoom buttons, a margin in", () => {
    assert.deepEqual(FREE, [MARGIN, 58 + MARGIN, 900 - MARGIN, 504 - MARGIN]);
  });
  test("is above the app's inset when no zoom buttons are drawn", () => {
    assert.equal(freeArea(at(), { top: [], bottom: [], inset: 84 })[3], 640 - 84 - MARGIN);
  });
  test("ends at a lesson's notes column, and so does every free rectangle", () => {
    const chrome = { ...CHROME, right: 216 };
    assert.equal(freeArea(at(), chrome)[2], 900 - 216 - MARGIN);
    assert.ok(freeAreas(at(), chrome).every((r) => r[2] <= 900 - 216 - MARGIN));
  });
});

describe("the controls are boxes", () => {
  const FREES = freeAreas(at(), CHROME);
  const controls = [...CHROME.top, ...CHROME.bottom];
  const under = (s) => controls.some((c) => s[0] < c[2] && s[2] > c[0] && s[1] < c[3] && s[3] > c[1]);

  test("the band first, then the largest rectangles clear of every control by the margin", () => {
    assert.deepEqual(FREES[0], FREE);
    assert.deepEqual(FREES[1], [230 + MARGIN, 58 + MARGIN, 900 - MARGIN, 640 - 84 - MARGIN], "beside the zoom buttons, under the tool bar");
    for (const f of FREES) for (const c of controls) assert.ok(!(f[0] < c[2] + MARGIN && f[2] > c[0] - MARGIN && f[1] < c[3] + MARGIN && f[3] > c[1] - MARGIN), JSON.stringify({ f, c }));
    assert.deepEqual(freeAreas(at(), { top: [[0, 0, 0, 60]], bottom: [], inset: 90 }), [freeArea(at(), { top: [[0, 0, 0, 60]], bottom: [], inset: 90 })], "before the chrome is laid out");
  });

  test("a column too tall for the band goes whole beside the zoom buttons, under nothing, on every step", () => {
    // A run's column at 14 px words: 452 px tall at the floor, the band 430.
    const column = [600, 0, 900, 452 / (READABLE / 14)];
    const z = READABLE / 14;
    for (const fresh of [true, false]) {
      const view = at(z, -600 + 400 / z, 0);
      const got = after(view, planShow({ view, free: FREE, frees: FREES, whole: column, smallest: 14, fresh, top: !fresh, controls }));
      const s = onScreen(column, got);
      assert.ok(inside(s, FREES[1]), JSON.stringify({ fresh, s }));
      assert.ok(!under(s));
      assert.ok(Math.abs(got.zoom - z) < 1e-6 || got.zoom > z);
      // A step after it keeps the view.
      assert.equal(planShow({ view: got, free: FREE, frees: FREES, whole: column, part: [600, 300, 900, 400], smallest: 14, top: true, controls }), null);
    }
  });

  test("what fits the band is shown as before", () => {
    for (const box of [[100, 100, 400, 300], [1200, 900, 1500, 1200]]) {
      const view = at();
      assert.deepEqual(planShow({ view, free: FREE, frees: FREES, whole: box, smallest: 16 }), planShow({ view, free: FREE, whole: box, smallest: 16 }));
    }
  });

  test("what fits no free rectangle whole keeps the band's rule", () => {
    const tall = [0, 0, 300, 2000];
    const view = at();
    assert.deepEqual(planShow({ view, free: FREE, frees: FREES, whole: tall, smallest: 14, fresh: true }), planShow({ view, free: FREE, whole: tall, smallest: 14, fresh: true }));
  });
});

describe("after a cue", () => {
  test("a figure the view holds, with nothing cut, leaves the view as it is", () => {
    assert.equal(planShow({ view: at(), free: FREE, whole: [100, 100, 400, 300], smallest: 16 }), null);
  });

  test("a figure under the zoom buttons is brought whole into the free area", () => {
    const view = at();
    const box = [40, 380, 400, 560];
    const got = after(view, planShow({ view, free: FREE, whole: box, smallest: 16 }));
    assert.equal(got.zoom, 1);
    assert.ok(inside(onScreen(box, got), FREE), JSON.stringify(got));
  });

  test("a view that moves lands on whole pixels of the screen, so a 1x screen draws each line once", () => {
    for (const [box, zoom] of [[[40.25, 380.5, 400.5, 560.25], 1], [[33.3, 17.7, 1200.1, 300.9], 1], [[0, 0, 300, 2400.5], 1]]) {
      const view = at(zoom, 0.5, -0.5);
      const plan = planShow({ view, free: FREE, whole: box, smallest: 14, fresh: true });
      assert.ok(plan, JSON.stringify(box));
      for (const v of [plan.scrollX * plan.zoom, plan.scrollY * plan.zoom]) assert.ok(Math.abs(v - Math.round(v)) < 1e-6, `${JSON.stringify(plan)}`);
    }
  });

  test("a figure too big for the view leaves no words under the tool bar, the menu button or the zoom buttons when it can", () => {
    // A column of classes, each a name and eight lines, 90 px apart: taller than the view at its floor.
    const words = [];
    for (let c = 0; c < 8; c++) {
      const top = 40 + c * (9 * 18 + 90);
      for (let i = 0; i < 9; i++) words.push([20, top + i * 18, 230, top + i * 18 + 16]);
    }
    const whole = [0, 0, 260, words.at(-1)[3] + 20];
    const controls = [...CHROME.top, ...CHROME.bottom];
    const covered = (v) => words.filter((w) => {
      const s = onScreen(w, v);
      return controls.some((c) => s[0] < c[2] && s[2] > c[0] && s[1] < c[3] && s[3] > c[1]);
    }).length;
    for (const [part, fresh] of [[whole, true], [words[30], false], [words[44], false]]) {
      const view = at(0.7, 0, 0);
      const got = after(view, planShow({ view, free: FREE, whole, part, smallest: 14, fresh, words, controls }));
      assert.equal(covered(got), 0, JSON.stringify({ part, got }));
      if (!fresh) assert.ok(inside(onScreen(part, got), FREE));
    }
  });

  test("another figure's note leaves the view with its figure, so it never stands by the shown one", () => {
    // A table, its note right of it, and a new figure placed past the note.
    const table = [0, 0, 600, 900];
    const note = [616, 0, 866, 70];
    const fresh = [1002, 0, 1242, 236];
    const view = at(0.7, 0, 0);
    const got = after(view, planShow({ view, free: FREE, whole: fresh, others: [table, note], smallest: 16, fresh: true, notes: [[note, table]] }));
    assert.ok(inside(onScreen(fresh, got), FREE));
    assert.ok(!seen(onScreen(note, got), got), JSON.stringify(onScreen(note, got)));
  });

  test("a figure under the tool bar is brought whole into the free area", () => {
    const view = at();
    const box = [300, 20, 600, 200];
    const got = after(view, planShow({ view, free: FREE, whole: box, smallest: 16 }));
    assert.ok(inside(onScreen(box, got), FREE), JSON.stringify(got));
  });

  test("a figure too big at zoom 1 is zoomed out to fit, never below the readable floor", () => {
    const view = at();
    const box = [0, 0, 1000, 500];
    const got = after(view, planShow({ view, free: FREE, whole: box, smallest: 14 }));
    assert.ok(got.zoom < 1 && got.zoom >= READABLE / 14 - 1e-9, `${got.zoom}`);
    assert.ok(inside(onScreen(box, got), FREE));
  });

  test("a zoom the figure fits at is kept, if it is readable", () => {
    const view = at(0.8, 0, 0);
    const box = [2000, 0, 2400, 300];
    const got = after(view, planShow({ view, free: FREE, whole: box, smallest: 16 }));
    assert.equal(got.zoom, 0.8);
    assert.ok(inside(onScreen(box, got), FREE));
  });

  test("a figure just put up is framed at the largest readable zoom up to 1 that fits it, not the last figure's zoom", () => {
    const view = at(0.8, 0, 0);
    const box = [2000, 0, 2400, 300];
    const got = after(view, planShow({ view, free: FREE, whole: box, smallest: 16, fresh: true }));
    assert.equal(got.zoom, 1);
    assert.ok(inside(onScreen(box, got), FREE));
    // A big one is framed as large as it fits.
    const big = [2000, 0, 2900, 380];
    const fit = after(view, planShow({ view, free: FREE, whole: big, smallest: 16, fresh: true }));
    assert.ok(fit.zoom > 0.8 && fit.zoom < 1 && inside(onScreen(big, fit), FREE), JSON.stringify(fit));
  });

  test("a zoom too far out for the figure's words is raised to the floor at least", () => {
    const view = at(0.3);
    const box = [0, 0, 400, 300];
    const got = after(view, planShow({ view, free: FREE, whole: box, smallest: 14 }));
    assert.ok(got.zoom * 14 >= READABLE - 1e-9);
  });

  test("the engine's smallest words stand at least READABLE px high whatever the figure's size", () => {
    for (const size of Object.values(STYLE.sizes)) {
      for (const box of [[0, 0, 300, 200], [0, 0, 900, 5000], [0, 0, 5000, 300]]) {
        const got = after(at(), planShow({ view: at(), free: FREE, whole: box, smallest: size, fresh: true }));
        assert.ok(size * got.zoom >= READABLE - 1e-9, `${size} ${box}`);
      }
    }
  });

  test("a fresh figure too tall for the view shows its top just under the tool bar, at the floor", () => {
    const view = at();
    const box = [100, 50, 500, 2050];
    const got = after(view, planShow({ view, free: FREE, whole: box, smallest: 14, fresh: true }));
    assert.ok(Math.abs(got.zoom - READABLE / 14) < 1e-9);
    const s = onScreen(box, got);
    assert.ok(s[1] >= FREE[1] - 0.01 && s[1] < FREE[1] + 1, `top at ${s[1]}`);
    assert.ok(s[0] >= FREE[0] && s[2] <= FREE[2]);
  });

  test("on a figure too tall for the view, a cue's part is shown with the name of the box round it and the title", () => {
    const view = at(READABLE / 14);
    const whole = [0, 0, 600, 3000];
    const title = [0, 0, 120, 30];
    const name = [100, 1500, 260, 1530];
    const part = [110, 1700, 300, 1720];
    const got = after(view, planShow({ view, free: FREE, whole, part, context: [name, title], smallest: 14 }));
    const s = (b) => onScreen(b, got);
    assert.ok(inside(s(part), FREE) && inside(s(name), FREE), JSON.stringify(got));
    // The title is 1,700 px above: it can't come too, and isn't.
    assert.ok(!inside(s(title), FREE));
  });

  test("a run's step on a scene too tall for the view holds what it changed as near the scene's top as it can", () => {
    const z = READABLE / 14;
    const scene = [0, 0, 400, 1000];
    // The view was left low on the scene by an earlier step; this step changed parts near the top and the middle.
    const view = at(z, 0, -500);
    const part = [0, 120, 300, 400];
    const got = after(view, planShow({ view, free: FREE, whole: scene, part, smallest: 14, top: true }));
    const s = (b) => onScreen(b, got);
    assert.ok(inside(s(part), FREE), JSON.stringify(s(part)));
    // The scene's top stands at the free area's top: the figures above the change stay in sight.
    assert.ok(Math.abs(s(scene)[1] - FREE[1]) < 1, JSON.stringify(s(scene)));
    // A change lower down moves the view only as far as holding it needs, and no further from the top.
    const low = [0, 700, 300, 900];
    const down = after(got, planShow({ view: got, free: FREE, whole: scene, part: low, smallest: 14, top: true }));
    const d = (b) => onScreen(b, down);
    assert.ok(inside(d(low), FREE) && Math.abs(d(low)[3] - FREE[3]) < 1, JSON.stringify(d(low)));
    // Without top, a view that holds the part already is left; with it, the view goes back up to the scene's top.
    const holding = at(z, 20, -20);
    assert.equal(planShow({ view: holding, free: FREE, whole: scene, part, smallest: 14 }), null);
    const up = after(holding, planShow({ view: holding, free: FREE, whole: scene, part, smallest: 14, top: true }));
    assert.ok(Math.abs(onScreen(scene, up)[1] - FREE[1]) < 1, JSON.stringify(onScreen(scene, up)));
  });

  test("a figure too tall for the view but narrow enough stays whole across, even to clear a control", () => {
    // A run's scene as a lesson drew it: a column too tall for the free area and 420 px wide, the view where the run
    // opened it, and a step that changed a row and the card below it, whose words would sit under the zoom buttons.
    const view = at(0.714286, 180.6, -43.4);
    const scene = [136, 136, 556, 767];
    const part = [188, 410, 552, 757];
    const words = [[136,136,198,163],[136,188,188,214],[188,188,240,214],[240,188,292,214],[292,188,344,214],[136,275,212,302],[136,326,188,354],[188,326,240,354],[240,326,292,354],[292,326,344,354],[136,414,178,441],[136,466,188,492],[158,509,166,528],[188,466,240,492],[210,509,218,528],[240,466,292,492],[262,509,270,528],[292,466,344,492],[314,509,322,528],[344,466,396,492],[366,509,374,528],[396,466,448,492],[418,509,426,528],[448,466,500,492],[470,509,478,528],[500,466,552,492],[522,509,530,528],[136,576,222,603],[150,625,228,652],[244,625,257,652],[150,660,202,687],[244,660,257,687],[150,695,216,722],[244,695,257,722],[150,730,200,757],[244,730,257,757],[496,410,556,431]];
    const got = after(view, planShow({ view, free: FREE, whole: scene, part, smallest: 14, words, controls: [...CHROME.top, ...CHROME.bottom] }));
    const s = onScreen(scene, got);
    assert.ok(s[0] >= FREE[0] - 0.01 && s[2] <= FREE[2] + 0.01, JSON.stringify(s));
    assert.ok(inside(onScreen(part, got), FREE));
  });

  test("a point at a class on a figure too tall for the view brings the whole class into view, not only its middle", () => {
    const view = at(READABLE / 14, -2000, 0);
    const whole = [0, 0, 600, 3000];
    const cls = [0, 1200, 240, 1600];
    const name = [60, 1205, 180, 1230];
    const laser = [108, 1388, 132, 1412];
    const got = after(view, planShow({ view, free: FREE, whole, part: laser, context: [name, cls, [0, 0, 120, 30]], smallest: 14 }));
    assert.ok(inside(onScreen(cls, got), FREE), JSON.stringify(onScreen(cls, got)));
  });

  test("from cue to cue on a tall figure the view moves only as far as the next part needs", () => {
    const z = READABLE / 14;
    let view = at(z);
    const whole = [0, 0, 600, 3000];
    const parts = [[50, 100, 300, 130], [50, 500, 300, 530], [50, 520, 300, 560], [50, 1400, 300, 1430]];
    const moves = [];
    for (const part of parts) {
      const plan = planShow({ view, free: FREE, whole, part, smallest: 14 });
      moves.push(plan === null ? 0 : Math.abs(plan.scrollY - view.scrollY));
      view = after(view, plan);
      assert.ok(inside(onScreen(part, view), FREE), JSON.stringify(part));
    }
    assert.equal(moves[2], 0, "a part already in view leaves the view");
  });

  test("an older figure beside the new one is wholly in the free area or wholly out of view", () => {
    const view = at();
    const older = [100, 100, 700, 400];
    const box = [700 + GAP, 100, 700 + GAP + 500, 400];
    const got = after(view, planShow({ view, free: FREE, whole: box, others: [older], smallest: 16 }));
    assert.ok(inside(onScreen(box, got), FREE));
    assert.ok(whole(older, got), JSON.stringify({ got, s: onScreen(older, got) }));
  });

  test("two figures that fit together are both kept in view", () => {
    const view = at(1, 0, 0);
    const older = [100, 100, 300, 200];
    const box = [300 + GAP, 100, 600, 250];
    const got = after(view, planShow({ view, free: FREE, whole: box, others: [older], smallest: 16 }));
    assert.ok(inside(onScreen(older, got), FREE));
    assert.ok(inside(onScreen(box, got), FREE));
  });

  test("following a tall figure down, a short neighbour level with its top is not left cut at the top", () => {
    const z = READABLE / 14;
    const view = at(z, 0, 0);
    const tall = [0, 0, 500, 2400];
    const note = [500 + GAP, 0, 500 + GAP + 300, 60];
    const part = [40, 900, 300, 930];
    const got = after(view, planShow({ view, free: FREE, whole: tall, part, others: [note], smallest: 14 }));
    assert.ok(inside(onScreen(part, got), FREE));
    assert.ok(whole(note, got), JSON.stringify(onScreen(note, got)));
  });

  test("a figure placed by placeNext is shown whole at the zoom it reads at alone; a neighbour is cut only where no view at that zoom avoids it", () => {
    // A row of figures of mixed sizes, each shown in turn from wherever the view was.
    const sizes = [[300, 80], [620, 260], [180, 60], [900, 400], [260, 1600], [400, 120]];
    const boxes = [];
    let last = { x: 100, y: 100, width: sizes[0][0], height: sizes[0][1] };
    boxes.push([100, 100, 100 + sizes[0][0], 100 + sizes[0][1]]);
    for (const [w, h] of sizes.slice(1)) {
      const p = placeNext({ width: w, height: h }, last, boxes.map((b) => ({ x: b[0], y: b[1], width: b[2] - b[0], height: b[3] - b[1] })));
      boxes.push([p.x, p.y, p.x + w, p.y + h]);
      last = { x: p.x, y: p.y, width: w, height: h };
    }
    for (const font of [14, 16, 20]) {
      let view = at();
      for (let i = 0; i < boxes.length; i++) {
        const others = boxes.filter((_, j) => j !== i);
        const plan = planShow({ view, free: FREE, whole: boxes[i], others, smallest: font, fresh: true });
        const alone = planShow({ view, free: FREE, whole: boxes[i], others: [], smallest: font, fresh: true });
        view = after(view, plan);
        // Never shrunk to frame a neighbour: the zoom it reads at alone.
        assert.ok(view.zoom >= (alone?.zoom ?? view.zoom) - 1e-9, `font ${font}, figure ${i}: ${view.zoom} under ${alone?.zoom}`);
        const cut = others.filter((b) => !whole(b, view)).length;
        if (cut) {
          // No origin at that zoom that holds the figure leaves fewer neighbours cut.
          const z = view.zoom;
          const lo = boxes[i][2] - FREE[2] / z;
          const hi = boxes[i][0] - FREE[0] / z;
          for (let o = lo; o <= hi; o += 1) {
            const v = { ...view, scrollX: -o };
            assert.ok(others.filter((b) => !whole(b, v)).length >= cut, `font ${font}, figure ${i}: origin ${o} cuts fewer`);
          }
        }
      }
    }
  });
});

describe("placeNext", () => {
  test("puts the next figure GAP right of the last one, tops level", () => {
    assert.deepEqual(placeNext({ width: 100, height: 50 }, { x: 10, y: 20, width: 300, height: 400 }, []), { x: 10 + 300 + GAP, y: 20 });
  });

  test("goes further right past anything in the way", () => {
    const obstacle = { x: 400, y: 0, width: 200, height: 100 };
    const p = placeNext({ width: 100, height: 50 }, { x: 0, y: 0, width: 300, height: 100 }, [obstacle]);
    assert.ok(p.x >= 600 + GAP / 2, JSON.stringify(p));
    assert.equal(p.y, 0);
  });

  test("with no figure to go beside, leaves the place to the older rule", () => {
    assert.equal(placeNext({ width: 100, height: 50 }, null, []), null);
  });
});

describe("placeAgainst", () => {
  const inner = [56, 56, 200, 60];
  const ink = (at) => ({ x: at.x + 56, y: at.y + 56, width: 200, height: 60 });
  test("stands against the nearest ink on its side, not the figure's far edge", () => {
    // A tall figure: a narrow box on top, a wide one under it. Right of the narrow one, tops level, the gap from it.
    const boxes = [{ x: 0, y: 0, width: 100, height: 300 }, { x: 0, y: 400, width: 600, height: 500 }];
    const at = ink(placeAgainst({ width: 312, height: 172 }, inner, boxes, []));
    assert.deepEqual([at.x, at.y], [100 + NOTE_GAP, 0]);
  });
  test("a wide figure takes it under, a taken place sends it to the next side", () => {
    const wide = [{ x: 0, y: 0, width: 900, height: 100 }];
    assert.deepEqual(placeAgainst({ width: 312, height: 172 }, inner, wide, []), { x: 0 - 56, y: 100 + NOTE_GAP - 56 });
    const tall = [{ x: 0, y: 0, width: 200, height: 900 }];
    const taken = [{ x: 200 + NOTE_GAP - 5, y: 0, width: 400, height: 200 }];
    const at = ink(placeAgainst({ width: 312, height: 172 }, inner, tall, taken));
    assert.ok(at.x + at.width <= -NOTE_GAP + 1e-9 || at.y >= 900 + NOTE_GAP - 1e-9, JSON.stringify(at));
  });
});

describe("placeFirst", () => {
  const overlaps = (a, b) => a.x < b.x + b.width && b.x < a.x + a.width && a.y < b.y + b.height && b.y < a.y + a.height;

  test("an empty board: near the top left of the view", () => {
    assert.deepEqual(placeFirst({ width: 100, height: 50 }, [], { view: { x: -300, y: 100, width: 800, height: 600 } }), { x: -220, y: 175 });
  });

  test("below a wide drawing, beside a tall one, never on top", () => {
    const wide = [{ x: 0, y: 0, width: 600, height: 200 }];
    const below = placeFirst({ width: 200, height: 100 }, wide, { view: { x: 0, y: 0, width: 1200, height: 800 } });
    assert.deepEqual(below, { x: 0, y: 200 + FIRST_GAP });
    const tall = [{ x: 0, y: 0, width: 200, height: 700 }];
    const beside = placeFirst({ width: 200, height: 100 }, tall, { view: { x: 0, y: 0, width: 1200, height: 800 } });
    assert.deepEqual(beside, { x: 200 + FIRST_GAP, y: 0 });
    for (const [spot, rects] of [[below, wide], [beside, tall]]) {
      assert.ok(!rects.some((r) => overlaps({ ...spot, width: 200, height: 100 }, r)));
    }
  });
});
