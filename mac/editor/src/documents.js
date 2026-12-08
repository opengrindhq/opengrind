// The open documents of a project: one CodeMirror state per file. A state holds the file's text,
// undo history, selection and highlights, so keeping the state is what keeps all of them per file.
// No DOM here, so it is tested in Node (test/documents.test.mjs).

/**
 * @typedef {{path: string, code: string}} ProjectFile
 * @typedef {{state: import("@codemirror/state").EditorState, scroll: unknown, generation: number}} Entry
 */

function checkPath(path) {
  if (typeof path !== "string" || path.length === 0) throw new TypeError(`path must be a non-empty string, got ${JSON.stringify(path)}`);
  return path;
}

export class ProjectDocuments {
  /** @type {Map<string, Entry>} */
  #entries = new Map();
  #createState;
  #generation;

  /** The file on screen. Its entry's state is out of date until `store` is called: the view holds the live one. */
  active = null;

  /**
   * @param {(code: string, path: string) => import("@codemirror/state").EditorState} createState
   * @param {() => number} generation The settings generation a state just made is up to date with.
   */
  constructor(createState, generation) {
    this.#createState = createState;
    this.#generation = generation;
  }

  /** @param {ProjectFile[]} files @param {string} active */
  replaceAll(files, active) {
    if (!Array.isArray(files) || files.length === 0) throw new TypeError("a project has at least one file");
    checkPath(active);
    const entries = new Map();
    for (const file of files) {
      if (typeof file?.code !== "string") throw new TypeError(`code of ${JSON.stringify(file?.path)} must be a string`);
      entries.set(checkPath(file.path), this.#entry(file.code, file.path));
    }
    if (!entries.has(active)) throw new RangeError(`no file ${JSON.stringify(active)} in the project`);
    this.#entries = entries;
    this.active = active;
  }

  get paths() {
    return [...this.#entries.keys()];
  }

  has(path) {
    return this.#entries.has(path);
  }

  entry(path) {
    const entry = this.#entries.get(path);
    if (!entry) throw new RangeError(`no file ${JSON.stringify(path)} in the project`);
    return entry;
  }

  /** Keeps what the view holds for `path` before it shows another file. */
  store(path, state, scroll) {
    const entry = this.entry(path);
    entry.state = state;
    entry.scroll = scroll;
  }

  add(path, code) {
    checkPath(path);
    if (typeof code !== "string") throw new TypeError(`code must be a string, got ${typeof code}`);
    if (this.#entries.has(path)) throw new RangeError(`${JSON.stringify(path)} already exists`);
    this.#entries.set(path, this.#entry(code, path));
  }

  remove(path) {
    if (path === this.active) throw new RangeError("show another file before removing this one");
    this.entry(path);
    this.#entries.delete(path);
  }

  rename(from, to) {
    checkPath(to);
    const entry = this.entry(from);
    if (from === to) return entry;
    if (this.#entries.has(to)) throw new RangeError(`${JSON.stringify(to)} already exists`);
    this.#entries.delete(from);
    this.#entries.set(to, entry);
    if (this.active === from) this.active = to;
    return entry;
  }

  /**
   * Every file's text.
   * @param {import("@codemirror/state").EditorState} liveState The view's state, for the active file.
   * @returns {Record<string, string>}
   */
  texts(liveState) {
    const out = {};
    for (const [path, entry] of this.#entries) {
      out[path] = (path === this.active ? liveState : entry.state).doc.toString();
    }
    return out;
  }

  /**
   * Every file's document, which is immutable: an unchanged file keeps the same one, so it can key what was read from it.
   * @param {import("@codemirror/state").EditorState} liveState The view's state, for the active file.
   * @returns {Map<string, import("@codemirror/state").Text>}
   */
  docs(liveState) {
    const out = new Map();
    for (const [path, entry] of this.#entries) out.set(path, (path === this.active ? liveState : entry.state).doc);
    return out;
  }

  /** Runs `change` on the states of every file but the active one. */
  updateInactive(change) {
    for (const [path, entry] of this.#entries) {
      if (path !== this.active) entry.state = change(entry.state);
    }
  }

  #entry(code, path) {
    return { state: this.#createState(code, path), scroll: null, generation: this.#generation() };
  }
}
