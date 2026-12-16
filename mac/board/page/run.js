// A figure of a run on the reading page: drawn at every step of the run, each step a stage of one SVG, so a page steps through
// it as it steps through a story's stages (data-stages, data-in, data-out; page/sketch.js draw). The board itself does the work:
// it is opened in the page room on the question's facts and recorded runs, the figure is put up (show, for a writer's figure
// bound to a run; run, for the run view code makes by rule) and stepped, and what it writes at each step is inked. So the page
// shows exactly the picture, pointers and tints Learn's board shows at that step.

import { createBoard } from "../src/engine/board.js";
import { ink } from "../src/engine/ink.js";
import { plainPen, setPlainPen } from "../src/ink.js";
import { check } from "../src/engine/layout/check.js";
import { layout } from "../src/engine/layout/index.js";
import { placeMarks } from "../src/engine/layout/marks.js";
import { draw, withSaid } from "./sketch.js";

/** A host that keeps what the board last wrote for each figure and places every figure at the origin. */
function recorder() {
  const written = new Map();
  return {
    written,
    place: () => ({ x: 0, y: 0 }),
    write(id, laid, markItems, shown, { said } = {}) {
      written.set(id, { laid, markItems, shown: [...shown], said });
    },
    remove(id) {
      written.delete(id);
    },
    rename() {},
    laser() {},
    learnerTexts: () => [],
    alive: () => true,
  };
}

/**
 * Draws a run at every step.
 *
 * @param {{figure?: object, run?: {solution: string, test: string}, facts: object, runs: object[], values?: object,
 *   figures?: object[], id: string, label: string}} request figure: a writer's figure with data.run, drawn in its own look;
 *   without it, run names the run whose run view code makes by rule, drawn in the sketch look
 * @returns {{svg?: string, width?: number, height?: number, stages?: string[], problems: string[]}}
 */
export function sketchRun({
  figure,
  run,
  facts,
  runs,
  values,
  figures = [],
  id,
  label,
}) {
  const host = recorder();
  const board = createBoard({ layout, placeMarks, check, host });
  const menu = figure
    ? [figure, ...figures.filter((f) => f.id !== figure.id)]
    : figures;
  board.open({
    room: "page",
    facts: facts ?? {},
    figures: menu,
    values: values ?? {},
    runs: runs ?? [],
  });
  let seq = 0;
  const say = (verb, text, args) =>
    board.apply(
      { text: `[BOARD ${text}]`, cues: [{ verb, text, args }] },
      (seq += 1),
    ).results?.[0];
  const opened = figure
    ? say("show", `show ${figure.id}:all`, { figure: figure.id, upto: "all" })
    : say("run", `run ${run.solution} on ${run.test}`, {
        solution: run.solution,
        test: run.test,
      });
  if (!opened?.ok)
    return {
      problems: [
        `the board can't put it up: ${opened?.code ?? "no answer"}${opened?.hint ? ` (${opened.hint})` : ""}`,
      ],
    };
  const shownId = figure ? figure.id : [...host.written.keys()].at(-1);
  const last = board.report().run?.last ?? 0;
  const stages = [];
  const said = [];
  // In the plain pen, as a lesson draws it and as the page draws its other pictures (page/sketch.js): the accent is kept for what
  // the step points at.
  const was = plainPen();
  setPlainPen(true);
  try {
    for (let k = 0; k <= last; k += 1) {
      if (k > 0) {
        const moved = say("step", `step ${k}`, { to: k });
        if (!moved?.ok)
          return {
            problems: [
              `the board can't go to step ${k}: ${moved?.code ?? "no answer"}`,
            ],
          };
      }
      const now = host.written.get(shownId);
      if (!now)
        return {
          problems: [`the board wrote nothing for ${shownId} at step ${k}`],
        };
      // The board's title is left to the page's caption, as page/sketch.js leaves it.
      const shown = now.shown.filter(
        (i) => now.laid.items[i]?.part !== "/title",
      );
      said.push(now.said ?? "");
      stages.push(
        ink(now.laid, now.markItems, {
          origin: [0, 0],
          figure: shownId,
          shown,
        }),
      );
    }
  } finally {
    setPlainPen(was);
  }
  const ids = stages.map((_, k) => `step-${k}`);
  const drawn = draw(withSaid(stages, said), { id, label, ids });
  const problems = drawn.missing?.length
    ? [
        `the sketch font has no ${drawn.missing.join(" ")}: say it in other words`,
      ]
    : [];
  return {
    svg: drawn.svg,
    width: drawn.width,
    height: drawn.height,
    stages: ids,
    ...(said.some(Boolean) ? { said } : {}),
    problems,
  };
}
