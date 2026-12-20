// The board's state machine (package P3): the figures on the board, what of each is shown, the
// focus, the marks and their caps, identity on a redraw, which figure an address means, and the
// cues of one tag applied in order. layout, placeMarks, check and the host are passed in, so the
// state machine runs in node with fakes.
//
// A figure on the board is shown as a prefix of its reveal plan: show and add move the end of the
// prefix on, and nothing hides what is shown. Marks are addresses, read again whenever the figure is
// drawn, so a mark follows its part when a figure is shown again under its id.

import { addressed, figureOf, keyOf, targetOf, wholeWord } from "./address.js";
import { client, cues as CUES, figure as FIGURE } from "./formats.js";
import { limitOf } from "./limits.js";
import { VIEW_NAMES, exampleKind, idFromName, keptId, made as madeFigure, setValues } from "./made.js";
import { KINDS, idFor, setMark } from "./marks.js";
import { WHOLE, routeLink, targetBox } from "./layout/marks.js";
import { itemBounds as itemBox } from "./layout/frame.js";
import { drawnFor } from "./layout/shown.js";
import { accented } from "./layout/system.js";
import { changeFigure, changed, diagramOf, focused, groupsOf, kept, openedFigure, stageChange } from "./classmap.js";
import { reportText, valuesOf } from "./report.js";
import { heldBack, joinArrows, liveTargets, needsRun, resolve } from "./resolve.js";
import { revealPlan } from "./reveal.js";
import { chooseSteps, playRun } from "./run.js";
import { checkNote } from "./notecheck.js";
import { nowValues, runLine } from "./runline.js";
import { runVariableFigure, runView } from "./runview.js";
import { goneAt, laidStaged, stagedResolve, wordsAt } from "./stages.js";
import { prepareRunView, prepareStepped } from "./stepping.js";
import { caught } from "./values.js";
import { drawerFigure } from "./drawer.js";

const DRAWN = new Set(["too-big", "overlap", "clipped"]);
/** A tag's removers and the cues that make or show a figure (figure.json engine.atomic). */
const REMOVERS = new Set(["clear", "unmark"]);
const MAKERS = new Set(["show", "add", "see", "put", "note", "picture", "run", "try"]);
const ID_MOST = FIGURE.limits.names.id;
/**
 * The ids of a lesson's map and the style each has (figure.json engine.map): a system design question's whole system, and a
 * Build question's class map, which the build makes from its class diagram (engine.classMap).
 */
const MAPS = Object.freeze({ diagram: "system", "classes-map": "classes" });
/** A figure's id before an address's colon, as a fix reads it (figure.json refusal.fixes). */
const NAMED = /^([a-z][a-z0-9]*(?:-[a-z0-9]+)*):/;
/** The named of a draw cue, read from its text after the request's closing quote (formats/cues.json verbs.draw). */
const DRAW_NAMED = /"\s+named\s+([a-z][a-z0-9]*(?:-[a-z0-9]+)*)$/;
export const drawNamed = (text) => DRAW_NAMED.exec(text ?? "")?.[1] ?? null;

/** A value of a cue written back as put reads it (figure.json refusal.fixes about). */
const valueWord = (v) => (v.k === "n" || v.k === "w" ? v.t : `"${String(v.t).replace(/[\x00-\x1f"\\[\]]/g, (c) => `\\x${c.charCodeAt(0).toString(16).padStart(2, "0")}`)}"`);
/** Words written back in a cue, in double quotes. */
const wordsOf = (words) => valueWord({ k: "t", t: words });

/** Whether two names are one edit apart: one letter added, dropped or changed, or two side by side swapped. */
function oneEdit(a, b) {
  if (a === b || Math.abs(a.length - b.length) > 1) return false;
  let i = 0;
  while (i < a.length && i < b.length && a[i] === b[i]) i += 1;
  if (a.length === b.length) return a.slice(i + 1) === b.slice(i + 1) || (a.slice(i + 2) === b.slice(i + 2) && a[i] === b[i + 1] && a[i + 1] === b[i]);
  return a.length > b.length ? a.slice(i + 1) === b.slice(i) : a.slice(i) === b.slice(i + 1);
}
/** The id of the soft tint a point leaves (cues.json verbs.point): no cue's id can be it, so no mark of a cue is replaced by it. */
const POINTED = "~point";
const MARK_VERBS = new Set(["pointer", "highlight", "bracket", "cross", "arrow", "callout"]);
const MADE_VERBS = new Set(["see", "put", "note", "picture"]);
const NOTHING_LEFT = "nothing left to add";
/** The board's own ink for the arrows that join two figures (drawLinks): no figure id can be this. */
const LINKS = "@links";
const LINKS_LAID = Object.freeze({ id: LINKS, width: 0, height: 0, inner: [0, 0, 0, 0], items: [], parts: {}, reveal: [] });
/** @name in a cue's address: a variable of the run on the board (figure.json address.targets.live). */
const LIVE = /@([A-Za-z_][A-Za-z0-9_]*)/g;
/** An address that follows the run: one that names a variable of it, or what a step wrote or read. */
const follows = (address) => typeof address === "string" && (address.includes("{{run.") || /(^|:)\$(?:wrote|read)$/.test(address));
const runKey = (solution, test) => `${solution}␟${test}`;
/** A stored run the page can play (board.schema.json run): its names, its walk and a trace with frames. */
export const isRun = (r) =>
  Boolean(r) && typeof r === "object" && typeof r.solution === "string" && typeof r.test === "string" && r.walk && ["loop", "call"].includes(r.walk.steps) && r.trace && Array.isArray(r.trace.frames);

/** The learner's own code, and the test of values said in the session (formats/figure.json steps.names). */
const YOURS = "yours";
const GIVEN = "given";

/** Words split at spaces outside double quotes. */
function spaced(text) {
  const out = [];
  let word = "";
  let quoted = false;
  for (const ch of text) {
    if (ch === '"') quoted = !quoted;
    if (ch === " " && !quoted) {
      if (word) out.push(word);
      word = "";
    } else word += ch;
  }
  if (word) out.push(word);
  return out;
}

/** A quoted value's text, its quotes off and each \xHH filled (formats/cues.json reading.escapes). */
const unquoted = (word) => word.slice(1, -1).replace(/\\x([0-9A-Fa-f]{2})/g, (_, hex) => String.fromCharCode(parseInt(hex, 16)));

/** One value of a cue as the reader keeps it: a number starts with a digit or a minus, a text with a double quote. */
function cueValue(word) {
  if (word.startsWith('"') && word.length >= 2 && word.endsWith('"')) return { k: "t", t: unquoted(word) };
  if (/^[-0-9]/.test(word)) return { k: "n", t: word };
  return { k: "w", t: word };
}

/**
 * try's sets, read from its words as put's are: `name = values, name = values`, / between rows, a word ending in a comma
 * outside quotes ending a set. [{name, rows}] with each value as cueValue keeps it.
 */
function trySets(words) {
  const sets = [];
  let name = null;
  let rows = [[]];
  const finish = () => {
    if (name !== null) sets.push({ name, rows });
    name = null;
    rows = [[]];
  };
  for (let i = 0; i < words.length; i += 1) {
    const word = words[i];
    if (name === null) {
      if (words[i + 1] !== "=") no("bad-format", `try names each value: ${word} has no = after it`, { at: word });
      name = word;
      i += 1;
      continue;
    }
    if (word === "/") rows.push([]);
    else {
      const ends = word.endsWith(",") && !(word.length >= 2 && word.startsWith('"') && word.endsWith('"'));
      rows[rows.length - 1].push(cueValue(ends ? word.slice(0, -1) : word));
      if (ends) finish();
    }
  }
  finish();
  return sets;
}

/** Two stored values the same, as JSON. */
const sameJson = (a, b) => JSON.stringify(a) === JSON.stringify(b);

/** A refusal as a cue's result. */
class Refused extends Error {
  constructor(code, hint, extra = {}) {
    super(hint);
    this.result = { code, hint, ...extra };
  }
}
const no = (code, hint, extra) => {
  throw new Refused(code, hint, extra);
};

/** A refusal's at, with have and limit when it is about size. */
const sizeOf = (refusal) => ({
  at: refusal.at,
  ...(refusal.have !== undefined ? { have: refusal.have } : {}),
  ...(refusal.limit !== undefined ? { limit: refusal.limit } : {}),
});

/** The centre of a box [x, y, w, h]. */
const centre = ([x, y, w, h]) => [x + w / 2, y + h / 2];

/**
 * @param {{layout: Function, placeMarks: Function, check: Function, host: object, measure?: object}} parts
 *   host: see host.js HOST_METHODS
 */
export function createBoard({ layout, placeMarks, check, host: realHost, measure }) {
  // The host the engine draws with: the page's, or a silent one while a copy of the board is tried (snapshot).
  let host = realHost;
  let session = null;
  let menu = new Map();
  let made = new Map();
  let board = [];
  let focus = null;
  let through = 0;
  // The teacher's replies heard so far (op reply); a cue now is in reply heard + 1. aged: the marks the last reply took off.
  let heard = 0;
  let aged = [];
  // The last number each kind that adds up took on each figure (figure.json marks.count).
  let counts = new Map();
  // The runs the page holds, by solution and test (board.schema.json boardData.runs), and the one on the board:
  // {key, id, run, play, about, k, wrong} (figure.json engine.run).
  let runs = new Map();
  let current = null;
  // Whether the arrows between figures have ink on the board (drawLinks).
  let linked = false;
  // The effects of the cue being done (figure.json engine.effects), or null outside a cue.
  let fx = null;
  // The notes column of a lesson (figure.json engine.column): groups of lines, each under the heading it was written in, and
  // the heading of the tag being done.
  let column = [];
  let heading = null;
  // The last step's heading, and whether the tag being done lit the map.
  let stepHeading = null;
  let lighted = false;

  /** One effect of the cue being done. */
  const effect = (kind, figure, extra = {}) => fx?.push({ kind, figure, ...extra });
  /** How many values a figure on the board holds, all of them (sheet.json report.valuesOf). */
  const valueCount = (entry) => valuesOf(entry.resolved, null).count ?? 0;

  const room = () => session?.room ?? "lesson";
  const resolveSession = () => ({ room: room(), facts: session?.facts ?? {}, values: session?.values ?? {}, figures: [...menu.values()].map((m) => m.figure) });
  const onBoard = (id) => board.find((f) => f.id === id) ?? null;

  /** A stored figure resolved and laid out, or a refusal {code, at, hint}. */
  function prepare(figure) {
    // A figure in stages is resolved once for each set of values its groups give, and laid out over all of them (stages.js).
    const staged = stagedResolve(figure, resolveSession());
    if (staged.refuse) return { figure, refuse: staged.refuse };
    const resolved = staged.list[0];
    if (staged.list.length > 1 || staged.leaves.size) Object.defineProperty(resolved, "stages", { value: staged, enumerable: false });
    let laid;
    try {
      laid = laidStaged(staged, layout, { room: room(), leaves: staged.leaves, ...(measure ? { measure } : {}) });
    } catch (error) {
      return { figure, refuse: { code: "newer-format", at: "", hint: `this board can't lay out ${figure.id}: ${error.message}` } };
    }
    if (!laid || laid.refuse) return { figure, refuse: laid?.refuse ?? { code: "too-big", at: "", hint: "the layout gave nothing" } };
    const problems = check(laid, [], room(), resolved) ?? [];
    const drawn = problems.find((p) => DRAWN.has(p.code));
    if (drawn) return { figure, refuse: drawn };
    return { figure, resolved, laid, plan: revealPlan(resolved) };
  }

  /** The figure a show names: one made earlier this session, then the menu. */
  function stored(id) {
    if (made.has(id)) return made.get(id);
    if (menu.has(id)) return menu.get(id);
    return null;
  }

  /** The keys an address names in a figure on the board, nearest the laser first for words. */
  function keysIn(entry, address) {
    return addressed(entry.resolved, targetOf(address), { near: nearOf(entry) });
  }

  /** Where a figure is now: the host follows it when the learner moves it. */
  function originOf(entry) {
    const now = host.place?.(entry.id, entry.laid.width, entry.laid.height);
    if (now && Number.isFinite(now.x) && Number.isFinite(now.y)) entry.origin = now;
    return entry.origin ?? { x: 0, y: 0 };
  }

  /** Part keys of a figure, nearest the laser's last place first. */
  function nearOf(entry) {
    const last = host.lastLaser?.();
    if (!last) return [];
    originOf(entry);
    const [lx, ly] = last;
    return Object.entries((entry.drawn ?? entry.laid).parts ?? {})
      .map(([key, part]) => {
        const [cx, cy] = centre(part.box);
        return [key, (cx + entry.origin.x - lx) ** 2 + (cy + entry.origin.y - ly) ** 2];
      })
      .sort((a, b) => a[1] - b[1])
      .map(([key]) => key);
  }

  /**
   * The figure on the board an address means and the keys it names: the figure before the colon, else
   * the focus, then the teacher's other figures from the newest (figure.json address.search).
   */
  function find(address) {
    const named = figureOf(address);
    if (named && onBoard(named)) {
      const entry = onBoard(named);
      const keys = keysIn(entry, address);
      if (keys.refuse) no(keys.refuse.code, keys.refuse.hint, { at: address });
      return { entry, keys };
    }
    if (named && !onBoard(named)) {
      const scene = board.find((f) => f.figure.figures?.some((inner) => inner.id === named));
      if (scene) {
        const keys = addressed(scene.resolved, address, { near: nearOf(scene) });
        if (keys.refuse) no(keys.refuse.code, keys.refuse.hint, { at: address });
        return { entry: scene, keys };
      }
      no("bad-target", `${named} is not on the board`, { at: address });
    }
    const order = [onBoard(focus), ...[...board].reverse().filter((f) => f.id !== focus)].filter(Boolean);
    let first = null;
    for (const entry of order) {
      const keys = keysIn(entry, address);
      if (!keys.refuse) return { entry, keys };
      first ??= keys.refuse;
      if (keys.refuse.code !== "bad-target") break;
    }
    if (first?.code === "unbound-name") no(first.code, first.hint, { at: address });
    const words = /^"(.*)"$/.exec(address);
    if (words && room() !== "interview") {
      const want = keyOf(words[1]);
      if ((host.learnerTexts?.() ?? []).some((text) => keyOf(text) === want || wholeWord(want, keyOf(text)))) return { entry: null, keys: [], learner: true };
    }
    const have = onBoard(focus) ? onBoard(focus).resolved.parts.filter((p) => p.kind !== "title").slice(0, 8).flatMap((p) => p.names.slice(0, 1)) : [];
    no("bad-target", first?.hint ?? `nothing on the board answers to ${address}${have.length ? `; ${focus} has ${have.join(", ")}` : ""}`, { at: address });
  }

  /** The state a cue's address of the run is read in: the run on the board at its step, or null with none. */
  const liveState = () => (current ? { run: { play: current.play, k: current.k, written: current.play.steps[current.k].state.written } } : null);

  /**
   * A cue's address that holds @name (figure.json address.targets.live): stored as {{run.name}}, read at the run's step.
   * Returns {entry, keys, stored}: the figure, the parts it names now, and the address as the mark keeps it.
   */
  function findLive(address) {
    const state = liveState();
    if (!state) no("unbound-name", `${address} names a variable of a run, and no run is on the board`, { at: address });
    const stored = address.replace(LIVE, "{{run.$1}}");
    const named = /^([a-z][a-z0-9]*(?:-[a-z0-9]+)*):/.exec(stored)?.[1] ?? null;
    const scene = named && !onBoard(named) ? board.find((f) => f.figure.figures?.some((inner) => inner.id === named)) : null;
    const order = named ? [onBoard(named) ?? scene].filter(Boolean) : [onBoard(focus), ...[...board].reverse().filter((f) => f.id !== focus)].filter(Boolean);
    if (named && !order.length) no("bad-target", `${named} is not on the board`, { at: address });
    let first = null;
    for (const entry of order) {
      const own = named && entry.id === named ? stored.slice(named.length + 1) : stored;
      const keys = liveTargets(entry.resolved, own, state);
      if (!keys.refuse && keys.length) return { entry, keys, stored: own };
      first ??= keys.refuse ?? { code: "bad-target", hint: `${address} names nothing on ${entry.id} at step ${current.k}` };
    }
    no(first?.code ?? "bad-target", first?.hint ?? `nothing on the board answers to ${address}`, { at: address });
  }

  /** find, or findLive for an address that holds @name. */
  const findAny = (address) => (typeof address === "string" && !address.startsWith('"') && /@[A-Za-z_]/.test(address) ? findLive(address) : find(address));

  /** The group a figure stands at: the group of the last reveal step shown. */
  const groupAt = (entry) => {
    const step = entry.plan[Math.max(0, entry.steps - 1)];
    return step ? Math.max(0, entry.resolved.groups.findIndex((g) => g.id === step.group)) : 0;
  };

  /** The keys of the parts that have left by the group a figure stands at (figure.json reveal.drop). */
  const goneOf = (entry) => (entry.resolved.stages?.leaves.size ? goneAt(entry.resolved.stages.leaves, groupAt(entry)) : null);

  /** The item indices on view: every reveal step shown so far, less what has left. */
  const shownItems = (entry) => {
    const gone = goneOf(entry);
    const items = [...new Set(entry.laid.reveal.slice(0, entry.steps).flat())];
    return (gone ? items.filter((i) => !gone.has(entry.laid.items[i]?.part)) : items).sort((a, b) => a - b);
  };

  /** The keys on view. */
  const shownKeys = (entry) => {
    const gone = goneOf(entry);
    const keys = entry.plan.slice(0, entry.steps).flatMap((s) => s.keys);
    return new Set(gone ? keys.filter((k) => !gone.has(k)) : keys);
  };

  /**
   * Whether a mark's target is on view. A part key is on view when its step is shown. A key that is no
   * part is the slot just outside a list ("<list pointer>@before" or "@after", R7), on view once a part
   * of that list is.
   */
  function onView(entry, keysNow, key) {
    const part = entry.byKey.get(key);
    if (part) return keysNow.has(key);
    const slot = /^(.*)@(?:before|after)$/.exec(key);
    if (!slot) return false;
    const list = `${slot[1]}/`;
    return entry.resolved.parts.some((p) => p.path.startsWith(list) && keysNow.has(p.key));
  }

  /** A figure's marks resolved against what it holds now; a mark whose targets are gone or not yet shown is hidden. */
  function resolvedMarks(entry) {
    const keysNow = shownKeys(entry);
    entry.byKey ??= new Map(entry.resolved.parts.map((p) => [p.key, p]));
    return entry.marks.map((mark) => {
      const read = (address) => {
        // A cue's mark that follows the run is read at the run's step; with no run, or naming nothing there, it is hidden.
        if (follows(address)) {
          const state = liveState();
          const got = state ? liveTargets(entry.resolved, address, state) : null;
          return got && !got.refuse && got.length ? got : null;
        }
        const got = addressed(entry.resolved, address, { near: [] });
        return got.refuse ? null : got;
      };
      const targets = mark.stored ? mark.targets : mark.at.map(read);
      // An arrow to another figure reads its far end there, and is hidden while that figure is off the board.
      const other = mark.toFigure ? onBoard(mark.toFigure) : null;
      if (other) other.byKey ??= new Map(other.resolved.parts.map((p) => [p.key, p]));
      const readOther = (address) => {
        const got = other ? addressed(other.resolved, address, { near: [] }) : null;
        return got && !got.refuse ? got : null;
      };
      const to = mark.stored ? mark.toTargets : mark.to ? (mark.toFigure ? readOther(mark.to) : read(mark.to)) : undefined;
      const missing = targets.some((t) => !t) || (mark.to && !to);
      const unshown = !missing && (targets.flat().some((k) => !onView(entry, keysNow, k)) || (to ?? []).some((k) => !(other ? onView(other, shownKeys(other), k) : onView(entry, keysNow, k))));
      // A stored mark of a later group waits for it (figure.json reveal.drop: a cross comes before its part leaves).
      const early = mark.stored && mark.group > groupAt(entry);
      const out = { id: mark.id, kind: mark.kind, at: mark.at, written: mark.written ?? mark.at, targets: missing ? targets.map((t) => t ?? []) : targets, hidden: Boolean(missing || unshown || early || mark.storedHidden) };
      if (mark.toFigure) out.across = mark.toFigure;
      if (to) out.to = to;
      if (typeof mark.to === "string") out.toAt = mark.to;
      if (mark.copy) out.copy = true;
      if (mark.words !== undefined) out.words = mark.words;
      if (mark.tone) out.tone = mark.tone;
      if (mark.straight) out.straight = true;
      return out;
    });
  }

  /**
   * Whether a mark is one of the arrows a scene's join draws. They are marks (a reveal and the report reach them), but the
   * scene's layout routes and draws them itself, so the marks placer leaves them.
   */
  function joinDrawn(entry, mark) {
    if (mark.kind !== "arrow" || !entry.marks.some((m) => m.id === mark.id && m.stored)) return false;
    if (!entry.joined) {
      const byPath = new Map(entry.resolved.parts.map((p) => [p.path, p.key]));
      entry.joined = new Set(joinArrows(entry.resolved.figure).map(([a, b]) => `${byPath.get(a)}>${byPath.get(b)}`));
    }
    return entry.joined.has(`${mark.targets[0]?.[0]}>${mark.to?.[0]}`);
  }

  /**
   * The figure on view, its titles left out, figure-local: what a mark of one target at the whole figure is anchored to
   * (figure.json address.many).
   */
  function wholeBox(entry) {
    const parts = (entry.drawn ?? entry.laid).parts ?? {};
    const keysNow = shownKeys(entry);
    const kinds = new Map(entry.resolved.parts.map((p) => [p.key, p.kind]));
    const boxes = [...keysNow].filter((k) => kinds.get(k) !== "title" && parts[k]).map((k) => parts[k].box);
    if (!boxes.length) return null;
    const [x0, y0] = [Math.min(...boxes.map((b) => b[0])), Math.min(...boxes.map((b) => b[1]))];
    return [x0, y0, Math.max(...boxes.map((b) => b[0] + b[2])) - x0, Math.max(...boxes.map((b) => b[1] + b[3])) - y0];
  }

  /** A mark of one target whose address names the figure whole is placed at the figure on view, once (address.many). */
  function anchored(entry, mark) {
    if (KINDS[mark.kind]?.targets !== 1 || mark.hidden) return mark;
    const out = { ...mark };
    if ((mark.at ?? []).length === 1 && wholeOf(entry, mark.at[0])) out.targets = [[WHOLE]];
    if (mark.to && typeof mark.toAt === "string" && wholeOf(entry, mark.toAt)) out.to = [WHOLE];
    return out;
  }

  /** Places a figure's marks and writes the figure. Returns the marks placeMarks refused. */
  function draw(entry, quiet = false) {
    const marks = resolvedMarks(entry);
    let laid = entry.laid;
    let shown = shownItems(entry);
    // A figure in stages shows the words of the group it stands at (figure.json reveal.given).
    if (entry.resolved.stages?.list.length > 1) laid = wordsAt(laid, entry.resolved.stages.stateOf[groupAt(entry)]);
    // A figure of a run is drawn at its step from the layout of every step: only words, fill tints, an end node's ring and
    // which parts are there change (stepping.js).
    if (entry.stepped) ({ laid, shown } = entry.stepped.drawnAt(entry.k, shown));
    // The figure drawn for what is shown: a box of compartments closes up round its shown lines (figure.json reveal.whole).
    entry.drawn = drawnFor(laid, shown, entry.resolved);
    // The system look keeps its accent for what the last show or add brought in, once something was there before it.
    const [from, to] = entry.lately ?? [0, 0];
    if (entry.lit) entry.drawn = accented(entry.drawn, entry.lit, { whole: true });
    else if (from > 0 && to > from) entry.drawn = accented(entry.drawn, new Set(entry.plan.slice(from, to).flatMap((st) => st.keys)));
    // A stage's change on a class map: what it didn't touch faded, a tag on each class it did (figure.json engine.classMap).
    if (entry.change) {
      const before = entry.drawn.items.length;
      entry.drawn = changed(entry.drawn, entry.change, entry.resolved, measure ? { measure } : {});
      shown = [...shown, ...entry.drawn.items.slice(before).map((_, k) => before + k)];
    } else if (entry.pinned && isClassMap(entry) && entry.lit) {
      // Lit by a step, or a class opened: the rest of the map faded, an opened class's neighbours kept as names.
      entry.drawn = focused(entry.drawn, kept(entry.resolved, entry.lit, entry.opened), entry.resolved);
    }
    const ctx = { room: room(), resolved: entry.resolved, whole: wholeBox(entry), ...(measure ? { measure } : {}) };
    const placing = marks.filter((m) => !m.hidden && !m.across && !joinDrawn(entry, m)).map((m) => anchored(entry, m));
    // What the last point reached keeps a soft tint of its own, never one of the figure's marks: it counts toward no cap, ages
    // with nothing, and goes at the next point or the line's end. Set first, so a cue's highlight on the same part is drawn
    // over it; a tint takes no place round a part, so no mark moves for it.
    if (entry.pointed?.length) placing.unshift({ kind: "highlight", id: POINTED, at: [], targets: [entry.pointed], soft: true });
    const placed = placeMarks(entry.drawn, placing, ctx) ?? { items: [], hidden: [], refused: [] };
    // The marks the placer could not place; a mark's own hidden is read again with it (ids repeat across a scene's figures).
    entry.hidden = new Set((placed.hidden ?? []).filter((id) => id !== POINTED));
    entry.markItems = placed.items ?? [];
    entry.shownNow = shown;
    host.write(entry.id, entry.drawn, entry.markItems, shown, { step: !!entry.stepped, quiet, ...(entry.resolved?.said ? { said: entry.resolved.said } : {}) });
    return (placed.refused ?? []).filter((r) => r.id !== POINTED);
  }

  /**
   * The arrows that join two figures (figure.json marks.arrow), drawn after every tag and reply: each from its part to the
   * other figure's, routed on the board round the ink of every figure, as one ink of the board's own. They are marks of the
   * figure they start on, so they age, are unmarked and are reported with it.
   */
  function drawLinks() {
    const joins = [];
    for (const entry of board) for (const m of resolvedMarks(entry)) if (m.across && !m.hidden && onBoard(m.across)) joins.push([entry, m, onBoard(m.across)]);
    if (!joins.length) {
      if (linked) host.remove(LINKS);
      linked = false;
      return;
    }
    const rects = [];
    const lines = [];
    for (const e of board) {
      const { x, y } = originOf(e);
      const laid = e.drawn ?? e.laid;
      const on = new Set(e.shownNow ?? shownItems(e));
      const add = (item) => {
        if (item.t === "line") lines.push(item.pts.map(([px, py]) => [px + x, py + y]));
        else if (item.t !== "text" || item.text !== "") {
          const [bx, by, bw, bh] = itemBox(item);
          rects.push([bx + x, by + y, bw, bh]);
        }
      };
      laid.items.forEach((item, i) => on.has(i) && add(item));
      for (const item of e.markItems ?? []) add(item);
    }
    const boxOf = (e, keys, address) => {
      const { x, y } = originOf(e);
      const box = wholeOf(e, address) ? wholeBox(e) : targetBox(e.drawn ?? e.laid, keys[0], e.resolved, wholeBox(e));
      return box ? [box[0] + x, box[1] + y, box[2], box[3]] : null;
    };
    const items = [];
    for (const [entry, m, other] of joins) {
      const a = boxOf(entry, m.targets.flat(), m.at[0]);
      const b = boxOf(other, m.to ?? [], m.toAt);
      if (!a || !b) continue;
      const routed = routeLink(a, b, { rects, lines, words: m.words, tone: m.tone, part: `mark:${entry.id}.${m.id}`, ...(measure ? { measure } : {}) });
      items.push(...routed.items);
      rects.push(...routed.rects);
      lines.push(...routed.lines);
    }
    if (!linked) host.place(LINKS, 0, 0, { at: { x: 0, y: 0 }, under: "@board" });
    linked = true;
    host.write(LINKS, LINKS_LAID, items, []);
  }

  /**
   * A figure whose ink the learner erased whole is drawn again whole when the teacher shows, adds to or
   * replaces it: its old place is let go and it takes a fresh one. A part erased is left.
   */
  function revive(entry) {
    if (!entry || !host.alive || host.alive(entry.id) !== false) return;
    host.remove(entry.id);
    entry.origin = host.place(entry.id, entry.laid.width, entry.laid.height);
  }

  /** Puts a prepared figure on the board, or redraws it in place under its id; keep carries the cue marks over. */
  function put(prep, id, steps, source, keep = true, under = null) {
    const old = onBoard(id);
    revive(old);
    const entry = {
      id,
      source,
      figure: prep.figure,
      resolved: prep.resolved,
      laid: prep.laid,
      plan: prep.plan,
      steps: Math.min(steps, prep.plan.length),
      marks: [],
      hidden: new Set(),
      markItems: [],
      origin: old?.origin ?? host.place(id, prep.laid.width, prep.laid.height, ...(under ? [{ under, inner: prep.laid.inner }] : [])),
    };
    entry.marks = storedMarks(prep.resolved);
    if (old) {
      if (keep) entry.marks.push(...old.marks.filter((m) => !m.stored));
      board = board.map((f) => (f.id === id ? entry : f));
    } else board.push(entry);
    const refused = draw(entry);
    if (refused.length) {
      entry.marks = entry.marks.filter((m) => !refused.some((r) => r.id === m.id && !m.stored));
      draw(entry);
    }
    focus = id;
    return entry;
  }

  /** The index of the last step of a group in a plan, or -1. */
  const lastStepOf = (plan, group) => plan.reduce((at, step, i) => (step.group === group ? i : at), -1);

  /** The steps through the first group's last: what show with no group puts up, a part-by-part group whole. */
  const firstGroup = (plan) => (plan.length ? lastStepOf(plan, plan[0].group) + 1 : 1);

  /** The groups of a figure an interview never shows: those after its example groups (figure.json reveal.role). */
  const held = (entry) => heldBack(entry.figure, entry.resolved, room());

  /** Refused with no-right: what an interview asked for is past a figure's example groups. */
  const pastExamples = (entry, at) => no("no-right", `an interview shows only the example groups of ${entry.id}, and ${held(entry).join(", ")} come after them`, { at });

  /**
   * How many steps "up to group" means: every step through the group's last, or all. In an interview all is every example
   * group, which is all its resolution holds, and a group after them is refused with no-right.
   */
  function stepsUpTo(entry, upto) {
    if (!upto) return Math.max(firstGroup(entry.plan), entry.steps ?? 0);
    if (upto === "all") return entry.plan.length;
    const last = lastStepOf(entry.plan, upto);
    if (last < 0 && held(entry).includes(upto)) pastExamples(entry, `${entry.id}:${upto}`);
    if (last < 0) no("bad-target", `${entry.id} has no group ${upto}; it has ${[...new Set(entry.plan.map((s) => s.group))].join(", ")}`, { at: `${entry.id}:${upto}` });
    return last + 1;
  }

  function doShow(args) {
    const id = args.figure;
    const source = stored(id);
    const current = onBoard(id);
    if (!source && !current) no("bad-target", `no figure named ${id} is on the menu or was made: the menu has ${[...menu.keys()].join(", ") || "nothing"}`, { at: id });
    // A stored figure of a run the page holds goes up stepped, as the run on the board (figure.json engine.noRun).
    if (source && needsRun(source.figure)) return showRun(source.figure, id);
    if (current && (!source || current.figure === source.figure)) {
      revive(current);
      // The map stays whole once shown whole: a group shown again is lit, all lights nothing (figure.json engine.map).
      if (current.pinned) {
        if (isClassMap(current) && args.upto && args.upto !== "all") showChange(current, args.upto);
        else {
          growMap(current, args.upto);
          plainMap(current);
          const opened = args.upto && args.upto !== "all" ? openFor(current, args.upto) : null;
          light(current, opened ? [opened] : args.upto && args.upto !== "all" ? groupKeys(current, args.upto) : null);
        }
        focus = id;
        effect("shown", id);
        return args.upto && args.upto !== "all" ? `lit ${id}:${args.upto} on the whole map` : `showed ${id}`;
      }
      const before = current.steps;
      current.steps = Math.max(current.steps, stepsUpTo(current, args.upto ?? null));
      if (current.steps > before) current.lately = [before, current.steps];
      if (current.note) current.touched = heard + 1;
      draw(current);
      pin(current);
      focus = id;
      effect("shown", id);
      lightTied(current);
      return `showed ${id}`;
    }
    if (source.refuse) no(source.refuse.code, source.refuse.hint, sizeOf(source.refuse));
    const steps = stepsUpTo({ ...source, id, steps: 0 }, args.upto ?? null);
    const parts = current ? valueCount(current) : 0;
    const shown = put(source, id, steps, made.has(id) ? "made" : "menu");
    pin(shown);
    effect(current ? "replaced" : "made", id, current ? { parts } : {});
    lightTied(shown);
    return `showed ${id}`;
  }

  /**
   * show of a stored figure bound to a run (data.run) the page holds: the figure laid out over every step of that run, put up
   * at its start as the run on the board, so step moves it (figure.json engine.noRun, engine.step). Its walk is the figure's
   * own (data.run steps, loop, fn, watch), else the held run's. It takes off the run on the board and the figure under its id.
   */
  function showRun(figure, id) {
    const spec = figure.data?.run ?? {};
    const test = spec.test ?? figure.data?.test ?? session?.facts?.example?.id ?? null;
    const key = runKey(spec.solution, test);
    const held = runs.get(key);
    if (!held) no("unbound-name", `this board holds no run of ${spec.solution} on ${test}`, { at: "data.run" });
    const walk = spec.steps ? Object.fromEntries(["steps", "loop", "fn", "watch"].filter((k) => spec[k] !== undefined).map((k) => [k, spec[k]])) : held.walk;
    let play;
    try {
      play = playRun({ ...held, walk });
    } catch (error) {
      no("bad-target", `the run of ${spec.solution} on ${test} does not replay: ${error.message}`, { at: "data.run" });
    }
    const prep = prepareStepped({ figure, session: resolveSession(), play, layout, check, room: room(), measure });
    if (prep.refuse) no(prep.refuse.code, prep.refuse.hint, sizeOf(prep.refuse));
    const off = board.filter((e) => (current && e.runKey === current.key) || e.id === id);
    const where = off.length ? originOf(off[0]) : null;
    for (const e of off) host.remove(e.id);
    board = board.filter((e) => !off.includes(e));
    current = { key, id, run: held, play, about: [], k: 0, wrong: isWrong(held) };
    const entry = steppedEntry(prep, id, "menu", where);
    board.push(entry);
    draw(entry);
    focus = id;
    effect("made", id);
    return `put up ${id}, the run of ${spec.solution} on ${test}, step 0 of ${play.last}`;
  }

  /**
   * The map is pinned once it shows whole in a lesson (figure.json engine.map); the whole-system map from its first group,
   * so it builds up a group at a time in place and never shows less.
   */
  function pin(entry) {
    if (!entry.pinned && isMap(entry) && (MAPS[entry.id] === "system" || entry.steps >= entry.plan.length)) {
      entry.pinned = true;
      inset();
    }
  }

  /** A pinned map grown through a group (all: whole); never shrunk. */
  function growMap(entry, upto) {
    if (!upto) return;
    const to = stepsUpTo(entry, upto);
    if (to > entry.steps) {
      entry.lately = [entry.steps, to];
      entry.steps = to;
    }
  }

  /** The groups a figure shows so far, in order. */
  const shownGroups = (entry) => [...new Set(entry.plan.slice(0, entry.steps).map((st) => st.group))];

  /**
   * Opens a box of the whole-system map in place when a group brings lines of its insides (a node's compartments): the box
   * shows its job, then the insides taught so far. Returns the node's id, or null.
   */
  function openFor(entry, group) {
    if (MAPS[entry.id] !== "system") return null;
    const nodes = new Set((entry.figure.network?.nodes ?? []).filter((n) => n.compartments?.length).map((n) => n.id));
    if (!nodes.size) return null;
    const parents = new Map(entry.resolved.parts.map((p) => [p.key, p.parent]));
    const nodeOf = (key) => {
      for (let k = parents.get(key), n = 0; k && n < 32; k = parents.get(k), n += 1) if (nodes.has(k)) return k;
      return null;
    };
    const id = groupKeys(entry, group).map(nodeOf).find(Boolean);
    return id ? openBox(entry, id) : null;
  }

  /** The whole-system map laid out again with one box opened in place. */
  function openBox(entry, id) {
    const groups = shownGroups(entry);
    const first = entry.plan[0]?.group;
    const figure = structuredClone(entry.figure);
    const node = figure.network.nodes.find((n) => n.id === id);
    const lines = (node.compartments ?? []).flatMap((c) => (c.lines ?? []).filter((l) => groups.includes(l.reveal ?? first)).map((l) => l.text));
    if (!lines.length) return null;
    node.note = [node.note, ...lines.map((t) => `· ${t}`)].filter(Boolean).join("\n");
    figure.title = `${node.label ?? id}, opened`;
    const steps = entry.steps;
    relay(entry, figure);
    entry.steps = steps;
    entry.opened = id;
    return id;
  }

  /** A figure whose parts are boxes of the map (of: diagram) lights those boxes on the pinned map, as far as it shows them. */
  function lightTied(entry) {
    const map = board.find((e) => e.pinned && MAPS[e.id] === "system");
    if (!map || !entry || entry === map) return;
    const tied = [...(entry.figure.network?.nodes ?? []), ...(entry.figure.sequence?.actors ?? [])].filter((n) => n.of === "diagram").map((n) => n.id);
    const shown = new Set(map.plan.slice(0, map.steps).flatMap((st) => st.keys));
    const keys = tied.filter((k) => shown.has(k));
    if (keys.length) light(map, keys);
  }

  function doAdd(args) {
    const id = args.figure ?? focus;
    let entry = id ? onBoard(id) : null;
    // A figure named that is not on the board yet: its next group is its first (cues.json add).
    const source = !entry && args.figure ? stored(id) : null;
    if (source?.refuse) no(source.refuse.code, source.refuse.hint, sizeOf(source.refuse));
    if (source) entry = { ...source, id, steps: 0, fresh: true };
    if (!entry) no("bad-target", id ? `${id} is not on the board` : "no figure is in focus to add to", { at: id ?? "" });
    // The whole map lights what an add names, rather than showing it again (figure.json engine.map).
    if (entry.pinned && (args.group || args.part)) {
      revive(entry);
      // A class map shows a stage's change for a group, and opens a class in place for a part (figure.json engine.classMap).
      if (isClassMap(entry)) {
        // add F:ID reads ID as a group (cues.json reading): a class's id that is no stage of the diagram opens that class.
        const opens = args.part ?? (!groupsOf(diagramFor(entry)).includes(args.group) && classIds(entry).has(args.group) ? args.group : null);
        const did = opens ? `opened ${openClass(entry, opens)} on the whole map` : (showChange(entry, args.group), `lit ${entry.id}:${args.group} on the whole map`);
        focus = entry.id;
        effect("shown", entry.id);
        return did;
      }
      let keys;
      const boxes = new Set((entry.figure.network?.nodes ?? []).filter((n) => n.compartments?.length).map((n) => n.id));
      if (args.group && MAPS[entry.id] === "system" && boxes.has(args.group) && !entry.plan.some((st) => st.group === args.group)) {
        // add diagram:BOX opens that box in place, as a class opens on a class map.
        plainMap(entry);
        openBox(entry, args.group);
        keys = [args.group];
      } else if (args.group) {
        growMap(entry, args.group);
        plainMap(entry);
        const opened = openFor(entry, args.group);
        keys = opened ? [opened] : groupKeys(entry, args.group);
      } else {
        keys = addressed(entry.resolved, args.part, { near: [] });
        if (keys.refuse) no(keys.refuse.code, keys.refuse.hint, { at: args.part });
      }
      light(entry, keys);
      focus = entry.id;
      effect("shown", entry.id);
      return `lit ${entry.id}:${args.group ?? args.part} on the whole map`;
    }
    let steps;
    if (args.group) steps = stepsUpTo(entry, args.group);
    else if (args.part) {
      const keys = addressed(entry.resolved, args.part, { near: [] });
      if (keys.refuse && held(entry).length) pastExamples(entry, `${id}:${args.part}`);
      if (keys.refuse) no(keys.refuse.code, keys.refuse.hint, { at: args.part });
      const at = entry.plan.findIndex((s) => s.keys.some((k) => keys.includes(k)));
      if (at < 0) no("bad-target", `${args.part} is never shown`, { at: args.part });
      steps = at + 1;
    } else {
      const next = entry.plan[entry.steps];
      if (!next && held(entry).length) pastExamples(entry, id);
      if (!next && !entry.fresh && room() === "lesson") return upAlready(entry, id);
      if (!next) no("bad-target", NOTHING_LEFT, { at: id });
      const group = entry.plan.find((s) => s.group === next.group);
      const each = entry.resolved.groups.find((g) => g.id === next.group)?.each;
      steps = each || !group ? entry.steps + 1 : lastStepOf(entry.plan, next.group) + 1;
    }
    const what = args.group ?? args.part;
    // In a lesson an add of what is up already is done: nothing changes (figure.json engine.showAdd).
    if (steps <= entry.steps && !entry.fresh && room() === "lesson") return upAlready(entry, what ? `${id}:${what}` : id);
    if (steps <= entry.steps) no("bad-target", NOTHING_LEFT, { at: what ? `${id}:${what}` : id });
    if (entry.fresh) {
      pin(put(source, id, steps, made.has(id) ? "made" : "menu"));
      effect("made", id);
      return `added to ${id}`;
    }
    revive(entry);
    entry.lately = [entry.steps, steps];
    entry.steps = steps;
    draw(entry);
    pin(entry);
    focus = entry.id;
    effect("shown", entry.id);
    return `added to ${entry.id}`;
  }

  /** An add in a lesson of what is up already: the figure is shown again and takes the focus; nothing is added. */
  function upAlready(entry, what) {
    revive(entry);
    draw(entry);
    focus = entry.id;
    effect("shown", entry.id);
    return `${what} is up already`;
  }

  /** A figure on the board takes another id, where it stands, with its marks (figure.json engine.example). */
  function rename(from, to) {
    const entry = onBoard(from);
    host.rename?.(from, to);
    entry.id = to;
    if (made.has(from)) made.set(to, made.get(from));
    for (const [key, n] of [...counts]) if (key.startsWith(`${from}\u241f`)) counts.set(`${to}${key.slice(from.length)}`, n);
    if (focus === from) focus = to;
  }

  /**
   * A figure a cue makes, in focus. Made again from other data it takes off the cue marks on it (figure.json
   * address.replace); the question's own example is kept beside another example and taken back when it is made again
   * (engine.example).
   */
  /**
   * Who holds an id a cue's named may not take (cues.json reading.named), or null: a figure on the menu, the question's example
   * or its kept copy on the board, the run view on the board or one of its figures.
   */
  function takenBy(id) {
    if (menu.has(id)) return "a figure on the menu";
    if (board.some((e) => e.id === id && e.example === "own")) return "the question's example";
    const view = current ? onBoard(current.id) : null;
    if (view && (view.id === id || (view.figure.figures ?? []).some((f) => f.id === id))) return "the run on the board";
    return null;
  }

  /** Refuses a cue whose named is an id another figure holds for the question or the run. */
  function notTaken(args) {
    const taken = args?.named ? takenBy(args.named) : null;
    if (taken) no("bad-target", `${args.named} is taken by ${taken}: name your figure otherwise`, { at: "named" });
  }

  /** A free id from base: base and -n, n from `from` on, the first no figure on the board holds and a named may take (refusal.fixes). */
  function freeId(base, from, also = []) {
    for (let n = from; ; n += 1) {
      const tail = `-${n}`;
      const id = `${base.slice(0, ID_MOST - tail.length).replace(/-+$/, "")}${tail}`;
      if (!onBoard(id) && !takenBy(id) && !also.includes(id)) return id;
    }
  }

  /**
   * The id of a note sent with no named, outside an interview (figure.json engine.notes): the note on the board with the same
   * lines and no named is that note sent again; else note, or note-2 and on, the first free, so notes pile up.
   */
  function looseNoteId(figure) {
    const same = board.find((e) => e.note && e.loose && JSON.stringify(e.figure.data) === JSON.stringify(figure.data));
    if (same) return same.id;
    return !onBoard(figure.id) && !takenBy(figure.id) ? figure.id : freeId(figure.id, 2);
  }

  /** Whether this room writes a note with no named in the notes column (cues.json rights.takes column). */
  const toColumn = (cue) => cue.verb === "note" && !cue.args?.named && (CUES.rights.takes.column ?? []).includes(room());

  /**
   * A note with no named in a lesson (figure.json engine.column): its lines go at the foot of the notes column, under the
   * heading of the tag it came in; a heading other than the last group's starts a group. The same lines as the column's
   * last are that note again. No figure is made, and the focus stays where it is.
   */
  function doColumn(cue) {
    const figure = madeFigure(cue, resolveSession());
    if (figure.refuse) no(figure.refuse.code, figure.refuse.hint, { at: figure.refuse.at });
    const given = figure.data.given;
    // A note of several lines is one line of the column, broken where its lines break.
    const lines = [(given.lines ?? [given.words]).join("\n")];
    const title = typeof heading === "string" && heading.trim() ? heading.trim() : null;
    // A line the step's group holds already, or the line just before, is that note again, case, spacing and closing marks aside.
    const same = (a) => a.toLowerCase().replace(/\s+/g, " ").replace(/[\s.,;:!?…]+$/, "").trim();
    const key = same(lines[0]);
    const before = column.flatMap((g) => g.lines).at(-1);
    let group = column[column.length - 1];
    if ((group?.title === title && group.lines.some((l) => same(l) === key)) || (before !== undefined && same(before) === key)) return "the notes hold this line already";
    if (!group || group.title !== title) column = [...column, (group = { title, lines: [] })];
    column = column.map((g) => (g === group ? { ...g, lines: [...g.lines, ...lines] } : g));
    host.column?.(column);
    return `wrote ${lines.length === 1 ? "a line" : `${lines.length} lines`} in the notes${title ? ` under ${title}` : ""}`;
  }

  /**
   * The map of a lesson (figure.json engine.map): the system figure diagram, once shown whole, stays whole. Its lit parts are
   * accented, and the page keeps it in view as an inset when another figure takes the board.
   */
  const isMap = (entry) =>
    Object.hasOwn(MAPS, entry?.id ?? "") && room() === "lesson" && entry.source === "menu" && entry.figure.network?.style === MAPS[entry.id];

  /** A pinned class map (figure.json engine.classMap). */
  const isClassMap = (entry) => Boolean(entry?.pinned) && MAPS[entry.id] === "classes";

  /** The ids of a class map's classes. */
  const classIds = (entry) => new Set((entry.figure.network?.nodes ?? []).map((n) => n.id));

  /** The class diagram a class map was made from, from the menu, or null. */
  const diagramFor = (entry) => menu.get(diagramOf(entry.id) ?? "")?.figure ?? null;

  /** Lights keys of the map (none: nothing lit), draws it and tells the page. */
  function light(entry, keys, quiet = false) {
    lighted = !quiet;
    // A step's or a class's light outlasts a point's: the point no longer has a light to give back when it fades.
    entry.pointLit = null;
    entry.lit = keys?.length ? new Set(keys) : null;
    entry.lately = null;
    draw(entry, quiet);
    inset();
  }

  /**
   * Lays a pinned class map out again from `figure` (the map with a class opened, or titled for a change), in its place, its
   * own figure and state kept; the map's own figure lays it out plain again.
   */
  function relay(entry, figure) {
    if ((entry.shape ?? entry.figure) === figure) return;
    // The map as itself, kept while it is laid out otherwise: the report tells the map, not the class opened in it.
    if (figure === entry.figure) {
      Object.assign(entry, entry.plain, { shape: null, plain: null, byKey: null, joined: null });
      return;
    }
    const prep = prepare(figure);
    if (prep.refuse) no(prep.refuse.code, prep.refuse.hint, sizeOf(prep.refuse));
    const plain = entry.plain ?? { resolved: entry.resolved, laid: entry.laid, plan: entry.plan, steps: entry.steps };
    Object.assign(entry, { plain, shape: figure, resolved: prep.resolved, laid: prep.laid, plan: prep.plan, steps: prep.plan.length, byKey: null, joined: null });
  }

  /** A class map back to plain: no change shown and no class open. */
  function plainMap(entry) {
    if (!isClassMap(entry) && !entry.opened) return;
    const steps = entry.steps;
    entry.change = null;
    entry.opened = null;
    relay(entry, entry.figure);
    // A whole-system map keeps what it grew to while a box was open.
    entry.steps = Math.max(entry.steps, steps);
  }

  /**
   * A stage's change on a class map (engine.classMap): the classes the group touched lit, tagged with what each gains or new,
   * the rest faded. Any group of the class diagram is a stage here, also one that adds only members, which the map itself
   * leaves out. The furthest group shown so far is what a class opens with.
   */
  function showChange(entry, group) {
    const diagram = diagramFor(entry);
    const groups = groupsOf(diagram);
    if (!groups.includes(group)) no("bad-target", `${entry.id} has no group ${group}; it has ${groups.join(", ") || "none"}`, { at: `${entry.id}:${group}` });
    entry.taught = Math.max(entry.taught ?? 0, groups.indexOf(group));
    entry.opened = null;
    relay(entry, changeFigure(entry.figure, diagram, group));
    const change = stageChange(diagram, group);
    entry.change = groups.indexOf(group) > 0 ? change : null;
    light(entry, change.lit);
  }

  /**
   * One class of a class map opened in place (engine.classMap): its members of the groups taught so far, every other class a
   * name. Returns the class's name.
   */
  function openClass(entry, part) {
    const keys = addressed(entry.resolved, part, { near: [] });
    if (keys.refuse) no(keys.refuse.code, keys.refuse.hint, { at: part });
    const parents = new Map(entry.resolved.parts.map((p) => [p.key, p.parent]));
    const nodes = classIds(entry);
    const classOf = (key) => {
      for (let k = key, n = 0; k && n < 32; k = parents.get(k), n += 1) if (nodes.has(k)) return k;
      return null;
    };
    const id = keys.map(classOf).find(Boolean);
    if (!id) no("bad-target", `${part} is no class of ${entry.id}; name a class, as ${[...nodes][0]}`, { at: part });
    const diagram = diagramFor(entry);
    const taught = new Set(groupsOf(diagram).slice(0, (entry.taught ?? 0) + 1));
    const figure = openedFigure(entry.figure, diagram, id, taught);
    if (!figure) no("bad-target", `${entry.id}'s class diagram has no class ${id}`, { at: part });
    entry.change = null;
    relay(entry, figure);
    entry.opened = id;
    light(entry, [id]);
    return entry.figure.network.nodes.find((n) => n.id === id)?.label ?? id;
  }

  /** The keys a group of a figure brings in: its steps' keys. */
  const groupKeys = (entry, group) => entry.plan.filter((st) => st.group === group).flatMap((st) => st.keys);

  /** The page's inset of the map: which figure, and what is lit in words; null when no map stands. */
  function inset() {
    const entry = board.find((e) => e.pinned);
    if (!entry) return host.inset?.(null);
    const keys = [...(entry.lit ?? [])];
    const names = (entry.figure.network?.nodes ?? []).filter((n) => keys.includes(n.id) && n.label).map((n) => n.label);
    host.inset?.({ figure: entry.id, title: entry.figure.title ?? entry.id, keys, lit: names.length ? names.join(", ") : null });
  }

  /**
   * A note's own numbers (figure.json engine.note): refused with bad-number when a sum written out is wrong, the note corrects
   * itself, or it gives a variable of the run on the board a number other than its value at the run's step now.
   */
  function noteHolds(cue) {
    const onRun = current && onBoard(current.id);
    const values = onRun ? nowValues(current.play, current.k, current.about) : new Map();
    const where = onRun ? `at step ${current.k} of ${current.play.last} of the run` : "";
    const wrong = checkNote(cue.args?.words, values, where);
    if (wrong) no(wrong.code, wrong.hint, { at: "words" });
  }

  function doMade(cue) {
    if (cue.verb === "note") noteHolds(cue);
    if (toColumn(cue)) return doColumn(cue);
    notTaken(cue.args);
    const figure = madeFigure(cue, resolveSession());
    if (figure.refuse) no(figure.refuse.code, figure.refuse.hint, { at: figure.refuse.at });
    const loose = cue.verb === "note" && !cue.args?.named && CUES.rights.takes.piles.includes(room());
    if (loose) figure.id = looseNoteId(figure);
    const prep = prepare(figure);
    if (prep.refuse) no(prep.refuse.code, prep.refuse.hint, sizeOf(prep.refuse));
    const id = figure.id;
    const args = cue.args ?? {};
    const sets = args.sets ?? [];
    // A note belongs to the figure in focus when it is sent and leaves the focus there (figure.json engine.note).
    const owner = cue.verb === "note" && focus !== null && focus !== id && onBoard(focus) ? focus : null;
    // A put that names its figure stands beside any figure of its name (figure.json engine.example).
    const name = cue.verb === "see" && (args.scope ?? "in") === "in" ? args.name : cue.verb === "put" && sets.length === 1 && !args.named ? sets[0].name : null;
    const kind = exampleKind(cue.verb, name, figure.data?.given ?? {}, session?.facts ?? {});
    // The cue that would keep both figures, should this one replace a figure of its id: tried now, on the board before the cue
    // (figure.json refusal.fixes keep).
    let keepBoth = null;
    if (["see", "put"].includes(cue.verb) && !args.named && !fixing && onBoard(id)) {
      const named = freeId(id, 2);
      const candidate = { verb: cue.verb, text: `${cue.text} named ${named}`, args: { ...args, named } };
      if (works([candidate])) keepBoth = { fix: { cue: candidate.text, sure: false } };
    }
    const kept = keptId(id);
    const said = [];
    let old = onBoard(id);
    // Another example with nothing on the board holding the question's example of that name (cleared, or never shown):
    // the question's example goes up again first, as see draws it, under the kept id, and the new figure stands beside it.
    if (kind === "other" && old?.example !== "own" && !onBoard(kept)) {
      const own = madeFigure({ verb: "see", args: { name, scope: "in", ...(args.view ? { view: args.view } : {}) } }, resolveSession());
      const ownPrep = own.refuse ? null : prepare(own);
      if (ownPrep && !ownPrep.refuse) {
        made.set(kept, ownPrep);
        Object.assign(put(ownPrep, kept, ownPrep.plan.length, "made", true), { example: "own", of: [name] });
        said.push(`the question's example is back as ${kept}`);
        effect("made", kept, { reason: "example" });
      }
    }
    if (kind === "other" && old?.example === "own") {
      if (onBoard(kept)) doClear({ figure: kept }, "example");
      rename(id, kept);
      effect("renamed", kept, { id, reason: "example" });
      said.push(`the question's example stays as ${kept}`);
    } else if (kind === "own" && onBoard(kept) && old?.example !== "own") {
      if (old) {
        doClear({ figure: id }, "example");
        said.push(`took off ${id}, the other example`);
      }
      rename(kept, id);
      effect("renamed", id, { id: kept, reason: "example" });
    }
    old = onBoard(id);
    // At most marks.notes notes sent with no named stand: one more takes off the oldest (figure.json engine.notes).
    if (loose && !old) {
      const notes = board.filter((e) => e.note && e.loose);
      if (notes.length >= FIGURE.marks.notes) {
        doClear({ figure: notes[0].id }, "most");
        said.push(`took off ${notes[0].id}, the oldest note`);
      }
    }
    const keep = !old || JSON.stringify(old.figure) === JSON.stringify(figure);
    const off = keep ? [] : old.marks.filter((m) => !m.stored).map((m) => m.id);
    made.set(id, prep);
    // A note sent again with another figure in focus moves under that one: its old place is let go.
    if (cue.verb === "note" && old && old.owner !== owner) {
      host.remove(id);
      old.origin = host.place(id, prep.laid.width, prep.laid.height, ...(owner ? [{ under: owner, inner: prep.laid.inner }] : []));
      if (old.note && (old.owner ?? null) !== owner) effect("moved", id);
    }
    const parts = old && !keep ? valueCount(old) : 0;
    const before = focus;
    // A put written part by part goes up showing its first part (figure.json reveal.made).
    const entry = put(prep, id, args.parts ? Math.min(1, prep.plan.length) : prep.plan.length, "made", keep, owner);
    entry.example = kind;
    // The inputs a see or a put drew, which a run of them takes off (figure.json engine.run).
    entry.of = cue.verb === "see" && (args.scope ?? "in") === "in" ? [args.name] : cue.verb === "put" && !args.named ? sets.map((s) => s.name) : [];
    if (cue.verb === "note") {
      Object.assign(entry, { note: true, owner, touched: heard + 1, loose });
      if (owner !== null) focus = before;
    }
    if (!old) effect("made", id);
    else if (keep) effect("shown", id);
    else {
      // A figure replaced under its id is said, with the cue that would have kept both (figure.json refusal.fixes keep).
      effect("replaced", id, { parts, ...(keepBoth ?? {}) });
    }
    for (const mark of off) effect("took-off", id, { id: mark, reason: "data-changed" });
    if (off.length) said.push(`took off ${off.join(", ")}: its data changed`);
    return `put up ${id}${said.map((s) => `; ${s}`).join("")}`;
  }

  function doMark(cue) {
    const { verb, args } = cue;
    const spec = KINDS[verb];
    const longest = FIGURE.marks[verb]?.text;
    if (args.words !== undefined && typeof longest === "number" && [...args.words].length > longest) no("too-long", `a ${verb} holds at most ${longest} characters`);
    const addresses = fromZero(verb === "bracket" || verb === "arrow" ? [args.from] : Array.isArray(args.where) ? args.where : [args.where]);
    if (addresses.length > spec.targets) no("bad-mark", `a ${verb} takes at most ${spec.targets} targets`);
    const found = addresses.map(findAny);
    if (found.some((f) => f.learner)) no("bad-mark", "a mark can't be set on the learner's own words", { at: addresses[0] });
    const entry = found[0].entry;
    if (found.some((f) => f.entry !== entry)) no("bad-mark", "a mark's targets are on one figure", { at: addresses[0] });
    found.forEach((f, i) => onViewOnly(entry, f.keys, addresses[i], true));
    let to;
    let toKeys = [];
    let across = null;
    if (spec.to) {
      const end = findAny(args.to);
      // An arrow may join two figures on the board; the board routes it between them (figure.json marks.arrow).
      if (end.learner || (end.entry !== entry && verb !== "arrow")) no("bad-mark", `a ${verb}'s two ends are on one figure; an arrow may join two figures on the board`, { at: args.to });
      if (end.entry !== entry) across = end.entry;
      onViewOnly(end.entry, end.keys, args.to, true);
      to = end.stored ?? (across && figureOf(args.to) !== across.id ? args.to : targetOf(args.to));
      toKeys = end.keys;
    }
    // An address that holds @name is kept as {{run.name}}, so the mark follows the run (address.targets.live).
    const at = addresses.map((a, i) => found[i].stored ?? (figureOf(a) === entry.id ? targetOf(a) : a));
    const taken = new Set(entry.marks.map((m) => m.id));
    // An address with @name is reported as the mark keeps it, {{run.name}} (address.targets.live).
    const mark = { kind: verb, at, written: addresses.map((a, i) => (found[i].stored !== undefined ? a.replace(LIVE, "{{run.$1}}") : a)), stored: false, touched: heard + 1 };
    if (to !== undefined) {
      mark.to = to;
      mark.writtenTo = args.to.replace(LIVE, "{{run.$1}}");
    }
    if (across) mark.toFigure = across.id;
    if (args.words !== undefined) mark.words = args.words;
    if (args.tone) mark.tone = args.tone;
    else if (verb === "highlight") mark.tone = "accent";
    // A cue never replaces a mark written with its figure (figure.json marks.about): named with such a mark's id it is
    // refused, and a default id that is one takes -2, -3 and on.
    const written = new Set(entry.marks.filter((m) => m.stored).map((m) => m.id));
    if (args.named && written.has(args.named)) no("bad-mark", `${args.named} is a mark written with ${entry.id}, and a cue never replaces it: name yours otherwise`, { at: addresses[0] });
    mark.id = args.named ?? (verb === "pointer" || verb === "highlight" ? idFor({ kind: verb, text: args.words, tone: args.tone }, new Set()) : countedId(entry.id, verb, taken));
    if (!args.named && written.has(mark.id)) {
      let n = 2;
      while (written.has(`${mark.id}-${n}`.slice(0, 32))) n += 1;
      mark.id = `${mark.id}-${n}`.slice(0, 32);
    }
    const before = entry.marks;
    /** Sets a mark on the figure and draws it: what it took off, and the placer's refusal of it, if any. */
    const tryMark = (m) => {
      let { marks, gone } = setMark(before, m);
      const reasons = gone.map(() => "keeps");
      const why = gone.length ? [`a figure keeps ${KINDS[m.kind].keeps} ${m.kind}s`] : [];
      const most = limitOf("marks", room());
      while (most && marks.length > most) {
        const oldest = marks.find((x) => !x.stored && x !== m);
        if (!oldest) break;
        marks = marks.filter((x) => x !== oldest);
        gone.push(oldest.id);
        reasons.push("most");
        if (why.length < 2) why.push(`a figure holds ${most} marks`);
      }
      entry.marks = marks;
      return { mark: m, gone, reasons, why, mine: draw(entry).find((r) => r.id === m.id) };
    };
    let set = tryMark(mark);
    // A callout or an arrow with no room near its target falls back by rule (figure.json marks.fallback): a callout to a
    // pointer with its words cut to a pointer's, an arrow to a straight line, and either to a point.
    let became = null;
    if (set.mine && (set.mine.code ?? "too-big") === "too-big" && !across && (verb === "callout" || verb === "arrow")) {
      const alt = verb === "callout" ? pointerOf(mark, written) : { ...mark, straight: true };
      entry.marks = before;
      const second = tryMark(alt);
      if (!second.mine) [set, became] = [second, verb === "callout" ? "pointer" : "line"];
      else {
        entry.marks = before;
        draw(entry);
        doPoint({ where: addresses });
        focus = entry.id;
        effect("fallback", entry.id, { became: "point", reason: "too-big" });
        return `no room near ${addresses[0]} for the ${verb}: pointed at it instead`;
      }
    }
    if (set.mine) {
      entry.marks = before;
      draw(entry);
      no(set.mine.code ?? "too-big", set.mine.hint ?? "the mark does not fit beside the figure");
    }
    const placed = set.mark;
    const wasThere = before.some((m) => !m.stored && m.id === placed.id);
    const { gone, reasons, why } = set;
    // The marks this cue reaches are in use, and age from now (figure.json marks.ageing).
    found.forEach((f, i) => touch(entry, f.keys, addresses[i]));
    if (spec.to && !across) touch(entry, toKeys, args.to);
    focus = entry.id;
    if (became) effect("fallback", entry.id, { id: placed.id, became, reason: "too-big" });
    effect(wasThere ? "moved" : "marked", entry.id, { id: placed.id });
    gone.forEach((id, i) => id !== placed.id && effect("took-off", entry.id, { id, reason: reasons[i] }));
    // A mark taken off to make room is said, never dropped silently.
    const off = gone.filter((id) => id !== placed.id);
    const instead = became ? `no room near ${addresses[0]} for the ${verb}, so ` : "";
    return `${instead}${placed.kind} ${placed.id} on ${entry.id}${became === "line" ? ", straight" : ""}${off.length ? `; took off ${off.join(", ")}: ${why.join(", and ")}` : ""}`;
  }

  /**
   * A callout as a pointer (figure.json marks.fallback): its words cut to a pointer's, at a space where one falls within
   * them, and the pointer's id, its words, passing an id written with the figure.
   */
  function pointerOf(mark, written) {
    const most = FIGURE.marks.pointer.text;
    const chars = [...mark.words];
    let words = chars.slice(0, most).join("");
    if (chars.length > most) {
      const cut = words.lastIndexOf(" ");
      if (cut > 0) words = words.slice(0, cut);
    }
    words = words.trim() || chars.slice(0, most).join("");
    let id = idFor({ kind: "pointer", text: words, tone: mark.tone }, new Set());
    for (let n = 2; written.has(id); n += 1) id = `${id}-${n}`.slice(0, 32);
    const { tone, ...rest } = mark;
    return { ...rest, ...(tone ? { tone } : {}), kind: "pointer", id, words };
  }

  /**
   * The id of a mark of a kind that adds up (figure.json marks.count): its kind and one more than the last number that kind
   * took on this figure in the session, passing any id taken, so a name a mark had is never given to another.
   */
  function countedId(figureId, kind, taken) {
    const key = `${figureId}␟${kind}`;
    let n = (counts.get(key) ?? 0) + 1;
    while (taken.has(`${kind}-${n}`)) n += 1;
    counts.set(key, n);
    return `${kind}-${n}`;
  }

  function doUnmark(args) {
    const id = args.figure ?? focus;
    const entry = id ? onBoard(id) : null;
    if (!entry) no("bad-target", id ? `${id} is not on the board` : "no figure is in focus", { at: id ?? "" });
    if (args.mark) {
      if (!entry.marks.some((m) => m.id === args.mark && !m.stored)) no("bad-target", `${id} has no mark ${args.mark} made in this session`, { at: `${id}:${args.mark}` });
      entry.marks = entry.marks.filter((m) => m.stored || m.id !== args.mark);
      effect("unmarked", entry.id, { id: args.mark });
    } else {
      for (const m of entry.marks) if (!m.stored) effect("unmarked", entry.id, { id: m.id });
      entry.marks = entry.marks.filter((m) => m.stored);
    }
    // unmark leaves the focus where it is: the focus is the figure last shown, added to, stepped or marked (cues.json reading.focus).
    draw(entry);
    return `unmarked ${id}`;
  }

  /** clear, or with why a figure the engine takes off for that reason (a took-off effect, not cleared). */
  function doClear(args, why = null) {
    // A bare clear keeps a lesson's whole map; clear diagram takes it off (figure.json engine.map).
    const ids = args.figure ? [args.figure] : board.filter((f) => !f.pinned).map((f) => f.id);
    if (args.figure && !onBoard(args.figure)) no("bad-target", `${args.figure} is not on the board`, { at: args.figure });
    // A clear of the run view takes the run off (figure.json engine.run), with the figures see drew of it (steps.view see).
    const gone = args.figure && current && ids.includes(current.id) ? board.filter((e) => e.runKey === current.key && !ids.includes(e.id)).map((e) => e.id) : [];
    const off = [...ids, ...gone];
    for (const id of off) host.remove(id);
    const unpinned = board.some((f) => f.pinned && off.includes(f.id));
    board = board.filter((f) => !off.includes(f.id));
    if (unpinned) inset();
    if (off.includes(focus)) focus = null; // nothing takes the focus by itself, so a bare address can't land on another figure
    if (current && ids.includes(current.id)) current = null;
    for (const id of ids) effect(why ? "took-off" : "cleared", id, why ? { reason: why } : {});
    for (const id of gone) effect("took-off", id, { reason: "run" });
    if (gone.length) return `cleared ${ids.join(", ")}; took off ${gone.join(", ")}`;
    return ids.length ? `cleared ${ids.join(", ")}` : "the board was clear";
  }

  /**
   * The keys of an address that are on view, or a refusal naming the group that shows them (figure.json address.shown).
   * every: refused when any key is off view, as a mark's are; else when none is on view, as a point's are.
   */
  function onViewOnly(entry, keys, address, every) {
    const keysNow = shownKeys(entry);
    entry.byKey ??= new Map(entry.resolved.parts.map((p) => [p.key, p]));
    const on = keys.filter((k) => onView(entry, keysNow, k));
    const off = keys.filter((k) => !on.includes(k));
    if (off.length && (every || !on.length)) {
      const step = entry.plan.find((s) => s.keys.includes(off[0]));
      const group = step ? entry.resolved.groups.find((g) => g.id === step.group) : null;
      const shows = group ? `; add ${entry.id}:${group.id}${group.label ? ` (${group.label})` : ""} shows it` : "";
      no("bad-target", `${address} is not shown yet${shows}`, { at: address, ...(group ? { shows: [entry.id, group.id] } : {}) });
    }
    return on;
  }

  /** Whether an address names a figure whole: all, or the figure's own id where no part answers to it (address.targets). */
  function wholeOf(entry, address) {
    const target = targetOf(address);
    return target === "all" || (target === entry.id && !entry.resolved.parts.some((p) => p.key === target || p.names.includes(target)));
  }

  /**
   * Where the laser goes for a part named whole: its head when it has one (a box of compartments, an actor), else its box.
   * all is one target, the figure on view without its titles.
   */
  function aimsOf(entry, keys, address) {
    const parts = (entry.drawn ?? entry.laid).parts ?? {};
    if (wholeOf(entry, address)) {
      const kinds = new Map(entry.resolved.parts.map((p) => [p.key, p.kind]));
      const body = keys.filter((k) => kinds.get(k) !== "title" && parts[k]).map((k) => parts[k].box);
      const [x0, y0] = [Math.min(...body.map((b) => b[0])), Math.min(...body.map((b) => b[1]))];
      return body.length ? [[x0, y0, Math.max(...body.map((b) => b[0] + b[2])) - x0, Math.max(...body.map((b) => b[1] + b[3])) - y0]] : [];
    }
    return keys.filter((k) => parts[k]).map((k) => parts[k].head ?? parts[k].box);
  }

  /**
   * The cue marks of a figure that an address reaches, a part they are on, are touched: they don't age (figure.json
   * marks.ageing). all reaches none.
   */
  function touch(entry, keys, address, now = heard + 1) {
    // A cue whose address is on a note touches it (figure.json engine.note).
    if (entry.note) entry.touched = now;
    if (wholeOf(entry, address) || !keys.length) return;
    const ends = new Map(resolvedMarks(entry).map((m) => [m.id, new Set([...m.targets.flat(), ...(m.to ?? [])])]));
    entry.byKey ??= new Map(entry.resolved.parts.map((p) => [p.key, p]));
    // A part the mark is on, or inside one.
    const covered = (key, on) => {
      const seen = new Set();
      for (let k = key; k && !seen.has(k); k = entry.byKey.get(k)?.parent) {
        if (on.has(k)) return true;
        seen.add(k);
      }
      return false;
    };
    for (const mark of entry.marks) {
      const on = ends.get(mark.id);
      if (!mark.stored && on?.size && keys.every((k) => covered(k, on))) mark.touched = now;
    }
  }

  /** A refused cue's address still touches the marks it reaches, read as the cue would read it, if it can be (marks.ageing). */
  function aim(address, now = heard + 1) {
    let got;
    try {
      got = findAny(address);
    } catch {
      return;
    }
    if (got.entry) touch(got.entry, got.keys, address, now);
  }

  /** The addresses a cue names: a point's or a mark's targets and its far end. */
  const addressesOf = (cue) => {
    const args = cue?.args ?? {};
    const where = Array.isArray(args.where) ? args.where : typeof args.where === "string" ? [args.where] : [];
    return [...where, ...["from", "to"].map((k) => args[k]).filter((a) => typeof a === "string")];
  };

  /**
   * What the last point left fades, on every figure (cues.json verbs.point): its soft tint off, and a map it lit back to the
   * light it had before. At the next point and when the host hears the line's end (reply).
   */
  function fadePoints() {
    for (const entry of board) {
      if (entry.pointed?.length) {
        entry.pointed = null;
        draw(entry, true);
      }
      if (entry.pinned && entry.pointLit) {
        const { lit: before, lately } = entry.pointLit;
        entry.pointLit = null;
        entry.lit = before;
        entry.lately = lately;
        draw(entry, true);
        inset();
      }
    }
  }

  function doPoint(args) {
    const boxes = [];
    const lit = new Map();
    const tinted = new Map();
    const where = fromZero(args.where ?? []);
    for (const address of where) {
      const { entry, keys, learner } = findAny(address);
      if (learner) continue;
      const origin = originOf(entry);
      const on = onViewOnly(entry, keys, address, false);
      touch(entry, on, address);
      const whole = wholeOf(entry, address);
      // A point at the whole map lights what it points at (figure.json engine.map); on any other figure it leaves a soft
      // tint on the part until the next point or the line's end. A note and the figure whole take none.
      if (entry.pinned && !whole) lit.set(entry, [...(lit.get(entry) ?? []), ...on]);
      else if (!entry.pinned && !entry.note && !whole) tinted.set(entry, [...(tinted.get(entry) ?? []), ...on]);
      for (const [x, y, w, h] of aimsOf(entry, on, address)) boxes.push([x + origin.x, y + origin.y, w, h]);
    }
    // Every address found: what the last point left fades now, so a refused point leaves it as it was.
    fadePoints();
    for (const [entry, keys] of lit) {
      const before = { lit: entry.lit, lately: entry.lately };
      // A point on a class map lights what it points at in place of a stage's change; a class opened stays open.
      if (isClassMap(entry) && entry.change) {
        entry.change = null;
        relay(entry, entry.opened ? entry.shape : entry.figure);
      }
      // Lit in place and quietly: the page never moves the view to the map for a point. It counts as this tag's light all the
      // same, so a new step doesn't darken it at the tag's end (engine.map).
      light(entry, keys, true);
      lighted = true;
      entry.pointLit = before;
    }
    for (const [entry, keys] of tinted) {
      entry.pointed = [...new Set(keys)];
      draw(entry, true);
    }
    if (boxes.length) host.laser(boxes);
    return `pointed at ${boxes.length}`;
  }

  /**
   * Addresses of messages counted from 0 (figure.json tokens.target): a cue whose addresses name #0 counts its messages from
   * 0, as places are counted, so #0 is the first message, #1 the second. Others are as written, the first #1.
   */
  function fromZero(addresses) {
    if (!addresses.some((a) => typeof a === "string" && /(?:^|:)#0$/.test(a))) return addresses;
    return addresses.map((a) => (typeof a === "string" ? a.replace(/(^|:)#(\d+)$/, (_, pre, n) => `${pre}#${Number(n) + 1}`) : a));
  }

  /** run's solution and test: the reader's args, else the cue's own words (cues.json run). */
  function runArgs(cue) {
    const words = /^run\s+(\S+)(?:\s+on\s+(\S+))?\s*$/.exec(cue.text ?? "") ?? [];
    return { solution: cue.args?.solution ?? words[1] ?? null, test: cue.args?.test ?? words[2] ?? null };
  }

  /** step's target: next, a number, back or end (cues.json step). */
  function stepArg(cue) {
    if (cue.args?.to !== undefined) return cue.args.to;
    const word = /^step(?:\s+(\S+))?\s*$/.exec(cue.text ?? "")?.[1];
    if (word === undefined) return "next";
    return /^(?:0|[1-9][0-9]*)$/.test(word) ? Number(word) : word;
  }

  /** The stored marks of a figure at a step, as an entry keeps them. */
  const storedMarks = (resolved) =>
    resolved.marks.flatMap((m) => {
      const base = { ...m, stored: true, toTargets: m.to, storedHidden: m.hidden, ...(m.group !== undefined ? { group: m.group } : {}) };
      if (!m.kept?.length) return [base];
      // A kept mark is drawn on what it names now and on what it named before (steps.keep): a kind of many targets as
      // one mark on them all, any other once more for each earlier step, those copies drawn but not reported.
      if ((KINDS[m.kind]?.targets ?? 1) > 1) {
        const targets = m.targets.map((keys, i) => [...new Set([...keys, ...m.kept.flatMap((k) => k.targets[i] ?? [])])]);
        return [{ ...base, targets }];
      }
      const now = m.targets.some((t) => t.length) ? [{ ...base }] : [{ ...base, storedHidden: true }];
      return [...now, ...m.kept.map((k, n) => ({ ...base, id: `${m.id}-kept-${n + 1}`, targets: k.targets, toTargets: k.to ?? m.to, ...(k.words !== undefined ? { words: k.words } : {}), storedHidden: false, copy: true }))];
    });

  /** Whether the run on the board's solution is a wrong idea (board.schema.json facts.runs wrong). */
  function isWrong(run) {
    const facts = session?.facts ?? {};
    if ((facts.runs ?? []).some((r) => r && r.solution === run.solution && r.test === run.test && r.wrong === true)) return true;
    return (facts.wrong ?? []).some((w) => w === run.solution || w?.id === run.solution);
  }

  /**
   * The run on the board moves to step t: its scene is drawn at that step from the layout of every step, its stored marks
   * read again, and the teacher's marks that follow the run touched (figure.json marks.ageing). Figures whose cue marks
   * follow the run are drawn again too.
   */
  function setStep(t) {
    current.k = t;
    // The run view and every figure see drew of the run move with it (steps.view see).
    const bound = board.filter((e) => e.stepped && e.runKey === current.key);
    for (const entry of bound) {
      entry.k = t;
      const resolved = entry.stepped.steps[t];
      Object.assign(entry, { resolved, plan: revealPlan(resolved), byKey: null, joined: null });
      entry.steps = entry.plan.length;
      entry.marks = [...storedMarks(resolved), ...entry.marks.filter((m) => !m.stored)];
      if (entry.id === current.id) for (const m of entry.marks) if (!m.stored && [...(m.at ?? []), m.to].some(follows)) m.touched = heard + 1;
      revive(entry);
      draw(entry);
    }
    for (const other of board) if (!bound.includes(other) && other.marks.some((m) => !m.stored && [...(m.at ?? []), m.to].some(follows))) draw(other);
  }

  /**
   * Whether a see draws a variable of the run on the board: run.name, or a bare name that is no argument or table of the
   * test in view (cues.json reading.data). With no run on board, see refuses it as before.
   */
  function seesRun(args) {
    if (!current || !onBoard(current.id)) return false;
    if (args.scope === "run") return true;
    if (args.scope !== null && args.scope !== undefined) return false;
    const example = session?.facts?.example ?? {};
    return !Object.hasOwn(example.args ?? {}, args.name) && !Object.hasOwn(example.tables ?? {}, args.name);
  }

  /** A figure of the run on the board laid out over every step, at the run's step, as an entry of the board. */
  function steppedEntry(prep, id, source, at = null) {
    const resolved = prep.steps[current?.k ?? 0] ?? prep.steps[0];
    const plan = revealPlan(resolved);
    return {
      id,
      source,
      figure: prep.figure,
      resolved,
      laid: prep.laid,
      plan,
      steps: plan.length,
      marks: storedMarks(resolved),
      hidden: new Set(),
      markItems: [],
      stepped: prep,
      k: current?.k ?? 0,
      runKey: current?.key,
      origin: host.place(id, prep.laid.width, prep.laid.height, at ? { at } : {}),
    };
  }

  /**
   * see run.name, or a bare name no argument has, with a run on the board (steps.view see): the variable drawn by rule,
   * laid out over every step of the run and moving with it, under the id see gives it.
   */
  function doSeeRun(cue) {
    const args = cue.args ?? {};
    notTaken(args);
    const fid = args.named ?? idFromName(args.name);
    const figure = runVariableFigure(current.run, current.play, args.name, fid);
    if (figure.refuse) no(figure.refuse.code, figure.refuse.hint, { at: figure.refuse.at });
    const prep = prepareStepped({ figure, session: resolveSession(), play: current.play, layout, check, room: room(), measure });
    if (prep.refuse) no(prep.refuse.code, prep.refuse.hint, sizeOf(prep.refuse));
    const old = onBoard(fid);
    if (old) {
      host.remove(fid);
      board = board.filter((e) => e !== old);
    }
    const entry = steppedEntry(prep, fid, "made");
    const same = old && JSON.stringify(old.figure) === JSON.stringify(figure);
    entry.marks.push(...(same ? old.marks.filter((m) => !m.stored) : []));
    board.push(entry);
    draw(entry);
    focus = fid;
    effect(!old ? "made" : same ? "shown" : "replaced", fid, old && !same ? { parts: valueCount(old) } : {});
    return `drew ${fid}`;
  }

  /**
   * run s on t (figure.json engine.run): the run view of a run the page holds, made by rule and laid out over every step,
   * opened at its start and in focus. It takes off the run on the board, every see or put of a parameter it shows (a figure of its own or an item of its card) and
   * every figure under its id or a figure's of it, and stands where the first of those stood.
   */
  function doRun(cue) {
    const args = runArgs(cue);
    // Without on, run yours is the held run of yours on the test the app recorded it on: the one not on given, else the one
    // on given (engine.run).
    const bare = args.solution === YOURS && !args.test;
    const mine = bare ? [...runs.values()].filter((r) => r.solution === YOURS) : [];
    const mineHeld = mine.find((r) => r.test !== GIVEN) ?? mine[0] ?? null;
    const test = args.test ?? mineHeld?.test ?? session?.facts?.example?.id ?? null;
    const key = runKey(args.solution, test);
    const held = bare ? mineHeld : runs.get(key);
    if (!held) {
      const list = [...runs.values()].map((r) => `${r.solution} on ${r.test}`);
      const what = bare ? "no run of yours is held" : `no run of ${args.solution} on ${test} is held`;
      no("bad-target", list.length ? `${what}; the runs are ${list.join(", ")}` : "this page holds no run", { at: bare ? YOURS : `${args.solution} on ${test}` });
    }
    return putRun(key, held, 0);
  }

  /** Whether a run is the one on the board, the very run the page holds under its key (a trace call may have replaced it). */
  const isCurrent = (key, held) => current?.key === key && current.run === held && onBoard(current.id);

  /**
   * Puts up the run view of a held run at step `at`, in focus, by engine.run's rules; the run already on the board goes to that
   * step and keeps its marks. Returns what the cue did.
   */
  function putRun(key, held, at) {
    const { solution, test } = held;
    // run of the run already on the board goes back to its start and keeps its marks; try takes it to its end.
    if (isCurrent(key, held)) {
      const k = at === "end" ? current.play.last : 0;
      setStep(k);
      focus = current.id;
      effect("stepped", current.id, { step: k });
      return k === 0 ? `${current.id} is back at its start, step 0 of ${current.play.last}` : `${current.id} is at its end, step ${k} of ${k}`;
    }
    let play;
    try {
      play = playRun(held);
    } catch (error) {
      no("bad-target", `the run of ${solution} on ${test} does not replay: ${error.message}`, { at: solution });
    }
    const k = at === "end" ? play.last : 0;
    const view = runView(held, play, session?.facts ?? {}, room());
    // Refused for a limit, the last figure goes and the rule tries again, down to the parameters' figures (steps.view refused).
    const made = prepareRunView({ view, session: resolveSession(), play, layout, check, room: room(), measure });
    if (made.refuse) no(made.refuse.code, `the run of ${solution} on ${test} can't be drawn: ${made.refuse.hint}`, sizeOf(made.refuse));
    const { prep, about: list, dropped } = made;
    const figure = prep.figure;
    // A parameter is shown as a figure of its own or as an item of the variables card.
    const params = new Set((session?.facts?.params ?? []).map((p) => p.name));
    const shows = new Set([
      ...list.filter((f) => f.role === "param").map((f) => f.name),
      ...list.filter((f) => f.role === "card").flatMap((f) => f.items ?? []).filter((n) => params.has(n)),
    ]);
    const ids = new Set([figure.id, ...(figure.figures ?? []).map((f) => f.id)]);
    // The run on the board goes with the figures see drew of it; so do see and put figures of what this run shows.
    const off = board.filter((e) => (current && e.runKey === current.key) || (e.of ?? []).some((n) => shows.has(n)) || ids.has(e.id));
    const where = off.length ? originOf(off[0]) : null;
    for (const e of off) host.remove(e.id);
    board = board.filter((e) => !off.includes(e));
    current = { key, id: figure.id, run: held, play, about: list, k, wrong: isWrong(held) };
    const entry = steppedEntry(prep, figure.id, "run", where);
    board.push(entry);
    draw(entry);
    focus = figure.id;
    for (const e of off) effect("took-off", e.id, { reason: "run" });
    effect("made", figure.id);
    for (const name of dropped) effect("left-out", name, { reason: "too-big" });
    const said = [];
    if (off.length) said.push(`took off ${off.map((e) => e.id).join(", ")}`);
    if (dropped.length) said.push(`left out ${dropped.join(", ")}: the board can't hold them`);
    return `put up the run ${figure.id}, step ${k} of ${play.last}${said.map((s) => `; ${s}`).join("")}`;
  }

  /** The solution try runs (engine.try): the run on the board's, else the first run of facts.runs, else of the held runs, that is no wrong idea. */
  function trySolution() {
    if (current && onBoard(current.id)) return current.run.solution;
    const listed = (session?.facts?.runs ?? []).find((r) => r && typeof r.solution === "string" && r.wrong !== true && !isWrong(r));
    if (listed) return listed.solution;
    const held = [...runs.values()].find((r) => !isWrong(r));
    if (held) return held.solution;
    no("bad-target", "this page holds no run to try");
  }

  /**
   * What a try cue will run (engine.try): {solution, test, key, held, args?}. try t is the solution's run on t; try with values
   * its run on given, each value read by its parameter's type as put reads it, every parameter not named taking the argument
   * of the run on the board, else of the test in view. held says whether the page holds that very run.
   */
  function tryTarget(text) {
    const body = /^try\s+(.*\S)\s*$/.exec(text ?? "")?.[1];
    if (!body) no("bad-format", "try names a test, or values for the function's parameters");
    const solution = trySolution();
    const words = spaced(body);
    if (!words.includes("=")) {
      if (words.length !== 1) no("bad-format", "try names one test, or values as name = values");
      const key = runKey(solution, words[0]);
      return { solution, test: words[0], key, held: runs.has(key) };
    }
    const sets = trySets(words);
    const params = (session?.facts?.params ?? []).filter((p) => p && typeof p.name === "string" && p.passed !== false);
    const names = params.map((p) => p.name);
    const seen = new Set();
    for (const set of sets) {
      if (!names.includes(set.name)) no("bad-target", `${set.name} is no parameter the function is passed; it takes ${names.join(", ") || "none"}`, { at: set.name });
      if (seen.has(set.name)) no("bad-target", `${set.name} is given twice`, { at: set.name });
      seen.add(set.name);
    }
    const read = caught(() => setValues(sets, Object.fromEntries(params.map((p) => [p.name, p.type]))));
    if (read.refuse) no(read.refuse.code, read.refuse.hint, { at: read.refuse.at });
    const onBoardArgs = current && onBoard(current.id) ? current.run.args ?? {} : null;
    const example = session?.facts?.example?.args ?? {};
    const args = {};
    for (const name of names) {
      if (Object.hasOwn(read.given, name)) args[name] = read.given[name];
      else if (onBoardArgs && Object.hasOwn(onBoardArgs, name)) args[name] = structuredClone(onBoardArgs[name]);
      else if (Object.hasOwn(example, name)) args[name] = structuredClone(example[name]);
      else no("bad-target", `${name} has no value: name it in the try`, { at: name });
    }
    const key = runKey(solution, GIVEN);
    const had = runs.get(key);
    return { solution, test: GIVEN, key, held: Boolean(had) && sameJson(had.args, args), args };
  }

  /** try t, try name = values (engine.try): the run it names, put up as run puts one up, opened at its last step. */
  function doTry(cue) {
    const target = tryTarget(cue.text);
    if (!target.held) {
      const list = [...runs.values()].map((r) => `${r.solution} on ${r.test}`);
      const what = target.test === GIVEN ? `no run of ${target.solution} on those values is held` : `no run of ${target.solution} on ${target.test} is held`;
      no("bad-target", `${what}; the runs are ${list.join(", ") || "none"}`, { at: `${target.solution} on ${target.test === GIVEN ? "those values" : target.test}` });
    }
    return putRun(target.key, runs.get(target.key), "end");
  }

  /** step, step N, step back, step end (figure.json engine.step). */
  function doStep(cue) {
    if (!current || !onBoard(current.id)) no("bad-target", "no run is on the board: run one first");
    const { k } = current;
    const last = current.play.last;
    const to = stepArg(cue);
    const t = to === "next" ? k + 1 : to === "back" ? k - 1 : to === "end" ? last : Number.isInteger(to) ? to : NaN;
    if (!Number.isInteger(t)) no("bad-format", "step takes a number, back or end");
    if (t < 0 || t > last) {
      const where = k === 0 ? "at its start, step 0" : k === last ? `at its end, step ${last}` : `at step ${k}`;
      no("bad-target", `the run is ${where}, and it has ${last} steps after its start`);
    }
    setStep(t);
    focus = current.id;
    effect("stepped", current.id, { step: t });
    return `step ${t} of ${last}`;
  }

  // ---- Trying a copy of the board (figure.json engine.trial, engine.atomic, refusal.fixes)

  /** A host that draws nothing and lays nothing out: it answers what the page's host knows, and keeps what a copy places. */
  function silentHost(real) {
    const placed = new Map();
    return {
      place(id, width, height, options = {}) {
        if (!placed.has(id)) placed.set(id, onBoard(id)?.origin ? { ...onBoard(id).origin } : options.at ? { ...options.at } : { x: 0, y: 0 });
        return placed.get(id);
      },
      write() {},
      remove(id) {
        placed.delete(id);
      },
      rename() {},
      laser() {},
      lastLaser: () => real.lastLaser?.() ?? null,
      learnerTexts: () => real.learnerTexts?.() ?? [],
      alive: (id) => real.alive?.(id),
    };
  }

  /**
   * The board's state copied, so cues can be tried on it with a silent host. Returns the restore: everything as it was. An
   * entry is copied with its marks, the parts of it a cue changes in place; what it shares (its figure, layout and steps) no
   * cue changes.
   */
  function snapshot() {
    const saved = { board, made, focus, through, counts, current, linked, host, fx, column, heading, stepHeading };
    board = board.map((e) => ({ ...e, marks: e.marks.map((m) => ({ ...m })) }));
    made = new Map(made);
    counts = new Map(counts);
    current = current ? { ...current } : null;
    host = silentHost(saved.host);
    return () => {
      ({ board, made, focus, through, counts, current, linked, host, fx, column, heading, stepHeading } = saved);
    };
  }

  /** Whether every cue of a fix is done on a copy of the board as it is now. */
  let fixing = false;
  function works(cues) {
    const restore = snapshot();
    const was = fixing;
    fixing = true;
    try {
      return cues.every((c) => run(c).ok);
    } finally {
      fixing = was;
      restore();
    }
  }

  /**
   * A draw cue (formats/figure.json engine.drawer): answered at once, with nothing put up. An interview never asks the drawer,
   * and a named another figure holds for the question or the run is refused as any cue's named is.
   */
  function doDraw(cue) {
    if (room() === "interview") no("no-right", "an interview never asks the drawer: show the input, or say it in words");
    const named = drawNamed(cue.text);
    notTaken({ named });
    return named ? `the drawer is asked for ${named}` : "the drawer is asked for a figure";
  }

  /**
   * The drawer's reply to a draw cue (formats/figure.json engine.drawer): checked and stamped (drawer.js), then put up under
   * named, or the drawer's id made free, showing its first group, in focus, as a figure made earlier that show and add reach.
   * Returns the draw cue's result.
   */
  function drawn({ cue, named, figure: reply, said }) {
    const outer = fx;
    fx = [];
    const text = typeof cue === "string" ? cue : "draw";
    try {
      if (named) notTaken({ named });
      const got = drawerFigure(reply, resolveSession(), said ?? null);
      if (got.refuse) no(got.refuse.code, got.refuse.hint, sizeOf(got.refuse));
      const base = got.figure.id;
      const id = named ?? (onBoard(base) || takenBy(base) ? freeId(base, 2) : base);
      const figure = id === base ? got.figure : { ...got.figure, id };
      const prep = prepare(figure);
      if (prep.refuse) no(prep.refuse.code, prep.refuse.hint, sizeOf(prep.refuse));
      const old = onBoard(id);
      const keep = !old || sameJson(old.figure, figure);
      const off = keep ? [] : old.marks.filter((m) => !m.stored).map((m) => m.id);
      const parts = old && !keep ? valueCount(old) : 0;
      made.set(id, prep);
      put(prep, id, firstGroup(prep.plan), "made", keep);
      if (!old) effect("made", id);
      else if (keep) effect("shown", id);
      else effect("replaced", id, { parts });
      for (const mark of off) effect("took-off", id, { id: mark, reason: "data-changed" });
      return { cue: text, ok: true, did: `drew ${id}${off.length ? `; took off ${off.join(", ")}: its data changed` : ""}`, effects: fx };
    } catch (error) {
      if (!(error instanceof Refused)) return { cue: text, ok: false, code: "newer-format", hint: `the board could not do this: ${error.message}` };
      const { shows, ...result } = error.result;
      return { cue: text, ok: false, ...result };
    } finally {
      fx = outer;
    }
  }

  /** The fixes the rules of figure.json refusal.fixes find for a refused cue, in rule order: [{cues, sure}]. */
  function fixesFor(cue, refusal) {
    const args = cue.args ?? {};
    const out = [];
    const facts = session?.facts ?? {};
    const example = facts.example ?? {};
    const inputs = [...Object.keys(example.args ?? {}), ...Object.keys(example.tables ?? {})];
    const inputOf = (id) => inputs.filter((name) => idFromName(name) === id);
    const see = (name) => ({ verb: "see", text: `see ${name}`, args: { scope: null, name } });
    const one = (verb, text, a) => ({ verb, text, args: a });
    // rows: one put of the name for each row.
    if (cue.verb === "put" && refusal.code === "bad-body" && (args.sets ?? []).length === 1 && !args.named && args.sets[0].rows.length > 1) {
      const { name, rows } = args.sets[0];
      const ids = [];
      for (const _ of rows) ids.push(freeId(idFromName(name), 1, ids));
      out.push({
        // With a view, grid or table would hold the rows as one figure: two readings fit.
        sure: !args.view,
        cues: rows.map((row, i) => {
          const tail = `${args.view ? ` as ${args.view}` : ""}${args.parts ? " part by part" : ""} named ${ids[i]}`;
          return one("put", `put ${name} = ${row.map(valueWord).join(" ")}${tail}`, { sets: [{ name, rows: [row] }], ...(args.view ? { view: args.view } : {}), ...(args.parts ? { parts: true } : {}), named: ids[i] });
        }),
      });
    }
    // see: the input, or the menu's figure, an address names first.
    if (refusal.code === "bad-target") {
      const named = addressesOf(cue).map((a) => (a.startsWith('"') ? null : NAMED.exec(a)?.[1] ?? null)).find(Boolean);
      if (named && !onBoard(named) && !board.some((f) => f.figure.figures?.some((inner) => inner.id === named))) {
        const names = inputOf(named);
        if (names.length === 1) out.push({ sure: true, cues: [see(names[0]), cue] });
        else if (!names.length && menu.has(named)) out.push({ sure: true, cues: [one("show", `show ${named}`, { figure: named }), cue] });
      }
    }
    // words: a bare word no part is named, read as the words of a part, with the bare words written after it (refusal.fixes words).
    const lesson = room() !== "interview";
    if (lesson && refusal.code === "bad-target" && addressesOf(cue).includes(refusal.at)) for (const fix of wordsFixes(cue, refusal.at)) out.push({ sure: true, cues: [fix] });
    // rows: a grid's bare position read as its row (refusal.fixes rows).
    if (lesson && refusal.code === "bad-target" && /^a grid has no bare position/.test(refusal.hint ?? "")) {
      const row = rowsFix(cue);
      if (row) out.push({ sure: true, cues: [row] });
    }
    // show: of an input's figure, which see draws.
    if (cue.verb === "show" && refusal.code === "bad-target" && !onBoard(args.figure) && !menu.has(args.figure)) {
      const names = inputOf(args.figure);
      if (names.length === 1) out.push({ sure: true, cues: [see(names[0])] });
    }
    // add: the group that shows a part not shown yet.
    if (refusal.code === "bad-target" && refusal.shows) {
      const [id, group] = refusal.shows;
      out.push({ sure: true, cues: [one("add", `add ${id}:${group}`, { figure: id, group }), cue] });
    }
    // apart: a mark over two figures.
    if (refusal.code === "bad-mark" && MARK_VERBS.has(cue.verb)) {
      const tail = `${args.named ? ` named ${args.named}` : ""}`;
      if (cue.verb === "bracket" && typeof args.from === "string" && typeof args.to === "string") {
        const words = args.words !== undefined ? ` ${wordsOf(args.words)}` : "";
        out.push({ sure: false, cues: [one("arrow", `arrow ${args.from} to ${args.to}${words}${tail}`, { from: args.from, to: args.to, ...(args.words !== undefined ? { words: args.words } : {}), ...(args.named ? { named: args.named } : {}) })] });
      } else if (Array.isArray(args.where) && args.where.length > 1) {
        const groups = new Map();
        for (const address of args.where) {
          let got = null;
          try {
            got = findAny(address);
          } catch {
            got = null;
          }
          if (!got?.entry) {
            groups.clear();
            break;
          }
          const id = got.entry.id;
          // A bare address is written with its figure, as the focus moves between the marks.
          const written = !address.startsWith('"') && NAMED.test(address) ? address : `${id}:${address}`;
          groups.set(id, [...(groups.get(id) ?? []), written]);
        }
        if (groups.size > 1) {
          const tone = args.tone ? ` as ${args.tone}` : "";
          // Words go on each figure's mark, or are lost on a kind that takes none: then the fix is not what the cue asked for.
          const keepsWords = args.words !== undefined && typeof FIGURE.marks[cue.verb]?.text === "number";
          const words = keepsWords ? ` ${wordsOf(args.words)}` : "";
          out.push({
            sure: args.words === undefined,
            cues: [...groups.values()].map((where) =>
              one(cue.verb, `${cue.verb} ${where.join(" ")}${words}${tone}${tail}`, { where, ...(keepsWords ? { words: args.words } : {}), ...(args.tone ? { tone: args.tone } : {}), ...(args.named ? { named: args.named } : {}) }),
            ),
          });
        }
      }
    }
    // view: the one view a letter away.
    if (refusal.code === "bad-format" && refusal.at === "view" && typeof args.view === "string") {
      const near = VIEW_NAMES.filter((v) => oneEdit(args.view, v));
      const at = cue.text.lastIndexOf(` as ${args.view}`);
      if (near.length === 1 && at >= 0) {
        const text = `${cue.text.slice(0, at)} as ${near[0]}${cue.text.slice(at + 4 + args.view.length)}`;
        out.push({ sure: true, cues: [one(cue.verb, text, { ...args, view: near[0] })] });
      }
    }
    // named: a free id from the one taken.
    if (refusal.code === "bad-target" && refusal.at === "named" && typeof args.named === "string" && cue.text.endsWith(` named ${args.named}`)) {
      const id = freeId(args.named, 2);
      out.push({ sure: false, cues: [one(cue.verb, `${cue.text.slice(0, -args.named.length)}${id}`, { ...args, named: id })] });
    }
    return out;
  }

  /** A cue with its addresses `from` in where, from, to replaced by `to` (the text's own spelling of them). */
  function rewritten(cue, from, to) {
    const args = { ...(cue.args ?? {}) };
    const text = cue.text.replace(from.join(" "), to.join(" "));
    if (Array.isArray(args.where)) {
      const at = args.where.indexOf(from[0]);
      args.where = [...args.where.slice(0, at), ...to, ...args.where.slice(at + from.length)];
    } else if (args.where === from[0]) args.where = to[0];
    for (const k of ["from", "to"]) if (args[k] === from[0] && from.length === 1) args[k] = to[0];
    return { verb: cue.verb, text, args };
  }

  /**
   * The words fixes of a refused address: F:WORD, where WORD is no part's name, as F:"WORD" (refusal.fixes words), the bare words
   * written after it in where joined to it first ("point t:new slot" as t:"new slot"). The rule's fixes are tried in order.
   */
  function wordsFixes(cue, at) {
    const m = /^(?:([a-z][a-z0-9]*(?:-[a-z0-9]+)*):)?([A-Za-z][A-Za-z0-9_.-]*)$/.exec(at);
    if (!m || m[2] === "all") return [];
    const prefix = m[1] ? `${m[1]}:` : "";
    const where = Array.isArray(cue.args?.where) ? cue.args.where : [];
    const i = where.indexOf(at);
    const after = [];
    for (let k = i + 1; i >= 0 && k < where.length && /^[A-Za-z][A-Za-z0-9_-]*$/.test(where[k]); k++) after.push(where[k]);
    const out = [];
    if (after.length) out.push(rewritten(cue, [at, ...after], [`${prefix}"${[m[2], ...after].join(" ")}"`]));
    out.push(rewritten(cue, [at], [`${prefix}"${m[2]}"`]));
    return cue.text.includes(at) ? out : [];
  }

  /** A grid's bare positions N, F:N in where as its rows N/* (refusal.fixes rows); null when there is none. */
  function rowsFix(cue) {
    const where = Array.isArray(cue.args?.where) ? cue.args.where : typeof cue.args?.where === "string" ? [cue.args.where] : [];
    const bare = where.filter((a) => /^(?:[a-z][a-z0-9]*(?:-[a-z0-9]+)*:)?[0-9]+$/.test(a));
    if (!bare.length) return null;
    let fix = cue;
    for (const a of bare) fix = rewritten(fix, [a], [`${a}/*`]);
    return fix;
  }

  /** The fix of a refused cue: the first the rules find whose every cue is done (figure.json refusal.fixes), or null. */
  function fixOf(cue, refusal) {
    if (fixing) return null;
    for (const fix of fixesFor(cue, refusal)) if (works(fix.cues)) return { cue: fix.cues.map((c) => c.text).join("; "), sure: fix.sure };
    return null;
  }

  /** One cue, as its result. */
  function run(cue) {
    const outer = fx;
    fx = [];
    try {
      let did;
      if (cue.verb === "show") did = doShow(cue.args);
      else if (cue.verb === "add") did = doAdd(cue.args ?? {});
      else if (cue.verb === "point") did = doPoint(cue.args);
      else if (cue.verb === "see" && seesRun(cue.args ?? {})) did = doSeeRun(cue);
      else if (MADE_VERBS.has(cue.verb)) did = doMade(cue);
      else if (MARK_VERBS.has(cue.verb)) did = doMark(cue);
      else if (cue.verb === "unmark") did = doUnmark(cue.args ?? {});
      else if (cue.verb === "clear") did = doClear(cue.args ?? {});
      else if (cue.verb === "run") did = doRun(cue);
      else if (cue.verb === "step") did = doStep(cue);
      else if (cue.verb === "try") did = doTry(cue);
      else if (cue.verb === "draw") did = doDraw(cue);
      else no("newer-format", `this board does not perform ${cue.verb}`);
      return { cue: cue.text, ok: true, did, effects: fx };
    } catch (error) {
      // A fault of the engine's own refuses this cue alone, so the rest of the tag still runs.
      if (!(error instanceof Refused)) return { cue: cue.text, ok: false, code: "newer-format", hint: `the board could not do this: ${error.message}` };
      const { shows, ...result } = error.result;
      const fix = fixOf(cue, { ...result, shows });
      // A refused cue aimed at a mark's part still touches it (figure.json marks.ageing).
      for (const address of addressesOf(cue)) aim(address);
      return { cue: cue.text, ok: false, ...result, ...(fix ? { fix } : {}) };
    } finally {
      fx = outer;
    }
  }

  /** A tag's cues, every point last, as results in written order; held answers the removers atomic holds back. */
  function runTag(cues, held = new Map()) {
    const results = new Array(cues.length);
    const order = [...cues.keys()].sort((a, b) => (cues[a].verb === "point") - (cues[b].verb === "point") || a - b);
    for (const i of order) results[i] = held.get(i) ?? run(cues[i]);
    return results;
  }

  /**
   * One tag (figure.json engine.atomic): a tag holding a remover and a cue that makes or shows is tried whole first, and when
   * such a cue would be refused, its removers are answered held and not done.
   */
  function applyTag(tag, seq, title = null) {
    // A new heading is a new step: a map lit in the last step goes dark unless this tag lights it (figure.json engine.map).
    const fresh = typeof title === "string" && title !== stepHeading;
    if (typeof title === "string") stepHeading = title;
    heading = title;
    lighted = false;
    const cues = tag?.cues ?? [];
    const held = new Map();
    if (cues.some((c) => REMOVERS.has(c.verb)) && cues.some((c) => MAKERS.has(c.verb))) {
      const restore = snapshot();
      let tried;
      try {
        tried = runTag(cues);
      } finally {
        restore();
      }
      const bad = cues.findIndex((c, i) => MAKERS.has(c.verb) && !tried[i].ok);
      if (bad >= 0) {
        const why = `not done: ${cues[bad].text} would be refused (${tried[bad].code}: ${tried[bad].hint}), so the board keeps what it had`;
        cues.forEach((c, i) => REMOVERS.has(c.verb) && held.set(i, { cue: c.text, ok: false, code: "held", hint: why }));
      }
    }
    // A new step closes a class opened and a change shown on a class map, whatever the tag lights next.
    if (fresh) for (const entry of board) if (entry.pinned && (entry.change || entry.opened)) plainMap(entry);
    const results = runTag(cues, held);
    // Dark without moving the view: the tag's own figure keeps it.
    if (fresh && !lighted) {
      for (const entry of board) {
        if (!entry.pinned || !(entry.lit || entry.shape)) continue;
        light(entry, null, true);
      }
    }
    drawLinks();
    if (Number.isInteger(seq)) through = seq;
    return { results, report: report() };
  }

  /** What is on the board, oldest first. */
  function report() {
    const figures = board.map((laidOut) => {
      // A class map laid out with a class opened is told as the map itself (figure.json engine.classMap).
      const entry = laidOut.plain ? { ...laidOut, ...laidOut.plain } : laidOut;
      const body = entry.figure.form ? entry.figure[entry.figure.form] : null;
      const groups = entry.resolved.groups.map((group, g) => {
        const steps = entry.plan.map((s, i) => [s, i]).filter(([s]) => s.group === group.id);
        // parts counts the group's reveal steps: one for a group shown whole, one per part for a group with each.
        const partsOf = steps.length;
        const done = steps.filter(([, i]) => i < entry.steps).length;
        const partsShown = done;
        const out = { id: group.id };
        if (group.label) out.label = group.label;
        out.shown = done > 0; // any of it: a group shown part by part is listed as partly (sheet.json report)
        out.parts = partsOf;
        out.partsShown = partsShown;
        return out;
      });
      const out = { id: entry.id, form: entry.figure.form ?? "scene" };
      if (body?.style) out.style = body.style;
      // The title as written, else the caption, else the id (resolve writes a default title the report does not use).
      out.title = (entry.figure.title ? entry.resolved.figure.title : null) || entry.resolved.figure.caption || entry.id;
      out.made = entry.figure.made ?? "writer";
      if (entry.figure.illustration) out.illustration = true;
      if (host.alive && host.alive(entry.id) === false) out.gone = true;
      // A scene's figures, which an address may name before its colon (cues.json reading.shown).
      if (Array.isArray(entry.figure.figures)) out.members = entry.figure.figures.map((f) => f.id);
      // The values on view in short (sheet.json report.valuesOf).
      Object.assign(out, valuesOf(entry.resolved, shownKeys(entry)));
      out.groups = groups;
      const writtenTo = new Map(entry.marks.filter((m) => !m.stored && m.writtenTo !== undefined).map((m) => [m.id, m.writtenTo]));
      out.marks = resolvedMarks(entry).filter((m) => !m.copy).map((m) => {
        const mark = { id: m.id, kind: m.kind, at: m.written };
        if (writtenTo.has(m.id)) mark.to = writtenTo.get(m.id);
        if (m.words !== undefined) mark.words = m.words;
        if (m.tone) mark.tone = m.tone;
        mark.hidden = entry.hidden.has(m.id) || m.hidden;
        return mark;
      });
      return out;
    });
    const out = { through, focus, ...(aged.length ? { aged: aged.map((a) => ({ ...a })) } : {}), figures };
    out.text = reportText(out);
    // The run on the board in words, after the text (board.schema.json report.run).
    if (current && onBoard(current.id)) out.run = runLine(current.play, current.k, current.about, { wrong: current.wrong });
    return out;
  }

  /**
   * The host heard the teacher's reply n: every mark a cue set that no cue has touched for figure.json marks.ages replies is
   * taken off, and the report names them until the next reply (marks.ageing). A figure, a stored mark and the laser never age.
   */
  function reply(n, aimed = []) {
    heard = Math.max(heard, n);
    // The line was spoken to its end: what its last point left fades (cues.json verbs.point).
    fadePoints();
    // The addresses of that reply's cues that never reached the page touch what they reach (marks.ageing).
    for (const address of aimed ?? []) if (typeof address === "string") aim(address, heard);
    aged = [];
    for (const entry of board) {
      const old = entry.marks.filter((m) => !m.stored && heard - (m.touched ?? 0) >= FIGURE.marks.ages);
      if (!old.length) continue;
      entry.marks = entry.marks.filter((m) => !old.includes(m));
      for (const m of old) aged.push({ figure: entry.id, id: m.id });
      draw(entry);
    }
    // Outside an interview a note ages as a mark does, named as a mark of the figure it belongs to (engine.note).
    if (room() !== "interview") {
      for (const entry of board.filter((e) => e.note && heard - (e.touched ?? 0) >= FIGURE.marks.ages)) {
        host.remove(entry.id);
        board = board.filter((f) => f !== entry);
        if (focus === entry.id) focus = null;
        aged.push({ figure: entry.owner ?? entry.id, id: entry.id });
      }
    }
    drawLinks();
    return { report: report(), effects: aged.map((a) => ({ kind: "took-off", figure: a.figure, id: a.id, reason: "aged" })) };
  }

  return {
    /** Starts a session. @returns {{engine: object, report: object}} engine is formats/client.json */
    open({ room: openRoom, facts, figures, values, runs: given }) {
      for (const entry of board) host.remove(entry.id);
      if (linked) host.remove(LINKS);
      linked = false;
      session = { room: openRoom ?? "lesson", facts: facts ?? {}, values: values ?? {} };
      // The runs a lesson holds, by solution and test; an interview holds none (figure.json engine.noRun).
      runs = new Map((session.room === "interview" ? [] : given ?? []).filter(isRun).map((r) => [runKey(r.solution, r.test), r]));
      current = null;
      board = [];
      made = new Map();
      focus = null;
      through = 0;
      heard = 0;
      aged = [];
      counts = new Map();
      menu = new Map();
      column = [];
      heading = null;
      stepHeading = null;
      host.column?.(column);
      host.inset?.(null);
      host.room?.(session.room);
      const usable = (figures ?? []).filter((f) => f && typeof f.id === "string" && !f.picture?.file);
      for (const figure of usable) menu.set(figure.id, { figure });
      for (const figure of usable) menu.set(figure.id, prepare(figure));
      return { engine: client, report: report() };
    },
    /** Applies one tag's cues. @returns {{results: object[], report: object}} */
    apply(tag, seq, title = null) {
      return applyTag(tag, seq, title);
    },
    /**
     * The trial call (figure.json engine.trial): tags not drawn yet, then tag, applied on a copy of the board with nothing
     * drawn; each tag's results. The board is left exactly as it was.
     */
    trial(tags, tag, seqs = null, figures = []) {
      const restore = snapshot();
      // A tag already applied under its seq is not applied again: the host can't always know its cue call came first.
      const done = (i) => Number.isInteger(seqs?.[i]) && seqs[i] > 0 && seqs[i] <= through;
      try {
        // The drawer's figures that have come and are not up yet go up first (engine.drawer).
        for (const f of figures ?? []) drawn(f);
        return [...(tags ?? []), tag].map((t, i) => (i < (tags ?? []).length && done(i) ? [] : applyTag(t, null).results));
      } finally {
        restore();
      }
    },
    /** The last seq applied (board.schema.json report through). */
    through() {
      return through;
    },
    report,
    reply,
    /**
     * The figure call (formats/figure.json engine.drawer): the drawer's reply to a draw cue put up, or with trial only tried on
     * a copy of the board. @returns {{drawn: object, report?: object}}
     */
    figure(request) {
      if (request.trial) {
        const restore = snapshot();
        try {
          return { drawn: drawn(request) };
        } finally {
          restore();
        }
      }
      const result = drawn(request);
      drawLinks();
      return { drawn: result, report: report() };
    },
    /**
     * The trace call (figure.json engine.trace): a run the app recorded, given a walk when it comes with none (the walk of a
     * run held of the same solution, else steps.choose on its own trace), its run view made and laid out at the room's limits,
     * then held in place of a run of the same solution and test and no other. Returns the
     * held answer (board.schema.json response held): the run as facts.runs lists one, or a refusal, holding nothing new.
     */
    trace(given) {
      const refuse = (code, at, hint) => ({ ok: false, code, at, hint });
      if (room() === "interview") return refuse("bad-target", "data.run", "an interview holds no runs");
      const known = [...runs.values()].find((r) => r.solution === given.solution);
      const walk = given.walk ?? known?.walk ?? chooseSteps(given.trace, { teach: limitOf("teach", room()), most: limitOf("steps", room()), least: given.solution === "yours" ? 1 : 2 });
      if (!walk) return refuse("unbound-name", "data.run.steps", `the run of ${given.solution} has no loop pass or repeated call to step: nothing to step`);
      const run = { ...given, walk };
      let play;
      try {
        play = playRun(run);
      } catch (error) {
        return refuse("bad-format", "data.run.trace", `the run of ${run.solution} on ${run.test} does not replay: ${error.message}`);
      }
      const most = limitOf("steps", room());
      if (most !== undefined && play.last > most) return refuse("too-many", "data.run.steps", `the run has ${play.last} steps, and a run is stepped through at most ${most}`);
      const made = prepareRunView({ view: runView(run, play, session?.facts ?? {}, room()), session: resolveSession(), play, layout, check, room: room(), measure });
      if (made.refuse) return refuse(made.refuse.code, made.refuse.at ?? "", made.refuse.hint || "the run view is refused");
      // In place of the held run of the same solution and test and no other, comes last (steps.yours).
      runs.delete(runKey(run.solution, run.test));
      runs.set(runKey(run.solution, run.test), run);
      return { solution: run.solution, test: run.test, walk, steps: play.last, shows: made.shows };
    },
    /** forget (engine.trace): lets go of every run of yours, and takes one on the board off as a clear of it does. */
    forget() {
      for (const [key, r] of [...runs]) if (r.solution === YOURS) runs.delete(key);
      // Its code has changed: a picture of it must not stay up as if it were current (steps.yours).
      if (current?.run.solution === YOURS && onBoard(current.id)) doClear({ figure: current.id });
      drawLinks();
      return { report: report() };
    },
    /** The args call (engine.try): what a try cue will run, read now; or the cue's refusal as a result gives it. */
    args(text) {
      try {
        const { solution, test, held, args } = tryTarget(text);
        return { cue: text, ok: true, solution, test, held, ...(args ? { args } : {}) };
      } catch (error) {
        if (!(error instanceof Refused)) return { cue: text, ok: false, code: "newer-format", hint: `the board could not read this: ${error.message}` };
        return { cue: text, ok: false, ...error.result };
      }
    },
    /** The runs the page holds, as [solution, test], in order. */
    holds() {
      return [...runs.values()].map((r) => [r.solution, r.test]);
    },
    close() {
      for (const entry of board) host.remove(entry.id);
      if (linked) host.remove(LINKS);
      linked = false;
      runs = new Map();
      current = null;
      board = [];
      made = new Map();
      menu = new Map();
      session = null;
      focus = null;
      through = 0;
      heard = 0;
      aged = [];
      counts = new Map();
      column = [];
      host.column?.(column);
      host.inset?.(null);
      host.room?.(null);
    },
  };
}

export { NOTHING_LEFT };
