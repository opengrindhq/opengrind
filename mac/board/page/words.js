// The words a page prints beside a figure or reads out for it: its caption, its alt and its name for a screen reader. Filled
// by the engine's own rules (engine/values.js), so a value reads here as it does in the picture.

import { derived } from "../src/engine/derive.js";
import { statesOf } from "../src/engine/state.js";
import { runSession } from "../src/engine/stepping.js";
import { BRACES, NONE, caught, fill, refsIn, valueOf } from "../src/engine/values.js";

/**
 * A figure's caption, alt and label (its caption, else its title, else its id), as they read at its first stage. They stand
 * beside every stage, so they can't read a run's variables, which change from step to step.
 *
 * @param {object} figure a format-1 figure as written
 * @param {{facts?: object, values?: object, runs?: object[]}} session as the drawing gets it
 * @returns {{caption: string, alt: string, label: string, problems: string[]}} problems: each placeholder with no value
 */
export function wordsOf(figure, { facts, values, runs = [] } = {}) {
  const state = firstState(figure, { facts, values, runs });
  const problems = [];
  const filled = (field) => {
    const text = figure[field] ?? "";
    const got = caught(() => {
      const ctx = { state, where: field };
      for (const ref of refsIn(text)) if ([NONE, null, undefined].includes(valueOf(ref, ctx))) problems.push(`its ${field} can't be filled: {{${ref}}} has no value`);
      if (text.replace(BRACES, "").includes("{{")) problems.push(`its ${field} can't be filled: a {{ is never closed`);
      return fill(text, ctx).text;
    });
    if (typeof got === "string") return got;
    problems.push(`its ${field} can't be filled: ${got.refuse.hint}`);
    return "";
  };
  const caption = filled("caption");
  return { caption, alt: filled("alt"), label: caption || filled("title") || figure.id, problems };
}

/** The values a figure starts from: its test's, or its run's, with those its first reveal group gives. */
function firstState(figure, { facts, values, runs }) {
  const spec = figure.data?.run;
  const test = spec?.test ?? figure.data?.test ?? facts?.example?.id;
  const run = spec && runs.find((r) => r.solution === spec.solution && r.test === test);
  const session = { facts, values };
  const given = { ...figure.data?.given, ...(figure.figures ?? [figure]).flatMap((f) => f.reveal ?? [])[0]?.given };
  const [state] = statesOf(figure, run ? runSession(session, run) : session);
  return { ...state, given: { ...given, ...derived({ ...figure.data, given }) } };
}
