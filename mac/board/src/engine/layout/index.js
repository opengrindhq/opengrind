// The layout entry: sends a resolved figure to the module for its form, and for a network to the
// module for its style. Every module exports lay(resolvedList, ctx) -> Laid | {refuse}.
//
// Layout is synchronous and pure. It sizes for every state at once (one in this build): the widest
// value of each part, a slot for every position ever held.

import { MAP_SUFFIX } from "../classmap.js";
import { revealPlan } from "../reveal.js";
import { EPS, roomSize } from "./check.js";
import { itemBounds, union } from "./frame.js";
import { measure as shippedMeasure } from "./measure.js";
import STYLE from "./style.json" with { type: "json" };

import * as card from "./card.js";
import * as chart from "./chart.js";
import * as classes from "./classes.js";
import * as free from "./free.js";
import * as grid from "./grid.js";
import * as layered from "./layered.js";
import * as picture from "./picture.js";
import * as question from "./question.js";
import * as ring from "./ring.js";
import * as row from "./row.js";
import * as scene from "./scene.js";
import * as sequence from "./sequence.js";
import * as sketch from "./sketch.js";
import * as states from "./states.js";
import * as system from "./system.js";
import * as tables from "./tables.js";
import * as tree from "./tree.js";

const MODULES = { card, chart, classes, free, grid, layered, picture, question, ring, row, scene, sequence, sketch, states, system, tables, tree };

/** A network's style to its module. system has its own look (system.js, which hands what it can't draw to layered); no style is free (R15). */
const NETWORK = { system: "system", flow: "layered", states: "states", classes: "classes", tables: "tables", ring: "ring", free: "free" };

/** The name of the module that lays out `figure` (a figure or a scene), or null for a form this client doesn't know. */
export function moduleFor(figure) {
  if (Array.isArray(figure?.figures)) return "scene";
  switch (figure?.form) {
    case "network":
      // A flow with a node of kind unknown is a question picture (question.js); an older client draws it as a plain flow.
      if (question.isQuestion(figure)) return "question";
      return NETWORK[figure.network?.style ?? "free"] ?? null;
    case "picture":
      return figure.picture?.sketch ? "sketch" : "picture";
    case "row":
    case "grid":
    case "chart":
    case "tree":
    case "sequence":
    case "card":
      return figure.form;
    default:
      return null;
  }
}

/** The lay function of a module by name; a scene uses it for the figures it holds. */
export function layFor(name) {
  const found = MODULES[name];
  if (!found) throw new Error(`layout: no module ${JSON.stringify(name)}`);
  return found.lay;
}

/**
 * A drawing the teacher named (put no_answer = …, a figure the board made) shows its name as its title with each _ a space.
 * The name stays what was typed everywhere else: the figure keeps it, and cues, addresses and the report read it so. A run's
 * figures are titled by the variable they show, as written, and stay so.
 */
function spacedTitle(resolved) {
  const fig = resolved.figure;
  // A class diagram's map has no title of its own: it would stand over the whole diagram's place, far from the first classes drawn.
  if (fig?.network?.style === "classes" && typeof fig.id === "string" && fig.id.endsWith(MAP_SUFFIX) && fig.title) {
    const { title, ...rest } = fig;
    return { ...resolved, figure: rest };
  }
  if (fig?.made !== "code" || fig.data?.run || typeof fig.title !== "string" || !fig.title.includes("_")) return resolved;
  return { ...resolved, figure: { ...fig, title: fig.title.replace(/_/g, " ") } };
}

/**
 * Lays out one figure. resolvedList is one Resolved per state, all of the same figure.
 * ctx: room (page, lesson or interview); measure and style default to the shipped ones; plan
 * defaults to revealPlan of the first state; wide keeps the first layout, however wide it is.
 */
export function layout(resolvedList, { room, measure = shippedMeasure, style = STYLE, plan, leaves, wide = false } = {}) {
  if (!Array.isArray(resolvedList) || resolvedList.length === 0) throw new Error("layout: needs one Resolved per state");
  resolvedList = resolvedList.map(spacedTitle);
  const id = resolvedList[0].figure?.id;
  if (resolvedList.some((r) => r.figure?.id !== id)) throw new Error("layout: every state must be the same figure");
  const name = moduleFor(resolvedList[0].figure);
  if (!name) {
    return { refuse: { code: "newer-format", at: "/form", hint: "this board can't lay out that form" } };
  }
  const look = lookOf(resolvedList[0].figure, name);
  const ctx = { room, measure: look ? measureIn(measure, look) : measure, style, plan: plan ?? revealPlan(resolvedList[0]), layFor, ...(leaves?.size ? { leaves } : {}) };
  const lay = (list, more) => {
    const got = MODULES[name].lay(list, more);
    return look && !got.refuse ? drawnIn(got, look) : got;
  };
  const laid = lay(resolvedList, ctx);
  if (laid.refuse || wide || fits(laid, room, resolvedList)) return laid;
  // Too wide for the room: laid again with the engine's own choices made narrower, the first that fits kept, so a figure a
  // question stores can be shown. A layered network's direction is a hint (figure.json layout.about), and how many tables
  // stand in a row is the engine's (layout.tables).
  for (const [list, more] of narrower(name, resolvedList)) {
    const again = lay(list, { ...ctx, ...more });
    if (!again.refuse && fits(again, room, list)) return again;
  }
  return laid;
}

/**
 * The figure's look (formats/figure.json open.look): sketch draws any form by hand, in the sketch font with rough lines; clean
 * draws it plain. Null when the figure asks for none, or for the look its module draws anyway, or a word this client doesn't
 * know: the form then draws as it always has. A scene's look is its figures' too.
 */
function lookOf(figure, module) {
  const look = figure?.look;
  if (look !== "sketch" && look !== "clean") return null;
  const own = SKETCHED.has(module) || (module === "ring" && figure.network?.nodes?.some((n) => n.kind === "place" || n.kind === "key"));
  return (look === "sketch") === own ? null : look;
}

/** The modules that draw in the sketch look already: the system, a question picture, states, classes. */
const SKETCHED = new Set(["system", "question", "states", "classes"]);

/** Words measured in the look's font: the sketch font for the hand font, or back. Code stays in mono. */
function measureIn(measure, look) {
  const [from, to] = look === "sketch" ? ["hand", "sketch"] : ["sketch", "hand"];
  const swap = (opts) => (opts?.font === from ? { ...opts, font: to } : opts);
  return { ...measure, text: (str, opts) => measure.text(str, swap(opts)), wrap: (str, opts) => measure.wrap(str, swap(opts)) };
}

/** A Laid in the look: its words in the look's font, its boxes and lines rough for sketch and smooth for clean. */
function drawnIn(laid, look) {
  const [from, to] = look === "sketch" ? ["hand", "sketch"] : ["sketch", "hand"];
  const items = laid.items.map((item) => {
    if (item.t === "text") return item.font === from ? { ...item, font: to } : item;
    if (item.t !== "box" && item.t !== "line") return item;
    if (look === "sketch") return item.sketch ? item : { ...item, sketch: true };
    if (!item.sketch) return item;
    const { sketch, ...plain } = item;
    return plain;
  });
  return { ...laid, items };
}

/** Whether a laid figure's ink fits the room, as check measures it. */
function fits(laid, room, resolvedList) {
  const ink = union(laid.items.map(itemBounds));
  const { width, height } = roomSize(room, resolvedList);
  return !ink || ((typeof width !== "number" || ink[2] <= width + EPS) && (typeof height !== "number" || height <= 0 || ink[3] <= height + EPS));
}

/**
 * The narrower ways a module may lay a figure out, narrowest last: [resolvedList, ctx additions]. Then, for a network whose
 * boxes hold a table's headings, each way again with the headings wrapped (figure.json layout.compartments).
 */
function* narrower(name, resolvedList) {
  const figure = resolvedList[0].figure;
  const ways = [[resolvedList, {}]];
  if ((name === "layered" && figure.network?.direction === "across") || (name === "states" && figure.network?.direction !== "down")) {
    ways.push([resolvedList.map((r) => ({ ...r, figure: { ...r.figure, network: { ...r.figure.network, direction: "down" } } })), {}]);
  }
  if (name === "classes" && figure.network?.direction !== "down") ways.push([resolvedList, { down: true }]);
  if (name === "tables") for (let inRow = (figure.network?.nodes ?? []).length - 1; inRow >= 1; inRow -= 1) ways.push([resolvedList, { inRow }]);
  yield* ways.slice(1);
  const headed = (figure.network?.nodes ?? []).some((n) => (n.compartments ?? []).some((c) => Array.isArray(c.columns) && c.columns.length));
  if (headed) for (const [list, more] of ways) yield [list, { ...more, headings: "wrap" }];
}
