// A project's symbols, read from the syntax trees of its Java, Python and JavaScript files: where each name is declared, where it is
// used, and which declaration a use most likely means. A heuristic with no types: the use's own function first, then its class, then
// its file and what the file imports, then the project. No DOM, so it is tested in Node (test/symbols.test.mjs).

import { javaLanguage } from "@codemirror/lang-java";
import { javascriptLanguage } from "@codemirror/lang-javascript";
import { pythonLanguage } from "@codemirror/lang-python";

import { languageForPath } from "./languages.js";

const PARSERS = { java: javaLanguage.parser, python: pythonLanguage.parser, javascript: javascriptLanguage.parser };

/** The languages whose files have symbols. */
export const SYMBOL_LANGUAGES = Object.freeze(Object.keys(PARSERS));

/** A file longer than this is left out: parsing it on every pause in typing would cost more than its symbols are worth. */
export const MAX_FILE_LENGTH = 400_000;

/** The nodes that are a name in code. A comment or a string is one token of its own, so a name in one is never among these. */
const NAME_NODES = {
  java: new Set(["Identifier", "Definition", "TypeName"]),
  python: new Set(["VariableName", "PropertyName"]),
  javascript: new Set(["VariableName", "VariableDefinition", "PropertyName", "PropertyDefinition"]),
};

const CLASS_NODES = {
  java: { ClassDeclaration: "class", InterfaceDeclaration: "interface", EnumDeclaration: "enum", RecordDeclaration: "record", AnnotationTypeDeclaration: "interface" },
  python: { ClassDefinition: "class" },
  javascript: { ClassDeclaration: "class", ClassExpression: "class" },
};

const FUNCTION_NODES = {
  java: new Set(["MethodDeclaration", "ConstructorDeclaration", "LambdaExpression"]),
  python: new Set(["FunctionDefinition", "LambdaExpression"]),
  javascript: new Set(["FunctionDeclaration", "FunctionExpression", "ArrowFunction", "MethodDeclaration"]),
};

/** Kinds a reference count is shown above. */
export const COUNTED_KINDS = new Set(["class", "interface", "enum", "record", "method", "function"]);

const CLASS_KINDS = new Set(["class", "interface", "enum", "record"]);

/**
 * @typedef {{from: number, to: number}} Range
 * @typedef {{name: string, kind: string, from: number, to: number, container: string | null, scope: Range | null, type: string | null,
 *   supers?: string[], module?: string | null, imported?: string | null}} Declaration
 *   `scope` is the function a local or parameter belongs to, null for anything a file or class declares. An import's `module` is what
 *   it names as written, `imported` the name it takes from it (null for the module itself).
 * @typedef {{language: string, declarations: Declaration[], names: Map<string, number[]>, notUses: Set<number>,
 *   throughClass: Map<number, string>, qualified: Set<number>, tree: any, text: string}} FileSymbols
 *   `names` holds every name's offsets in code; `notUses` those that declare or import; `throughClass` those reached through a
 *   capitalised name (`List.of`), with the name; `qualified` those reached through anything (`a.b`).
 */

/**
 * The symbols of one file.
 * @param {string} text
 * @param {string} language One of `SYMBOL_LANGUAGES`.
 * @returns {FileSymbols | null} Null for another language or a file too long to read.
 */
export function analyze(text, language) {
  const parser = PARSERS[language];
  if (!parser || text.length > MAX_FILE_LENGTH) return null;
  const tree = parser.parse(text);
  const out = { language, declarations: [], names: new Map(), notUses: new Set(), throughClass: new Map(), qualified: new Set(), tree, text };
  const classes = [];
  const functions = [];
  const nameNodes = NAME_NODES[language];
  const classNodes = CLASS_NODES[language];
  const functionNodes = FUNCTION_NODES[language];
  const read = (node) => text.slice(node.from, node.to);
  const declare = (node, kind, extra = {}) => {
    const scopeAt = extra.outer ? functions.length - 2 : functions.length - 1;
    const containerAt = extra.outerClass ? classes.length - 2 : classes.length - 1;
    const local = scopeAt >= 0 && !extra.member;
    const declaration = {
      name: read(node),
      kind: local && kind !== "parameter" && kind !== "import" ? "local" : kind,
      from: node.from,
      to: node.to,
      container: containerAt >= 0 && !local ? classes[containerAt].name : null,
      scope: local ? functions[scopeAt] : null,
      type: extra.type ?? null,
    };
    if (extra.supers) declaration.supers = extra.supers;
    if (kind === "import") {
      declaration.module = extra.module;
      declaration.imported = extra.imported ?? null;
    }
    out.declarations.push(declaration);
    out.notUses.add(node.from);
    return declaration;
  };
  const context = { language, read, declare, classes, functions, out };

  tree.iterate({
    enter: (ref) => {
      const name = ref.name;
      if (nameNodes.has(name)) {
        const word = read(ref);
        let list = out.names.get(word);
        if (!list) out.names.set(word, (list = []));
        list.push(ref.from);
        const node = ref.node;
        // `List.of`, `Math.max`: reached through a capitalised name, which is a use only if the project declares that class.
        const qualifier = qualifierOf(node, language);
        if (qualifier) out.qualified.add(ref.from);
        if (qualifier && /^[A-Z][\w$]*$/.test(read(qualifier))) out.throughClass.set(ref.from, read(qualifier));
        LEAVES[language](node, context);
        return;
      }
      if (classNodes[name]) classes.push({ name: className(ref.node, language, read), from: ref.from, to: ref.to, kind: classNodes[name] });
      if (functionNodes.has(name)) functions.push({ from: ref.from, to: ref.to });
    },
    leave: (ref) => {
      if (classNodes[ref.name]) classes.pop();
      if (functionNodes.has(ref.name)) functions.pop();
    },
  });
  return out;
}

function className(node, language, read) {
  const child = node.getChild(language === "java" ? "Definition" : language === "python" ? "VariableName" : "VariableDefinition");
  return child ? read(child) : "";
}

/** The type a Java declaration's node names first: `AppointmentRepository`, `List` of `List<Appointment>`. */
function javaType(node, read) {
  for (let child = node.firstChild; child; child = child.nextSibling) {
    if (child.name === "TypeName") return read(child);
    if (child.name === "GenericType" || child.name === "ScopedTypeName") {
      const inner = child.getChild("TypeName");
      if (inner) return read(inner);
    }
  }
  return null;
}

function childTypeNames(node, read) {
  const names = [];
  const walk = (n) => {
    for (let child = n.firstChild; child; child = child.nextSibling) {
      if (child.name === "TypeName") names.push(read(child));
      else if (child.name !== "TypeArguments") walk(child);
    }
  };
  walk(node);
  return names;
}

function inside(node, names, stop) {
  for (let up = node.parent; up; up = up.parent) {
    if (names.has(up.name)) return up;
    if (stop?.has(up.name)) return null;
  }
  return null;
}

const JAVA_IMPORTS = new Set(["ImportDeclaration", "PackageDeclaration"]);
const JS_IMPORTS = new Set(["ImportDeclaration"]);

function requiringDeclaration(node, read) {
  for (let up = node.parent; up; up = up.parent) if (up.name === "VariableDeclaration") return requiredModule(up, read) !== null;
  return false;
}

/** What a name node declares, if it declares anything, per language. */
const LEAVES = {
  java(node, { read, declare, out }) {
    if (node.name !== "Definition") {
      if (inside(node, JAVA_IMPORTS)) out.notUses.add(node.from);
      return;
    }
    const parent = node.parent;
    const kind = CLASS_NODES.java[parent.name];
    if (kind) {
      const supers = [];
      for (const part of ["Superclass", "SuperInterfaces", "ExtendsInterfaces"]) {
        const child = parent.getChild(part);
        if (child) supers.push(...childTypeNames(child, read));
      }
      declare(node, kind, { outerClass: true, member: true, supers });
      return;
    }
    switch (parent.name) {
      case "MethodDeclaration":
        declare(node, "method", { outer: true, member: true });
        return;
      case "ConstructorDeclaration":
      case "CompactConstructorDeclaration":
        declare(node, "constructor", { outer: true, member: true });
        return;
      case "VariableDeclarator": {
        const holder = parent.parent;
        const type = holder ? javaType(holder, read) : null;
        if (holder?.name === "LocalVariableDeclaration") declare(node, "local", { type });
        else declare(node, "field", { type, member: holder?.name === "FieldDeclaration" || holder?.name === "ConstantDeclaration" });
        return;
      }
      case "FormalParameter":
      case "SpreadParameter":
      case "CatchFormalParameter":
        declare(node, "parameter", { type: javaType(parent, read) });
        return;
      case "EnumConstant":
        declare(node, "constant", { member: true, type: null });
        return;
      case "RecordComponent":
        declare(node, "field", { member: true, type: javaType(parent, read) });
        return;
      default:
        if (parent.name.endsWith("ConstructorDeclaration")) declare(node, "constructor", { outer: true, member: true });
        else declare(node, "local", { type: javaType(parent, read) });
    }
  },

  python(node, { read, declare, out, classes, functions }) {
    if (node.name !== "VariableName") {
      // `self.slot = …` in a method declares the class's field `slot`, the first time.
      if (node.name === "PropertyName") pythonSelfField(node, { read, declare, classes, functions, out });
      return;
    }
    const parent = node.parent;
    const previous = node.prevSibling;
    switch (parent.name) {
      case "ClassDefinition":
        if (parent.getChild("VariableName")?.from === node.from) {
          const args = parent.getChild("ArgList");
          const supers = [];
          for (let child = args?.firstChild; child; child = child.nextSibling) {
            if (child.name === "VariableName") supers.push(read(child));
            if (child.name === "MemberExpression" && child.lastChild?.name === "PropertyName") supers.push(read(child.lastChild));
          }
          declare(node, "class", { outerClass: true, member: true, supers });
        }
        return;
      case "FunctionDefinition":
        if (parent.getChild("VariableName")?.from === node.from) {
          // The function is on the stack already: one more is a function inside a function, a local.
          const inClass = classes.length > 0 && functions.length < 2;
          declare(node, inClass ? "method" : "function", { outer: true, member: functions.length < 2 });
        }
        return;
      case "ParamList":
        if (previous?.name !== "AssignOp") declare(node, "parameter");
        return;
      case "ImportStatement":
        pythonImport(node, { read, declare, out });
        return;
      case "AssignStatement": {
        const lastAssign = lastChildNamed(parent, "AssignOp");
        if (lastAssign && node.from < lastAssign.from) {
          if (functions.length > 0) declare(node, "local");
          else declare(node, classes.length > 0 ? "field" : "variable", { member: true });
        }
        return;
      }
      default:
        // `for x in …`, `with … as f`, `except E as e`, a comprehension's variable.
        if (previous && (previous.name === "for" || previous.name === "as" || (previous.name === "," && afterFor(node)))) {
          if (functions.length > 0) declare(node, "local");
          else declare(node, "variable", { member: true });
        }
    }
  },

  javascript(node, { read, declare, out, functions }) {
    const parent = node.parent;
    const topLevel = functions.length === 0;
    if (node.name === "VariableDefinition") {
      // A class's or a function's own name is its direct child; anything deeper in one is a local of some kind.
      if (parent.name === "ClassDeclaration" || parent.name === "ClassExpression") {
        const base = parent.getChild("extends")?.nextSibling;
        declare(node, "class", { outerClass: true, member: true, supers: base ? [read(base)] : [] });
        return;
      }
      if (parent.name === "FunctionDeclaration") {
        declare(node, "function", { outer: true, member: functions.length < 2 });
        return;
      }
      for (let up = parent; up; up = up.parent) {
        switch (up.name) {
          case "ParamList":
            declare(node, "parameter");
            return;
          case "ImportDeclaration":
            javascriptImport(node, up, { read, declare });
            return;
          case "VariableDeclaration": {
            const required = requiredModule(up, read);
            if (required !== null) {
              const property = node.parent.name === "PatternProperty" ? node.parent.getChild("PropertyName") : null;
              const imported = node.parent.name === "PatternProperty" ? read(property ?? node) : null;
              declare(node, "import", { module: required, imported });
            } else {
              // `const f = () => {}` at the top is a function, with a count line as one has.
              const isFunction = topLevel && node.parent === up && hasFunctionValue(up);
              declare(node, isFunction ? "function" : topLevel ? "variable" : "local", { member: topLevel });
            }
            return;
          }
          default:
            if (FUNCTION_NODES.javascript.has(up.name) || up.name === "Script" || up.name.startsWith("Class")) {
              declare(node, topLevel ? "variable" : "local", { member: topLevel });
              return;
            }
        }
      }
      return;
    }
    // What an import names in its module (`a` of `import { a as b }`, `A` of `const { A: B } = require(…)`) is the import, not a use.
    if (inside(node, JS_IMPORTS) || (node.name === "PropertyName" && parent.name === "PatternProperty" && requiringDeclaration(node, read))) {
      out.notUses.add(node.from);
    }
    if (node.name === "PropertyDefinition") {
      // An object's key (`{name: 1}`) names nothing elsewhere; a shorthand one (`{ name }`) uses the variable.
      if (parent.name === "Property" && parent.getChild(":") && !hasFunctionValue(parent)) out.notUses.add(node.from);
      if (parent.name === "MethodDeclaration") declare(node, read(node) === "constructor" ? "constructor" : "method", { outer: true, member: true });
      else if (parent.name === "PropertyDeclaration") declare(node, "field", { member: true });
      else if (parent.name === "Property" && hasFunctionValue(parent)) declare(node, "method", { member: true });
      return;
    }
    if (node.name === "PropertyName" && parent.name === "MemberExpression" && node.prevSibling?.name === ".") {
      // `exports.bar = …`, `module.exports.bar = …`, and `this.count = …` in a class's method.
      const assignment = parent.parent;
      if (assignment?.name !== "AssignmentExpression" || assignment.firstChild?.from !== parent.from || assignment.firstChild?.to !== parent.to) return;
      const object = read(parent.firstChild);
      // `exports.f = f` only names what is declared already.
      const alias = assignment.lastChild?.name === "VariableName";
      if ((object === "exports" || object === "module.exports") && !alias) declare(node, hasFunctionValue(assignment) ? "function" : "variable", { member: true });
      else if (object === "this" && !out.declarations.some((d) => d.kind === "field" && d.name === read(node))) declare(node, "field", { member: true });
    }
  },
};

function lastChildNamed(node, name) {
  let found = null;
  for (let child = node.firstChild; child; child = child.nextSibling) if (child.name === name) found = child;
  return found;
}

function afterFor(node) {
  for (let back = node.prevSibling; back; back = back.prevSibling) {
    if (back.name === "for") return true;
    if (back.name !== "," && back.name !== "VariableName") return false;
  }
  return false;
}

function pythonSelfField(node, { read, declare, classes, functions, out }) {
  const member = node.parent;
  if (member?.name !== "MemberExpression" || read(member.firstChild) !== "self" || member.lastChild?.from !== node.from) return;
  const statement = member.parent;
  if (statement?.name !== "AssignStatement") return;
  const lastAssign = lastChildNamed(statement, "AssignOp");
  if (!lastAssign || member.from > lastAssign.from || classes.length === 0 || functions.length === 0) return;
  const container = classes[classes.length - 1].name;
  if (out.declarations.some((d) => d.kind === "field" && d.container === container && d.name === read(node))) return;
  declare(node, "field", { member: true });
}

/** `from clinic.queries import appointments as a`, `import os.path`: one import per name brought in. */
function pythonImport(node, { read, declare, out }) {
  out.notUses.add(node.from);
  const statement = node.parent;
  // Done once per statement, at its first name.
  if (statement.getChild("VariableName")?.from !== node.from) return;
  const parts = [];
  for (let child = statement.firstChild; child; child = child.nextSibling) parts.push(child);
  const importAt = parts.findIndex((p) => p.name === "import");
  const isFrom = parts[0]?.name === "from";
  const text = (from, to) => parts.slice(from, to).map((p) => read(p)).join("");
  if (isFrom) {
    const module = text(1, importAt);
    let i = importAt + 1;
    while (i < parts.length) {
      if (parts[i].name !== "VariableName") {
        i += 1;
        continue;
      }
      const imported = parts[i];
      let local = imported;
      if (parts[i + 1]?.name === "as" && parts[i + 2]?.name === "VariableName") {
        local = parts[i + 2];
        i += 2;
      }
      out.notUses.add(local.from);
      declareFrom(local, imported, module);
      i += 1;
    }
  } else {
    // `import a.b.c` brings `a`; `import a.b as c` brings `c`, the module a.b.
    let i = importAt + 1;
    while (i < parts.length) {
      let end = i;
      while (end < parts.length && parts[end].name !== "," && parts[end].name !== "as") end += 1;
      const module = text(i, end);
      if (parts[end]?.name === "as" && parts[end + 1]) {
        declare(parts[end + 1], "import", { module, imported: null, member: true });
        end += 2;
      } else if (parts[i]) {
        declare(parts[i], "import", { module: read(parts[i]), imported: null, member: true });
      }
      i = end + 1;
    }
  }
  function declareFrom(local, imported, module) {
    declare(local, "import", { module, imported: read(imported), member: true });
  }
}

function javascriptImport(node, statement, { read, declare }) {
  const source = statement.getChild("String");
  const module = source ? read(source).slice(1, -1) : "";
  const before = node.prevSibling;
  let imported = "default";
  if (before?.name === "as") {
    const what = before.prevSibling;
    imported = what?.name === "*" || read(what ?? node) === "*" ? null : read(what);
  } else if (node.parent.name === "ImportGroup") {
    imported = read(node);
  }
  declare(node, "import", { module, imported, member: true });
}

/** `require('../x')` as a declaration's value: its module, or null. */
function requiredModule(declaration, read) {
  const call = declaration.getChild("CallExpression");
  if (!call || read(call.firstChild) !== "require") return null;
  const string = call.getChild("ArgList")?.getChild("String");
  return string ? read(string).slice(1, -1) : null;
}

function hasFunctionValue(node) {
  for (let child = node.firstChild; child; child = child.nextSibling) {
    if (child.name === "ArrowFunction" || child.name === "FunctionExpression" || child.name === "ClassExpression") return true;
  }
  return false;
}

// MARK: - Where a name is used

/**
 * The name at `pos` in a file's tree: its node, and what it is reached through (`appointments` in `appointments.findDoctorOverlaps`).
 * @param {FileSymbols} file
 * @param {number} pos
 */
export function nameAt(file, pos) {
  const names = NAME_NODES[file.language];
  for (const side of [1, -1]) {
    const node = file.tree.resolveInner(pos, side);
    if (names.has(node.name)) return { node, name: file.text.slice(node.from, node.to), from: node.from, to: node.to, qualifier: qualifierOf(node, file.language) };
  }
  return null;
}

function qualifierOf(node, language) {
  const parent = node.parent;
  if (!parent) return null;
  if (language === "java") {
    if (parent.name === "MethodName") {
      const dot = parent.prevSibling;
      return dot?.name === "." ? dot.prevSibling : null;
    }
    if (parent.name === "FieldAccess" && node.prevSibling?.name === ".") return node.prevSibling.prevSibling;
    return null;
  }
  if (parent.name === "MemberExpression" && node.name === "PropertyName" && node.prevSibling?.name === ".") return parent.firstChild;
  return null;
}

/** Where a declaration's statement starts: its annotations or decorators included, so a line above it sits above them. */
export function declarationStart(symbols, declaration) {
  let node = symbols.tree.resolveInner(declaration.from, 1).parent;
  if (!node) return declaration.from;
  if (node.parent?.name === "DecoratedStatement") node = node.parent;
  return Math.min(node.from, declaration.from);
}

// MARK: - The project

/**
 * Where an offset is in a file: its 1-based line, its 0-based column in UTF-16 units (as the app counts a Search view hit's), and the
 * line's text.
 * @param {FileSymbols} symbols
 * @param {number} offset
 */
export function locate(symbols, offset) {
  const text = symbols.text;
  if (!symbols.lineStarts) {
    const starts = [0];
    for (let at = text.indexOf("\n"); at !== -1; at = text.indexOf("\n", at + 1)) starts.push(at + 1);
    symbols.lineStarts = starts;
  }
  const starts = symbols.lineStarts;
  let low = 0;
  let high = starts.length - 1;
  while (low < high) {
    const mid = (low + high + 1) >> 1;
    if (starts[mid] <= offset) low = mid;
    else high = mid - 1;
  }
  const start = starts[low];
  const end = low + 1 < starts.length ? starts[low + 1] - 1 : text.length;
  return { line: low + 1, column: offset - start, text: text.slice(start, end).replace(/\r$/, "") };
}

const dirname = (path) => path.slice(0, Math.max(0, path.lastIndexOf("/")));

function normalize(path) {
  const out = [];
  for (const part of path.split("/")) {
    if (part === "" || part === ".") continue;
    if (part === "..") out.pop();
    else out.push(part);
  }
  return out.join("/");
}

/**
 * Every file's symbols, read when first asked for and read again only when the file changed. A file is given as a key that changes
 * with its text (the editor's immutable document) and a way to get the text.
 */
export class SymbolIndex {
  /** @type {Map<string, {key: unknown, text: () => string, symbols?: FileSymbols | null}>} */
  #files = new Map();
  #generation = 0;
  #counts = null;
  #countsGeneration = -1;
  #classSet = null;
  #classesGeneration = -1;

  /**
   * Takes the project's files as they are now.
   * @param {Iterable<[string, {key: unknown, text: () => string}]>} files
   */
  sync(files) {
    const seen = new Set();
    for (const [path, file] of files) {
      seen.add(path);
      const known = this.#files.get(path);
      if (known && known.key === file.key) continue;
      this.#files.set(path, { key: file.key, text: file.text });
      this.#generation += 1;
    }
    for (const path of [...this.#files.keys()]) {
      if (!seen.has(path)) {
        this.#files.delete(path);
        this.#generation += 1;
      }
    }
  }

  /** Goes up whenever a file changes. */
  get generation() {
    return this.#generation;
  }

  get paths() {
    return [...this.#files.keys()].sort();
  }

  /** @returns {FileSymbols | null} */
  file(path) {
    const entry = this.#files.get(path);
    if (!entry) return null;
    if (entry.symbols === undefined) {
      const language = languageForPath(path);
      entry.symbols = SYMBOL_LANGUAGES.includes(language) ? analyze(entry.text(), language) : null;
    }
    return entry.symbols;
  }

  /**
   * Where the name at `pos` in `path` is declared.
   * @returns {{name: string, from: number, to: number, declaration: (Declaration & {path: string}) | null,
   *   targets: (Declaration & {path: string})[]} | null} Null when no name is there. `declaration` is set when the name is itself a
   *   declaration, and then `targets` is empty unless it is an import, whose targets are what it brings in.
   */
  definitions(path, pos) {
    const file = this.file(path);
    if (!file) return null;
    const at = nameAt(file, pos);
    if (!at) return null;
    const own = file.declarations.find((d) => d.from === at.from);
    if (own && own.kind !== "import") return { name: at.name, from: at.from, to: at.to, declaration: { ...own, path }, targets: [] };
    const targets = own ? this.#importTargets(path, own, 0) : at.qualifier ? this.#qualified(path, file, at) : this.#bare(path, file, at.name, at.from);
    return { name: at.name, from: at.from, to: at.to, declaration: own ? { ...own, path } : null, targets: dedupe(targets) };
  }

  /**
   * Every use of the name at `pos`: in its function when it is a local or a parameter there, else anywhere in the project. Declarations
   * and imports are no use.
   * @returns {{name: string, hits: {path: string, from: number, to: number}[]} | null}
   */
  usages(path, pos) {
    const file = this.file(path);
    if (!file) return null;
    const at = nameAt(file, pos);
    if (!at) return null;
    const own = file.declarations.find((d) => d.from === at.from);
    const local = own?.scope ? own : !at.qualifier ? this.#local(file, at.name, at.from) : null;
    if (local?.scope) return { name: at.name, hits: this.#hits(path, file, at.name, local.scope) };
    const hits = [];
    for (const other of this.paths) {
      const symbols = this.file(other);
      if (symbols) hits.push(...this.#hits(other, symbols, at.name, null));
    }
    return { name: at.name, hits };
  }

  /** How many times each name is used across the project, declarations and imports left out. */
  counts() {
    if (this.#countsGeneration === this.#generation && this.#counts) return this.#counts;
    const counts = new Map();
    const classes = this.#classNames();
    for (const path of this.paths) {
      const symbols = this.file(path);
      if (!symbols) continue;
      for (const [name, offsets] of symbols.names) {
        let n = 0;
        for (const offset of offsets) if (isUse(symbols, offset, classes, name)) n += 1;
        if (n > 0) counts.set(name, (counts.get(name) ?? 0) + n);
      }
    }
    this.#counts = counts;
    this.#countsGeneration = this.#generation;
    return counts;
  }

  /**
   * The declarations a count of uses is shown above: classes and the like, methods and functions, but not a constructor, a local
   * function, or a Python name with two underscores each side, which the language calls itself.
   */
  counted(path) {
    const symbols = this.file(path);
    if (!symbols) return [];
    return symbols.declarations.filter((d) => COUNTED_KINDS.has(d.kind) && !d.scope && !/^__.*__$/.test(d.name));
  }

  /** Every class, interface, enum and record the project declares, by name. */
  #classNames() {
    if (this.#classesGeneration === this.#generation && this.#classSet) return this.#classSet;
    const names = new Set();
    for (const path of this.paths) {
      for (const d of this.file(path)?.declarations ?? []) if (CLASS_KINDS.has(d.kind)) names.add(d.name);
    }
    this.#classSet = names;
    this.#classesGeneration = this.#generation;
    return names;
  }

  #hits(path, symbols, name, scope) {
    const offsets = symbols.names.get(name) ?? [];
    const hits = [];
    const classes = scope ? null : this.#classNames();
    for (const from of offsets) {
      if (classes ? !isUse(symbols, from, classes, name) : symbols.notUses.has(from)) continue;
      if (scope && (from < scope.from || from > scope.to)) continue;
      // `this.repo` is never the local `repo`.
      if (scope && qualifierOf(symbols.tree.resolveInner(from, 1), symbols.language)) continue;
      hits.push({ path, from, to: from + name.length });
    }
    return hits;
  }

  /** The innermost local or parameter named `name` whose function holds `pos`. */
  #local(file, name, pos) {
    let best = null;
    for (const d of file.declarations) {
      if (d.name !== name || !d.scope || pos < d.scope.from || pos > d.scope.to) continue;
      if (!best || d.scope.from > best.scope.from || (d.scope.from === best.scope.from && d.from < best.from)) best = d;
    }
    return best;
  }

  /** The classes that hold `pos`, innermost first. */
  #classesAt(file, pos) {
    const classes = file.declarations.filter((d) => CLASS_KINDS.has(d.kind));
    const holders = [];
    for (const c of classes) {
      const node = file.tree.resolveInner(c.from, 1).parent;
      if (node && pos >= node.from && pos <= node.to) holders.push({ name: c.name, from: node.from });
    }
    return holders.sort((a, b) => b.from - a.from).map((c) => c.name);
  }

  #bare(path, file, name, pos) {
    const local = this.#local(file, name, pos);
    if (local) return local.kind === "import" ? this.#importTargets(path, local, 0) : [{ ...local, path }];
    // Java reaches its class's members by bare name; Python and JavaScript reach them only through `self` and `this`.
    if (file.language === "java") {
      for (const cls of this.#classesAt(file, pos)) {
        const members = this.#members(cls, name);
        if (members.length > 0) return members;
      }
    }
    const top = file.declarations.filter((d) => d.name === name && !d.scope && d.container === null && d.kind !== "constructor");
    const imported = top.find((d) => d.kind === "import");
    if (imported) return this.#importTargets(path, imported, 0);
    if (top.length > 0) return top.map((d) => ({ ...d, path }));
    return this.#everywhere(name);
  }

  #qualified(path, file, at) {
    const hint = this.#hintFor(path, file, at.qualifier);
    if (hint?.type) {
      const members = this.#members(hint.type, at.name);
      if (members.length > 0) return members;
    }
    if (hint?.file) {
      const found = this.#topLevel(hint.file, at.name, 0);
      if (found.length > 0) return found;
    }
    // `json.load`, `axios.get`: a module from outside the project has nothing here to go to.
    if (hint?.outside) return [];
    return this.#everywhere(at.name);
  }

  /** What the thing before the dot is: a class (by its type or its name) or a file (a module it imports). */
  #hintFor(path, file, node) {
    const text = file.text.slice(node.from, node.to);
    if (text === "this" || text === "self" || text === "cls") {
      const cls = this.#classesAt(file, node.from)[0];
      return cls ? { type: cls } : null;
    }
    const simple = /^[A-Za-z_$][\w$]*$/.test(text);
    if (!simple) {
      // `this.appointments`, `self.repo`: a field of the class, by its type.
      const match = /^(this|self)\.([A-Za-z_$][\w$]*)$/.exec(text);
      if (!match) return null;
      const cls = this.#classesAt(file, node.from)[0];
      const field = cls ? this.#members(cls, match[2]).find((d) => d.type) : null;
      return field ? { type: field.type } : null;
    }
    const local = this.#local(file, text, node.from);
    if (local) {
      if (local.kind === "import") return this.#importHint(path, local);
      return local.type ? { type: local.type } : null;
    }
    for (const cls of this.#classesAt(file, node.from)) {
      const field = this.#members(cls, text).find((d) => d.kind === "field" || d.kind === "constant");
      if (field) return field.type ? { type: field.type } : null;
    }
    const top = file.declarations.find((d) => d.name === text && !d.scope && d.container === null);
    if (top?.kind === "import") return this.#importHint(path, top);
    if (top && CLASS_KINDS.has(top.kind)) return { type: text };
    if (this.#classes(text).length > 0) return { type: text };
    return null;
  }

  #importHint(path, declaration) {
    const target = this.#resolveImport(path, declaration);
    if (!target) return { outside: true };
    if (target.file && !target.name) return { file: target.file };
    const found = this.#topLevel(target.file, target.name, 0);
    const cls = found.find((d) => CLASS_KINDS.has(d.kind));
    return cls ? { type: cls.name } : null;
  }

  /** What an import brings in: the declaration it names in its module, or the module's file. */
  #importTargets(path, declaration, depth) {
    const target = this.#resolveImport(path, declaration);
    // A module from outside the project (`from json import load`, `import { get } from "axios"`): nothing here is what it brings.
    if (!target) return [];
    if (!target.name) return [{ name: target.file.slice(target.file.lastIndexOf("/") + 1), kind: "module", from: 0, to: 0, container: null, scope: null, type: null, path: target.file }];
    const found = this.#topLevel(target.file, target.name, depth + 1);
    return found.length > 0 ? found : this.#everywhere(target.name).filter((d) => d.kind !== "import");
  }

  /** A file's own top-level declaration of `name`, through its imports of it (a package's index re-exporting a class). */
  #topLevel(path, name, depth) {
    const file = this.file(path);
    if (!file || depth > 4) return [];
    const found = file.declarations.filter((d) => d.name === name && !d.scope && d.container === null);
    const own = found.filter((d) => d.kind !== "import");
    if (own.length > 0) return own.map((d) => ({ ...d, path }));
    const imported = found.find((d) => d.kind === "import");
    return imported ? this.#importTargets(path, imported, depth) : [];
  }

  /**
   * The file an import's module is, and the name it takes from it (null for the module itself). Null for a module from outside the
   * project.
   * @returns {{file: string, name: string | null} | null}
   */
  #resolveImport(path, declaration) {
    const module = declaration.module ?? "";
    const language = languageForPath(path);
    if (language === "python") {
      const dots = /^\.*/.exec(module)[0].length;
      const parts = module.slice(dots).split(".").filter(Boolean);
      const find = (segments) => {
        if (dots > 0) {
          let base = dirname(path);
          for (let i = 1; i < dots; i += 1) base = dirname(base);
          const rel = normalize([base, ...segments].join("/"));
          return [`${rel}.py`, `${rel}/__init__.py`].find((p) => this.#files.has(p)) ?? null;
        }
        const rel = segments.join("/");
        if (!rel) return null;
        return this.paths.find((p) => p === `${rel}.py` || p.endsWith(`/${rel}.py`)) ?? this.paths.find((p) => p === `${rel}/__init__.py` || p.endsWith(`/${rel}/__init__.py`)) ?? null;
      };
      if (declaration.imported) {
        const asModule = find([...parts, declaration.imported]);
        if (asModule) return { file: asModule, name: null };
        const file = find(parts);
        return file ? { file, name: declaration.imported } : null;
      }
      const file = find(parts);
      return file ? { file, name: null } : null;
    }
    if (language === "javascript") {
      if (!module.startsWith(".")) return null;
      const rel = normalize(`${dirname(path)}/${module}`);
      const file = [rel, `${rel}.js`, `${rel}.mjs`, `${rel}.cjs`, `${rel}/index.js`].find((p) => this.#files.has(p));
      if (!file) return null;
      return { file, name: declaration.imported === "default" ? null : declaration.imported };
    }
    return null;
  }

  #classes(name) {
    return this.#everywhere(name).filter((d) => CLASS_KINDS.has(d.kind));
  }

  /** Members named `name` of a class and of the classes it extends or implements, by name. */
  #members(className, name) {
    const out = [];
    const seen = new Set();
    const queue = [className];
    while (queue.length > 0 && seen.size < 12) {
      const cls = queue.shift();
      if (seen.has(cls)) continue;
      seen.add(cls);
      for (const path of this.paths) {
        const file = this.file(path);
        if (!file) continue;
        for (const d of file.declarations) {
          if (d.container === cls && d.name === name && !d.scope && d.kind !== "constructor") out.push({ ...d, path });
          if (d.name === cls && CLASS_KINDS.has(d.kind)) queue.push(...(d.supers ?? []));
        }
      }
    }
    return out;
  }

  /** Every declaration named `name` that isn't inside a function, classes first. */
  #everywhere(name) {
    const out = [];
    for (const path of this.paths) {
      const file = this.file(path);
      if (!file) continue;
      for (const d of file.declarations) if (d.name === name && !d.scope && d.kind !== "import") out.push({ ...d, path });
    }
    const rank = (d) => (CLASS_KINDS.has(d.kind) ? 0 : d.kind === "constructor" ? 2 : 1);
    return out.sort((a, b) => rank(a) - rank(b));
  }
}

/**
 * A name in code that is a use of what the project declares under it: no declaration or import, not reached through a class from
 * outside the project (`List.of`), and not a function's own local or parameter of that name.
 */
function isUse(symbols, offset, classes, name) {
  if (symbols.notUses.has(offset)) return false;
  const through = symbols.throughClass.get(offset);
  if (through !== undefined && !classes.has(through)) return false;
  if (symbols.qualified.has(offset)) return true;
  if (!symbols.localScopes) {
    symbols.localScopes = new Map();
    for (const d of symbols.declarations) {
      if (!d.scope) continue;
      if (!symbols.localScopes.has(d.name)) symbols.localScopes.set(d.name, []);
      symbols.localScopes.get(d.name).push(d.scope);
    }
  }
  return !(symbols.localScopes.get(name) ?? []).some((scope) => offset >= scope.from && offset <= scope.to);
}

/** Each declaration once, and no constructor beside its own class: `new TimeRange(…)` means the class. */
function dedupe(targets) {
  const seen = new Set();
  const classes = new Set(targets.filter((t) => CLASS_KINDS.has(t.kind)).map((t) => t.name));
  return targets.filter((t) => {
    if (t.kind === "constructor" && classes.has(t.name)) return false;
    const key = `${t.path}:${t.from}`;
    if (seen.has(key)) return false;
    seen.add(key);
    return true;
  });
}
