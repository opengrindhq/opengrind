// The engine's JSON Schema validator (src/engine/validate.js), with the schemas the engine's tests check against read from
// disk.

import { readFileSync } from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

import { validator as engineValidator } from "../../src/engine/validate.js";

const here = path.dirname(fileURLToPath(import.meta.url));
export const ROOT = path.resolve(here, "../../../..");
export const CONTRACTS = path.resolve(here, "../../src/engine/contracts");

const loadJSON = (file) => JSON.parse(readFileSync(file, "utf8"));

/** The schemas the engine's tests check against, by $id. */
export function registry() {
  const schemas = [
    loadJSON(path.join(ROOT, "formats/figure.schema.json")),
    loadJSON(path.join(ROOT, "formats/board.schema.json")),
    loadJSON(path.join(CONTRACTS, "resolved.schema.json")),
    loadJSON(path.join(CONTRACTS, "laid.schema.json")),
  ];
  return new Map(schemas.map((s) => [s.$id, s]));
}

/**
 * A validator over `schemas` (a Map from $id to schema). validate(schemaOrId, value) returns a list
 * of problems, each "path: what", empty when the value is valid.
 */
export const validator = (schemas = registry()) => engineValidator(schemas);

/** The ids of the engine's two contracts and the formats they lean on. */
export const IDS = {
  figure: "opengrind/figure.schema.json",
  board: "opengrind/board.schema.json",
  resolved: "opengrind/engine/resolved.schema.json",
  laid: "opengrind/engine/laid.schema.json",
};
