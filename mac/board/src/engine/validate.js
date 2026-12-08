// A small JSON Schema validator, so the page checks what a model wrote (a drawer's figure, formats/figure.json engine.drawer)
// with no install, and the engine's tests run with plain `node --test`. It knows the keywords formats/ and
// src/engine/contracts/ use and throws on any other, so a schema that grows a new keyword can't pass silently. Lengths count
// code points, as Python's jsonschema does. A schema with its prose stripped (formats.js) validates the same.

const ANNOTATIONS = new Set(["$schema", "$id", "$defs", "title", "description", "$comment", "default", "examples"]);
const KNOWN = new Set([
  ...ANNOTATIONS,
  "$ref", "type", "enum", "const", "pattern", "minLength", "maxLength", "minimum", "maximum", "exclusiveMinimum",
  "exclusiveMaximum", "minItems", "maxItems", "items", "properties", "required", "additionalProperties", "propertyNames",
  "maxProperties", "minProperties", "allOf", "anyOf", "oneOf", "not", "if", "then", "else",
]);

const typeOf = (value) => {
  if (value === null) return "null";
  if (Array.isArray(value)) return "array";
  if (Number.isInteger(value)) return "integer";
  return typeof value;
};
const isType = (value, type) => type === typeOf(value) || (type === "number" && typeof value === "number");
const equal = (a, b) => JSON.stringify(a) === JSON.stringify(b);
const codePoints = (s) => [...s].length;

/**
 * A validator over `schemas` (a Map from $id to schema). validate(schemaOrId, value) returns a list
 * of problems, each "path: what", empty when the value is valid.
 */
export function validator(schemas) {
  const patterns = new Map();
  const regex = (source) => {
    if (!patterns.has(source)) patterns.set(source, new RegExp(source, "u"));
    return patterns.get(source);
  };

  /** [schema, root] that a $ref points at, from inside `root`. */
  function deref(ref, root) {
    const [base, fragment = ""] = ref.split("#");
    const doc = base ? schemas.get(base) : root;
    if (!doc) throw new Error(`validate: unknown schema ${base}`);
    let node = doc;
    for (const piece of fragment.split("/").filter(Boolean)) {
      node = node?.[piece.replace(/~1/g, "/").replace(/~0/g, "~")];
    }
    if (node === undefined) throw new Error(`validate: ${ref} points at nothing`);
    return [node, doc];
  }

  function check(schema, value, at, root, problems) {
    if (schema === true) return;
    if (schema === false) return void problems.push(`${at}: not allowed`);
    for (const key of Object.keys(schema)) if (!KNOWN.has(key)) throw new Error(`validate: keyword ${key} at ${at} is not supported`);
    if (schema.$ref) {
      const [target, targetRoot] = deref(schema.$ref, root);
      check(target, value, at, targetRoot, problems);
    }
    if (schema.type !== undefined) {
      const types = Array.isArray(schema.type) ? schema.type : [schema.type];
      if (!types.some((t) => isType(value, t))) return void problems.push(`${at}: is ${typeOf(value)}, not ${types.join(" or ")}`);
    }
    if (schema.enum && !schema.enum.some((v) => equal(v, value))) problems.push(`${at}: ${JSON.stringify(value)} is not one of ${JSON.stringify(schema.enum)}`);
    if ("const" in schema && !equal(schema.const, value)) problems.push(`${at}: is not ${JSON.stringify(schema.const)}`);
    if (typeof value === "string") {
      if (schema.pattern && !regex(schema.pattern).test(value)) problems.push(`${at}: ${JSON.stringify(value)} does not match ${schema.pattern}`);
      if (schema.minLength !== undefined && codePoints(value) < schema.minLength) problems.push(`${at}: shorter than ${schema.minLength}`);
      if (schema.maxLength !== undefined && codePoints(value) > schema.maxLength) problems.push(`${at}: longer than ${schema.maxLength}`);
    }
    if (typeof value === "number") {
      if (schema.minimum !== undefined && value < schema.minimum) problems.push(`${at}: below ${schema.minimum}`);
      if (schema.maximum !== undefined && value > schema.maximum) problems.push(`${at}: above ${schema.maximum}`);
      if (schema.exclusiveMinimum !== undefined && value <= schema.exclusiveMinimum) problems.push(`${at}: not above ${schema.exclusiveMinimum}`);
      if (schema.exclusiveMaximum !== undefined && value >= schema.exclusiveMaximum) problems.push(`${at}: not below ${schema.exclusiveMaximum}`);
    }
    if (Array.isArray(value)) {
      if (schema.minItems !== undefined && value.length < schema.minItems) problems.push(`${at}: fewer than ${schema.minItems} items`);
      if (schema.maxItems !== undefined && value.length > schema.maxItems) problems.push(`${at}: more than ${schema.maxItems} items`);
      if (schema.items !== undefined) value.forEach((item, i) => check(schema.items, item, `${at}/${i}`, root, problems));
    }
    if (value && typeof value === "object" && !Array.isArray(value)) {
      const keys = Object.keys(value);
      for (const name of schema.required ?? []) if (!(name in value)) problems.push(`${at}: lacks ${name}`);
      if (schema.maxProperties !== undefined && keys.length > schema.maxProperties) problems.push(`${at}: more than ${schema.maxProperties} keys`);
      if (schema.minProperties !== undefined && keys.length < schema.minProperties) problems.push(`${at}: fewer than ${schema.minProperties} keys`);
      for (const key of keys) {
        if (schema.propertyNames !== undefined) check(schema.propertyNames, key, `${at}/${key} (name)`, root, problems);
        if (schema.properties && key in schema.properties) check(schema.properties[key], value[key], `${at}/${key}`, root, problems);
        // A key no schema takes is the object's problem, as Python's jsonschema places it.
        else if (schema.additionalProperties === false) problems.push(`${at}: takes no key ${key}`);
        else if (schema.additionalProperties !== undefined) check(schema.additionalProperties, value[key], `${at}/${key}`, root, problems);
      }
    }
    for (const sub of schema.allOf ?? []) check(sub, value, at, root, problems);
    if (schema.anyOf && !schema.anyOf.some((sub) => run(sub, value, at, root).length === 0)) problems.push(`${at}: matches none of anyOf`);
    if (schema.oneOf) {
      const results = schema.oneOf.map((sub) => run(sub, value, at, root));
      const passing = results.filter((r) => r.length === 0).length;
      if (passing !== 1) {
        const closest = results.reduce((a, b) => (b.length < a.length ? b : a));
        problems.push(passing ? `${at}: matches ${passing} of oneOf` : `${at}: matches none of oneOf; nearest: ${closest.slice(0, 3).join("; ")}`);
      }
    }
    if (schema.not !== undefined && run(schema.not, value, at, root).length === 0) problems.push(`${at}: matches what not forbids`);
    if (schema.if !== undefined) {
      const branch = run(schema.if, value, at, root).length === 0 ? schema.then : schema.else;
      if (branch !== undefined) check(branch, value, at, root, problems);
    }
  }

  function run(schema, value, at, root) {
    const problems = [];
    check(schema, value, at, root, problems);
    return problems;
  }

  const schemaOf = (schemaOrId) => {
    const schema = typeof schemaOrId === "string" ? schemas.get(schemaOrId) : schemaOrId;
    if (!schema) throw new Error(`validate: unknown schema ${schemaOrId}`);
    return schema;
  };

  return {
    validate(schemaOrId, value) {
      const schema = schemaOf(schemaOrId);
      return run(schema, value, "", schema);
    },
    /**
     * The problems of value against the definition $defs[name] of a schema, each {at, what}: at is the path to the value as
     * Python's jsonschema writes absolute_path, its pieces joined by "/" with no slash in front ("" for the value itself).
     */
    problemsAt(schemaOrId, name, value) {
      const schema = schemaOf(schemaOrId);
      return run({ $ref: `#/$defs/${name}` }, value, "", schema).map((p) => {
        const cut = p.indexOf(": ");
        return { at: p.slice(0, cut).replace(/^\//, "").replace(/ \(name\)$/, ""), what: p.slice(cut + 2) };
      });
    },
  };
}
