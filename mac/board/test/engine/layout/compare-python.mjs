// The width comparison with the chapters' Python layouts that the states and classes tests share
// (package P7): both measure with Python's fixed widths, so the widths compare placement and routing,
// not fonts.

import { layout } from "../../../src/engine/layout/index.js";
import { planOf, pythonJob, pythonMeasure, pythonWidths, resolveWritten } from "./network-kit.mjs";

/** [id, ours, Python's] for each figure Python's layout can take and lays out by the same rules. */
export function widthsAgainstPython(exe, figures) {
  const measure = pythonMeasure();
  const jobs = [];
  const ours = [];
  for (const figure of figures) {
    const job = pythonJob(figure);
    if (!job) continue;
    const untitled = structuredClone(figure);
    delete untitled.title;
    // The chapters' layouts draw no groups, so neither does this side of the comparison.
    delete untitled.network.groups;
    const resolved = resolveWritten(untitled);
    const laid = layout([resolved], { room: "page", plan: planOf(resolved), measure });
    jobs.push(job);
    ours.push([figure.id, laid.inner[2]]);
  }
  const theirs = jobs.length ? pythonWidths(exe, jobs) : [];
  return ours.flatMap(([id, w], i) => (theirs[i][1] ? [[id, w, theirs[i][0]]] : []));
}
