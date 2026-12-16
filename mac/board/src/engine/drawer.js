// The drawer's figure (formats/figure.json engine.drawer): what the page does with a slow model's reply to a
// draw cue before it may go up. Nothing in the reply is trusted: it is checked against the drawer's schema, stamped by code
// (made, data, illustration), held to the numbers rule, its ids and references read, the room's rights and limits applied,
// and resolved as any figure is. The reference is jobs/verify/figure_reading.py drawer_figure, which runs the format's whole
// check (figure_format.drawn_problems); this checks what a model gets wrong and leaves the rest to resolve and the layout,
// and the conformance set's drawer cases hold the two to one answer.

import { figure as FIGURE, figureSchema } from "./formats.js";
import { limitOf } from "./limits.js";
import { resolve } from "./resolve.js";
import { statesOf } from "./state.js";
import { validator } from "./validate.js";

const FORMAT = 1;
const FORMS = figureSchema.$defs.drawn.properties.form.enum;
const VALUE_FIELDS = ["number", "text", "date", "numbers", "texts", "dates"];
const KEPT = new Set(FIGURE.identity.kept);
// Texts a figure shows or says, by field name (the reference's INK); rows, columns and cells are lists of texts.
const INK = new Set(["title", "caption", "alt", "use", "label", "text", "sub", "then", "value", "edge", "hover", "note", "detail", "key", "ref", "lead", "many"]);
const BRACES = /\{\{([^{}]*)\}\}/g;
const PLACEHOLDER = new RegExp(FIGURE.placeholders.pattern, "u");
const SCOPED = /^(out|in|run|was|given)\b/;
const JOINED = /\}\}[0-9.,]*\{\{/;
const AN_ADDRESS = /(?:^|\.)marks\[\d+\]\.(?:at\[\d+\]|to)$/;
const GIVEN_REF = /^given\.([A-Za-z_]\w*)(?:\[(-?[0-9]+)\])?(.*)$/;
const NEVER_TEXT = /[\x00-\x1f\x7f]|:\/\/|www\./i;
const A_NUMBER = /\p{N}/u;
const PLACE = /\{\{[^{}]*\}\}[+-]/;
const ANSWER_KEYS = new Set(["id", "form", "title", "refuse"]);

let schemaCheck = null;
const check = () => (schemaCheck ??= validator(new Map()));

/** A refusal {code, at, hint}. */
const no = (code, at, hint) => ({ refuse: { code, at, hint } });

/** Every text of a node with where it is, as the reference's strings writes the path: a.b[0].c. */
function* strings(node, where = "") {
  if (Array.isArray(node)) {
    for (const [i, value] of node.entries()) yield* strings(value, `${where}[${i}]`);
  } else if (node && typeof node === "object") {
    for (const [key, value] of Object.entries(node)) yield* strings(value, where ? `${where}.${key}` : key);
  } else if (typeof node === "string") yield [where, node];
}

/** Every text a figure shows or says (the reference's ink): ids, addresses, paths and positions are not ink. */
function* ink(node) {
  if (Array.isArray(node)) {
    for (const item of node) yield* ink(item);
    return;
  }
  if (!node || typeof node !== "object") return;
  for (const [key, value] of Object.entries(node)) {
    if ((["from", "to"].includes(key) && typeof value === "string") || ["at", "id", "stage", "file", "said", "pick"].includes(key)) continue;
    if (key === "from" && value && typeof value === "object") {
      for (const text of [value.label, value.value, value.edge, ...(value.links ?? []).map((l) => l?.label)]) if (text) yield text;
    } else if (typeof value === "string") {
      if (INK.has(key)) yield value;
    } else if (["rows", "columns", "cells"].includes(key) && Array.isArray(value)) {
      for (const item of value) {
        for (const text of Array.isArray(item) ? item : [item]) if (typeof text === "string") yield text;
        if (item && typeof item === "object" && !Array.isArray(item)) yield* ink(item);
      }
    } else if (key === "shapes" && Array.isArray(value)) {
      for (const shape of value) if (typeof shape === "string" && shape.startsWith("text ")) yield shape.replace(/^text \S+ \S+ (?:\d\d )?/, "");
    } else yield* ink(value);
  }
}

const refsOf = (text) => [...text.matchAll(BRACES)].map((m) => m[1]);

/**
 * The figure the engine keeps of a drawer's reply (the reference's figure_format.stamp): made drawer whatever the reply said,
 * its given values and the learner's numbers (said) under data.given, its formulas under data.derive, said's names listed,
 * and illustration when the question has no tests and no estimates. has is facts.has, or null with no question at hand.
 */
export function stamp(drawn, said = null, has = null) {
  const { given: entries, derive, ...rest } = drawn;
  const given = {};
  for (const entry of entries ?? []) given[entry.name] = VALUE_FIELDS.filter((f) => f in entry).map((f) => entry[f])[0] ?? null;
  const spoken = said ?? {};
  const data = {};
  if (Object.keys(given).length || Object.keys(spoken).length) data.given = { ...given, ...spoken };
  if (derive) data.derive = derive;
  if (Object.keys(spoken).length) data.said = Object.keys(spoken);
  const illustration = has && !has.tests && !has.estimates ? { illustration: true } : {};
  return { format: FORMAT, made: "drawer", ...illustration, ...rest, ...(Object.keys(data).length ? { data } : {}) };
}

/** The ids and references of a figure's body (the reference's body_problems, its ids and names): the first problem, or null. */
function idProblem(fig) {
  const form = fig.form;
  const body = fig[form];
  const bodies = FORMS.filter((f) => f in fig);
  if (bodies.length !== 1 || bodies[0] !== form) return no("bad-body", "form", `a ${form} figure holds one body, under ${form}, and no other; it has ${bodies.join(", ") || "none"}`);
  const groups = (fig.reveal ?? []).map((g) => g.id);
  const used = new Set();
  const ids = new Set();
  let found = null;
  const bad = (code, at, hint) => (found ??= no(code, at, hint));
  const revealed = (item, at) => {
    if (item?.reveal === undefined) return;
    used.add(item.reveal);
    if (!groups.includes(item.reveal)) bad("bad-id", at, `no reveal group is named ${item.reveal}: name one of ${groups.join(", ") || "none, so leave reveal out"}`);
  };
  const part = (item, at) => {
    if (item && typeof item.id === "string") {
      if (ids.has(item.id)) bad("bad-id", at, `two parts are named ${item.id}: give each its own id`);
      else if (KEPT.has(item.id)) bad("bad-id", at, `${item.id} is a word cues use: name the part otherwise`);
      ids.add(item.id);
    }
    revealed(item, at);
  };
  const each = (list, at, fn = part) => (Array.isArray(list) ? list.forEach((item, i) => fn(item, `${at}[${i}]`)) : null);
  if (form === "row") {
    each(body.strips, "row.strips", (strip, at) => {
      part(strip, at);
      each(strip.cells, `${at}.cells`);
    });
  } else if (form === "grid") {
    // A grid's rows, which name no group, are its second under column headings (a from may make them) or an index, and else its
    // first (figure.json reveal.order).
    if (groups.length >= 2 && (body.columns || body.from || body.index)) used.add(groups[1]);
    const cells = Array.isArray(body.cells) ? body.cells : [];
    if (new Set(cells.map((r) => r.length)).size > 1) bad("bad-body", "grid.cells", "every row needs the same number of cells");
  } else if (form === "chart") {
    each(body.series, "chart.series", (s, at) => {
      part(s, at);
      each(s.points, `${at}.points`);
    });
    each(body.bands, "chart.bands", (b, at) => {
      part(b, at);
      each(b.spans, `${at}.spans`);
    });
  } else if (form === "tree") {
    const nodes = Array.isArray(body.nodes) ? body.nodes : [];
    each(nodes, "tree.nodes");
    const parent = new Map(nodes.map((n) => [n.id, n.parent ?? null]));
    if (nodes.length && [...parent.values()].filter((p) => p === null).length !== 1) {
      bad("bad-id", "tree.nodes", `exactly one node has no parent: the root; this tree has ${[...parent.values()].filter((p) => p === null).length}`);
    }
    nodes.forEach((node, i) => {
      if (node.parent != null && !parent.has(node.parent)) bad("bad-id", `tree.nodes[${i}].parent`, `no node is named ${node.parent}: a parent is one of ${[...parent.keys()].join(", ")}`);
      let depth = 0;
      let at = node.id;
      while (parent.get(at) != null && depth <= nodes.length) [depth, at] = [depth + 1, parent.get(at)];
      if (depth > nodes.length) bad("bad-id", `tree.nodes[${i}].parent`, `${node.id} is its own ancestor: a tree's parents lead up to its root`);
    });
  } else if (form === "network") {
    const nodes = Array.isArray(body.nodes) ? body.nodes : [];
    each(nodes, "network.nodes", (node, at) => {
      part(node, at);
      (node.compartments ?? []).forEach((box, j) => {
        revealed(box, `${at}.compartments[${j}]`);
        for (const line of box.lines ?? []) revealed(line, at);
      });
    });
    const names = new Set(nodes.map((n) => n.id));
    (body.edges ?? []).forEach((edge, i) => {
      part(edge, `network.edges[${i}]`);
      for (const end of ["from", "to"]) {
        if (body.nodes && !names.has(edge[end])) bad("bad-id", `network.edges[${i}].${end}`, `no node is named ${edge[end]}: an edge's ${end} is one of ${[...names].join(", ")}`);
      }
    });
    const housed = new Set();
    (body.groups ?? []).forEach((group, i) => {
      part(group, `network.groups[${i}]`);
      for (const name of group.nodes ?? []) {
        if (!names.has(name) || housed.has(name)) bad("bad-id", `network.groups[${i}].nodes`, `${name} is no node, or is already in a group: a node is in one group at most`);
        housed.add(name);
      }
    });
  } else if (form === "sequence") {
    each(body.actors, "sequence.actors");
    const names = new Set((body.actors ?? []).map((a) => a.id));
    const frames = new Set();
    each(body.frames, "sequence.frames", (frame, at) => {
      part(frame, at);
      frames.add(frame.id);
    });
    (body.messages ?? []).forEach((message, i) => {
      part(message, `sequence.messages[${i}]`);
      for (const end of ["from", "to"]) {
        if (end in message && !names.has(message[end])) bad("bad-id", `sequence.messages[${i}].${end}`, `no actor is named ${message[end]}: a message's ${end} is one of ${[...names].join(", ")}`);
      }
      if ("frame" in message && !frames.has(message.frame)) bad("bad-id", `sequence.messages[${i}].frame`, `no frame is named ${message.frame}: add it to frames, or leave frame out`);
    });
  } else if (form === "picture") {
    if (["items", "sketch", "file"].filter((k) => k in body).length !== 1) bad("bad-body", "picture", "a picture is items or a sketch: exactly one");
    each(body.items, "picture.items");
    each(body.sketch?.parts, "picture.sketch.parts");
  } else if (form === "card") {
    each(body.lines, "card.lines");
    each(body.items, "card.items");
  }
  (fig.marks ?? []).forEach((mark, i) => {
    if (mark.reveal === undefined) return;
    used.add(mark.reveal);
    if (!groups.includes(mark.reveal)) bad("bad-id", `marks[${i}].reveal`, `no reveal group is named ${mark.reveal}`);
  });
  for (const group of groups.slice(1)) if (!used.has(group)) bad("empty-group", "reveal", `no part appears with ${group}: give a part reveal ${group}, or leave the group out`);
  if (new Set(groups).size !== groups.length) bad("bad-id", "reveal", "two reveal groups share an id");
  for (const [i, group] of groups.entries()) if (KEPT.has(group)) bad("bad-id", `reveal[${i}]`, `${group} is a word cues use, so no group can be named it`);
  return found;
}

/** The numbers rule on a stamped figure (figure.json numbers): its placeholders, its values and its digits. */
function numberProblem(doc, has, room, estimates) {
  const data = doc.data ?? {};
  const given = data.given ?? {};
  const said = new Set(data.said ?? []);
  const own = Object.fromEntries(Object.entries(given).filter(([name]) => !said.has(name)));
  const names = new Set([...Object.keys(given), ...(data.derive ?? []).map((d) => d.name)]);
  const shown = Object.fromEntries(Object.keys(own).map((name) => [name, []]));
  // Values: a drawer gives example values only where the question has neither tests nor estimates (numbers.channels).
  if (Object.keys(own).length || data.derive) {
    const at = Object.keys(own).length ? "data.given" : "data.derive";
    if (!has) return no("no-right", at, "a drawer states no values with no question at hand: say the quantity in words, or leave it out");
    if (has.tests) return no("no-right", at, "a drawer states no values here: this question has tests, so its values come from code (see, put, run and try); leave given and derive out and say any quantity in words");
    if (has.estimates) return no("no-right", at, `a drawer states no values here: this question has estimates; bind one by name as {{${estimates[0] ?? "estimate"}}}, or say it in words`);
  }
  const body = Object.fromEntries(Object.entries(doc).filter(([k]) => k !== "data"));
  for (const [at, text] of strings(body)) {
    if (NEVER_TEXT.test(text)) return no("bad-text", at, "a control character or a web address: write plain words");
    if (text.replace(BRACES, "").includes("{{") || text.replace(BRACES, "").includes("}}")) return no("bad-text", at, "braces that are not a placeholder: a placeholder is {{NAME}}, else write no braces");
    const address = AN_ADDRESS.test(at);
    if (!address && JOINED.test(text)) return no("bad-text", at, "two placeholders side by side, or with only digits, dots or commas between them, read as one number: put words between them");
    if (address && PLACE.test(text) && text.includes("{{given.")) return no("no-right", at, "an address never adds to or takes from an example value: give that place a formula in derive");
    for (const ref of refsOf(text)) {
      const scope = ref.startsWith(".") ? "." : SCOPED.exec(ref)?.[1] ?? "";
      if (!PLACEHOLDER.test(ref)) return no("bad-text", at, `{{${ref}}} is not a placeholder: a name, with no sums`);
      if (scope === ".") continue;
      if (["in", "out", "run", "was"].includes(scope)) return no("no-right", at, `{{${ref}}}: a drawer binds no test, run or result; say it in words`);
      if (scope === "given") {
        const [, name, index] = GIVEN_REF.exec(ref) ?? [];
        if (!names.has(name)) return no("unbound-name", at, `nothing was given under the name in {{${ref}}}: add ${name} to given, or bind a name it has`);
        if (name in own && !address) {
          const value = own[name];
          const size = Array.isArray(value) ? value.length : null;
          if (index !== undefined && (size === null || -size > Number(index) || Number(index) >= size)) {
            return no("unbound-name", at, `{{${ref}}} is past the values of ${name}, which holds ${size ?? "one value, with no places"}`);
          }
          shown[name].push(index !== undefined ? ((Number(index) % size) + size) % size : null);
        }
      } else if (!estimates.includes(ref)) {
        return no("unbound-name", at, estimates.length ? `no estimate is named ${ref}; bind one of ${estimates.slice(0, 12).join(", ")}` : `no estimate is named ${ref}; this question has none to bind: say it in words`);
      }
    }
  }
  if (Object.keys(own).length) {
    const most = limitOf("given-values", room);
    const count = Object.values(own).reduce((n, v) => n + (Array.isArray(v) ? v.length : 1), 0);
    if (count > most) return no("too-many", "data.given", `${count} example values; a drawer gives at most ${most}: give fewer`);
    const times = Object.values(shown).reduce((n, b) => n + b.length, 0);
    if (times > most) return no("too-many", "data.given", `the figure shows example values ${times} times; at most ${most}. What follows from them is a formula in derive, or code's to draw: answer needs-run`);
    for (const [name, value] of Object.entries(own)) {
      const binds = shown[name];
      if (!binds.length) return no("unbound-name", `data.given.${name}`, `no text shows ${name}: show it as {{given.${name}}}, or leave it out of given`);
      if (Array.isArray(value) && !binds.includes(null)) {
        const missing = value.map((_, i) => i).filter((i) => !binds.includes(i));
        if (missing.length) return no("unbound-name", `data.given.${name}`, `no text shows ${name}[${missing[0]}]: show it, or give only the values the figure shows`);
      }
    }
  }
  for (const text of ink(body)) {
    const digit = text.replace(BRACES, " ").match(A_NUMBER);
    if (digit) return no("typed-number", "", `a drawer's text holds no digit, and this one holds ${digit[0]} in "${text.slice(0, 40)}": bind a value by name, or say it in words with no count`);
  }
  return null;
}

/**
 * A drawer's reply checked and stamped (formats/figure.json engine.drawer), for a session {room, facts, values, figures}.
 * said is {name: number}, the learner's numbers the app named. Returns {figure, resolved}: the stamped figure and its
 * resolution; or a refusal {refuse: {code, at, hint}}. needs-run is the drawer's own answer, as a refusal of that code.
 */
export function drawerFigure(reply, session, said = null) {
  const room = session?.room ?? "lesson";
  const facts = session?.facts ?? null;
  const has = facts?.has ?? null;
  const problems = check().problemsAt(figureSchema, "drawn", reply);
  if (problems.length) return no("bad-format", problems[0].at, `${problems[0].what}: write the reply as the outline says`);
  if ("refuse" in reply) {
    const extra = Object.keys(reply).filter((k) => !ANSWER_KEYS.has(k)).sort();
    if (extra.length) return no("bad-format", "refuse", `an answer of ${reply.refuse} holds only id, form and title beside it, not ${extra.join(", ")}`);
    return no(reply.refuse, "refuse", "the drawer says a part follows from other parts, which is code's to work out: say it in words, or draw what code can (see, put, run)");
  }
  const names = [...(reply.given ?? []).map((e) => e.name), ...Object.keys(said ?? {})];
  for (const [i, entry] of (reply.given ?? []).entries()) {
    if (VALUE_FIELDS.filter((f) => f in entry).length > 1) return no("bad-format", `given/${i}`, "an example value holds one kind of value, or none for a missing one");
    if (names.filter((n) => n === entry.name).length > 1) return no("bad-id", `given/${i}`, `two example values are named ${entry.name}: give each its own name`);
  }
  const figure = stamp(reply, said, has);
  if (room === "interview") return no("no-right", "made", "an interview shows an input and nothing else, and code makes that figure: no drawer's figure goes up");
  const estimates = [...(facts?.assumptions ?? []), ...(facts?.formulas ?? [])].map((e) => e.id);
  const found = idProblem(figure) ?? numberProblem(figure, has, room, estimates);
  if (found) return found;
  const [state] = statesOf(figure, session);
  const resolved = resolve(figure, session, state);
  if (resolved.refuse) return { refuse: resolved.refuse };
  return { figure, resolved };
}
