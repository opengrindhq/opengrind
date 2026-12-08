import { cpp } from "@codemirror/lang-cpp";
import { java } from "@codemirror/lang-java";
import { javascript } from "@codemirror/lang-javascript";
import { json } from "@codemirror/lang-json";
import { markdown } from "@codemirror/lang-markdown";
import { python } from "@codemirror/lang-python";
import { SQLite, keywordCompletionSource, sql } from "@codemirror/lang-sql";
import { xml } from "@codemirror/lang-xml";
import { yaml } from "@codemirror/lang-yaml";
import { LanguageSupport } from "@codemirror/language";

import { KEYWORD_SOURCES, keywordSource } from "./autocomplete.js";

// What the Autocomplete switch offers besides the document's words: the language's keywords and nothing that writes code. The
// packs' own lists for Python and JavaScript bring snippets and the runtime's global names, so those keep their own lists here;
// SQL's keywords are the pack's.
const KEYWORDS = {
  python: "False None True and as assert async await break class continue def del elif else except finally for from global if import in is lambda nonlocal not or pass raise return try while with yield",
  cpp: "alignas alignof and auto bool break case catch char class const consteval constexpr const_cast continue decltype default delete do double dynamic_cast else enum explicit export extern false final float for friend goto if inline int long mutable namespace new noexcept not nullptr operator or override private protected public register reinterpret_cast return short signed sizeof static static_assert static_cast struct switch template this throw true try typedef typeid typename union unsigned using virtual void volatile while",
  java: "abstract assert boolean break byte case catch char class const continue default do double else enum extends false final finally float for goto if implements import instanceof int interface long native new null package private protected public record return short static strictfp super switch synchronized this throw throws transient true try var void volatile while yield",
  javascript: "async await break case catch class const continue debugger default delete do else export extends false finally for function if import in instanceof let new null of return static super switch this throw true try typeof undefined var void while with yield",
};

/** The language with a keyword source added as language data, which only the Autocomplete switch reads. */
function withKeywords(support, source) {
  return new LanguageSupport(support.language, [support.support, support.language.data.of({ [KEYWORD_SOURCES]: [source] })]);
}

const listed = (id) => keywordSource(KEYWORDS[id].split(" "));

// Identifiers match `CodeLanguage` raw values in OpenGrindCore (Model/Session.swift), so Swift
// can pass `language.rawValue` straight through.
const factories = {
  python: () => withKeywords(python(), listed("python")),
  cpp: () => withKeywords(cpp(), listed("cpp")),
  java: () => withKeywords(java(), listed("java")),
  javascript: () => withKeywords(javascript(), listed("javascript")),
  // SQL questions are answered in SQLite.
  sql: () => withKeywords(sql({ dialect: SQLite }), keywordCompletionSource(SQLite, true)),
};

// A project's other files: coloured by what they are, never as the session's language.
const fileFactories = {
  // A fenced block that names one of the editor's languages is coloured as that language.
  markdown: () => markdown({ codeLanguages: (info) => fenceLanguage(info) }),
  json: () => json(),
  xml: () => xml(),
  yaml: () => yaml(),
  // Anything else (.properties, .txt, .env): plain text, no colours.
  plain: () => [],
};

/** Language identifiers the editor accepts, in display order. */
export const LANGUAGE_IDS = Object.freeze(Object.keys(factories));

/** What a project file can be coloured as besides those: other kinds of file, and plain text. */
export const FILE_LANGUAGE_IDS = Object.freeze(Object.keys(fileFactories));

// One LanguageSupport per language for the page's lifetime: reconfiguring with the same
// instance lets CodeMirror keep its parser caches instead of rebuilding them.
const cache = new Map();

/**
 * Throws a TypeError naming the accepted values unless `id` is a supported language.
 * @param {unknown} id
 * @returns {string}
 */
export function checkLanguage(id) {
  if (typeof id !== "string" || !Object.hasOwn(factories, id)) {
    throw new TypeError(`unknown language ${JSON.stringify(id)}; expected one of ${LANGUAGE_IDS.join(", ")}`);
  }
  return id;
}

/**
 * The CodeMirror language extension (syntax, indentation rules, bracket and comment
 * tokens) for a language identifier, or for a kind of file.
 * @param {string} id
 */
export function languageSupport(id) {
  const factory = typeof id === "string" && Object.hasOwn(fileFactories, id) ? fileFactories[id] : factories[checkLanguage(id)];
  if (!cache.has(id)) cache.set(id, factory());
  return cache.get(id);
}

const BY_EXTENSION = {
  py: "python",
  cpp: "cpp",
  cc: "cpp",
  cxx: "cpp",
  hpp: "cpp",
  h: "cpp",
  java: "java",
  js: "javascript",
  mjs: "javascript",
  cjs: "javascript",
  sql: "sql",
  md: "markdown",
  markdown: "markdown",
  json: "json",
  xml: "xml",
  yaml: "yaml",
  yml: "yaml",
};

const FENCE_NAMES = {
  python: "python",
  py: "python",
  cpp: "cpp",
  "c++": "cpp",
  java: "java",
  javascript: "javascript",
  js: "javascript",
  sql: "sql",
  json: "json",
  xml: "xml",
  yaml: "yaml",
  yml: "yaml",
};

function fenceLanguage(info) {
  const id = FENCE_NAMES[String(info).trim().toLowerCase()];
  return id ? languageSupport(id).language : null;
}

/**
 * The language of a project file, from its extension. A file of a kind the editor doesn't
 * know is plain text: a README coloured as Java lights up its prose.
 * @param {string} path
 */
export function languageForPath(path) {
  const name = path.slice(path.lastIndexOf("/") + 1);
  const dot = name.lastIndexOf(".");
  if (dot <= 0) return "plain";
  return BY_EXTENSION[name.slice(dot + 1).toLowerCase()] ?? "plain";
}
