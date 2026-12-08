// Aliases: each named builder of formats/figure.json written out as the builder it stands for (package P3).
//
// An alias is never stored. A view of formats/cues.json names one, and the engine writes the builder
// with the value in place of <value> and a name in place of <name>.

import { figure as RULES } from "./formats.js";

const ALIASES = Object.fromEntries(Object.entries(RULES.aliases).filter(([, spec]) => spec && typeof spec === "object" && !Array.isArray(spec)));

/** The names of every alias. */
export const aliasNames = () => Object.keys(ALIASES);

/**
 * The builder an alias stands for, with value (a placeholder, "{{in.x}}") and name (a run's variable)
 * filled in; null for an alias this client doesn't know (figure.json open.alias: the type's default).
 */
export function builderOf(alias, value, name = "") {
  const spec = ALIASES[alias];
  if (!spec) return null;
  const fillIn = (node) => {
    if (typeof node === "string") return node.replaceAll("<value>", value).replaceAll("<name>", name);
    if (Array.isArray(node)) return node.map(fillIn);
    if (node && typeof node === "object") return Object.fromEntries(Object.entries(node).map(([k, v]) => [k, fillIn(v)]));
    return node;
  };
  return fillIn(spec);
}
