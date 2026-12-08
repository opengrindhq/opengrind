import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { history, undo } from "@codemirror/commands";
import { EditorState } from "@codemirror/state";

import { ProjectDocuments } from "../src/documents.js";
import { languageForPath } from "../src/languages.js";

const make = () => new ProjectDocuments((code) => EditorState.create({ doc: code, extensions: [history()] }), () => 0);
const typed = (state, text) => state.update({ changes: { from: state.doc.length, insert: text }, userEvent: "input.type" }).state;
function undone(state) {
  let out = state;
  undo({ state, dispatch: (tr) => (out = tr.state) });
  return out;
}

describe("ProjectDocuments", () => {
  test("each file keeps its own text and undo history", () => {
    const docs = make();
    docs.replaceAll([{ path: "a.py", code: "a" }, { path: "b.py", code: "b" }], "a.py");
    const a = typed(docs.entry("a.py").state, "1");
    docs.store("a.py", a, null);
    docs.store("b.py", typed(docs.entry("b.py").state, "2"), null);
    assert.equal(undone(docs.entry("a.py").state).doc.toString(), "a");
    assert.equal(docs.entry("b.py").state.doc.toString(), "b2", "undoing one file leaves the other");
  });

  test("texts reads the active file from the view's state", () => {
    const docs = make();
    docs.replaceAll([{ path: "a.py", code: "a" }, { path: "b.py", code: "b" }], "a.py");
    const live = typed(docs.entry("a.py").state, "!");
    assert.deepEqual(docs.texts(live), { "a.py": "a!", "b.py": "b" });
  });

  test("a rename keeps the document, and the active name follows", () => {
    const docs = make();
    docs.replaceAll([{ path: "a.py", code: "a" }, { path: "b.py", code: "b" }], "a.py");
    const before = docs.entry("a.py").state;
    docs.rename("a.py", "pkg/c.py");
    assert.equal(docs.active, "pkg/c.py");
    assert.equal(docs.entry("pkg/c.py").state, before);
    assert.equal(docs.has("a.py"), false);
    assert.throws(() => docs.rename("b.py", "pkg/c.py"), /already exists/);
  });

  test("the active file can't be removed, and unknown files are refused", () => {
    const docs = make();
    docs.replaceAll([{ path: "a.py", code: "a" }, { path: "b.py", code: "b" }], "a.py");
    assert.throws(() => docs.remove("a.py"), /show another file/);
    docs.remove("b.py");
    assert.deepEqual(docs.paths, ["a.py"]);
    assert.throws(() => docs.entry("b.py"), /no file/);
    assert.throws(() => docs.add("a.py", ""), /already exists/);
    assert.throws(() => docs.replaceAll([], "a.py"), /at least one file/);
    assert.throws(() => docs.replaceAll([{ path: "a.py", code: "a" }], "b.py"), /no file/);
  });
});

describe("languageForPath", () => {
  test("goes by the extension, headers included", () => {
    assert.equal(languageForPath("models/spot.py"), "python");
    assert.equal(languageForPath("a.hpp"), "cpp");
    assert.equal(languageForPath("a.h"), "cpp");
    assert.equal(languageForPath("a.cpp"), "cpp");
    assert.equal(languageForPath("Spot.java"), "java");
    assert.equal(languageForPath("a.js"), "javascript");
    assert.equal(languageForPath("schema.sql"), "sql");
  });

  test("a project's other files by their kind", () => {
    assert.equal(languageForPath("README.md"), "markdown");
    assert.equal(languageForPath("docs/Notes.MD"), "markdown");
    assert.equal(languageForPath("package.json"), "json");
    assert.equal(languageForPath("pom.xml"), "xml");
    assert.equal(languageForPath("app.yaml"), "yaml");
    assert.equal(languageForPath("ci.yml"), "yaml");
  });

  test("anything else is plain text, never the session's language", () => {
    assert.equal(languageForPath("src/main/resources/application.properties"), "plain");
    assert.equal(languageForPath("requirements.txt"), "plain");
    assert.equal(languageForPath(".env"), "plain");
    assert.equal(languageForPath("README"), "plain");
    assert.equal(languageForPath("v1.2/Makefile"), "plain", "a dot in a folder's name is no extension");
  });
});
