// The states a figure is shown in (package P3). One State in this build; a recorder's trace enters
// here and nowhere else (engine/replay.js, later).
//
// in and out come from the question's first example (Facts.example), each argument read as its
// parameter's type says (formats/types.json); a test whose data is tables gives each table's rows.
// estimates come from the page's values; given from the figure's own data.

import { derived } from "./derive.js";
import { readValue } from "./types.js";
import { estimatesGrouped } from "./values.js";

/** The test's arguments as stored, and each read by its type; a table's rows answer to its columns. */
function argsOf(facts) {
  const example = facts?.example;
  if (!example) return { raw: null, read: null };
  const types = Object.fromEntries((facts.params ?? []).map((p) => [p.name, p.type]));
  const columns = Object.fromEntries((facts.tables ?? []).map((t) => [t.name, t.columns]));
  const raw = {};
  const read = {};
  // An example holds args or tables (board.schema.json facts.example); one that holds both gives both.
  for (const [name, value] of Object.entries(example.args ?? {})) {
    raw[name] = value;
    read[name] = Object.hasOwn(columns, name) ? readValue(value, "table", columns[name]) : Object.hasOwn(types, name) ? readValue(value, types[name]) : value;
  }
  for (const [name, table] of Object.entries(example.tables ?? {})) {
    raw[name] = table.rows ?? [];
    read[name] = readValue(raw[name], "table", table.columns ?? columns[name] ?? null);
  }
  return { raw, read };
}

/** The test's expected answer: a table's answer ({columns, rows}) answers to its columns. */
function outOf(facts) {
  const example = facts?.example;
  if (!example || !Object.hasOwn(example, "out")) return undefined;
  const out = example.out;
  return example.tables && out && typeof out === "object" && !Array.isArray(out) ? readValue(out, "answer") : out;
}

/**
 * @param {object} figure a stored figure or scene
 * @param {{room: string, facts: object, values: object}} session
 * @param {object} [trace] reserved for the recorder
 * @returns {object[]} State: {in, given, estimates, out, run: null, was: null, step: 0, steps: 1, wrote: [], read: []}
 */
export function statesOf(figure, session, trace) {
  const facts = session?.facts ?? {};
  const args = argsOf(facts);
  const estimateNames = session?.facts ? [...(facts.assumptions ?? []), ...(facts.formulas ?? [])].map((e) => e.id) : null;
  const estimates = session?.values?.estimates ?? {};
  return [
    {
      in: args.read,
      raw: args.raw,
      given: { ...(figure?.data?.given ?? {}), ...derived(figure?.data) },
      estimates,
      // What an estimate shows in words, its unit in, as the page writes it (figure.json placeholders.estimates).
      estimateTexts: session?.values?.estimateTexts ?? {},
      // Within one figure every estimate of four digits or more is grouped once any is (figure.json placeholders.estimates).
      grouped: estimatesGrouped(figure, estimates),
      estimateNames,
      out: outOf(facts),
      test: facts?.example?.id ?? null,
      run: null,
      was: null,
      step: 0,
      steps: 1,
      wrote: [],
      read: [],
    },
  ];
}
