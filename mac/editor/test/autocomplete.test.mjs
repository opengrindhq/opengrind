import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { CompletionContext } from "@codemirror/autocomplete";
import { ensureSyntaxTree } from "@codemirror/language";
import { EditorSelection, EditorState, Text } from "@codemirror/state";
import { keymap } from "@codemirror/view";

import { KEYWORD_SOURCES, autocompleteExtension, completionSources, keywordSource, wordSource } from "../src/autocomplete.js";
import { LANGUAGE_IDS, languageSupport } from "../src/languages.js";

/** What the list would offer with the cursor at the end of `doc` (or at the `|` in it). */
async function offered(id, doc, { others = [], explicit = false } = {}) {
  const cursor = doc.includes("|") ? doc.indexOf("|") : doc.length;
  const text = doc.replace("|", "");
  const state = EditorState.create({ doc: text, selection: { anchor: cursor }, extensions: [languageSupport(id)] });
  ensureSyntaxTree(state, state.doc.length, 5000);
  const context = new CompletionContext(state, cursor, explicit);
  // CodeMirror asks every source and joins what they return.
  let found = null;
  for (const source of completionSources(() => others.map((t) => Text.of(t.split("\n"))))) {
    const result = await source(context);
    if (!result) continue;
    found ??= { from: result.from, labels: [], types: new Set() };
    for (const option of result.options) {
      if (!found.labels.includes(option.label)) found.labels.push(option.label);
      found.types.add(option.type);
    }
  }
  return found;
}

describe("autocomplete", () => {
  test("offers the words of the document, once each", async () => {
    const result = await offered("python", "def total_cost(items):\n    return total_cost(items) + tot");
    assert.deepEqual(result.labels.filter((l) => l.startsWith("tot")), ["total_cost"]);
    assert.equal(result.from, "def total_cost(items):\n    return total_cost(items) + ".length);
  });

  test("the word being typed is not offered to itself", async () => {
    const result = await offered("python", "visited = set()\nvis");
    assert.ok(result.labels.includes("visited"));
    assert.ok(!result.labels.includes("vis"));
    const alone = await offered("python", "queue_len = 1\nqueue_l|");
    assert.ok(!alone.labels.includes("queue_l"));
    // Spelled once, and by the cursor's own word: nothing else spells it.
    const sole = await offered("python", "solo_name|", { explicit: true });
    assert.ok(!sole.labels.includes("solo_name"));
  });

  test("a word spelled elsewhere is offered whole when the cursor is inside it", async () => {
    const result = await offered("python", "frontier = []\nfront|ier");
    assert.ok(result.labels.includes("frontier"));
  });

  test("words of the project's other files are offered too", async () => {
    const result = await offered("java", "class Main {\n  void run() { Inventory inv = new Inv", { others: ["class InventoryLedger {}"] });
    assert.ok(result.labels.includes("InventoryLedger"));
    assert.ok(result.labels.includes("Inventory"));
  });

  test("keywords of each language come with the words", async () => {
    const expected = { python: "lambda", cpp: "constexpr", java: "synchronized", javascript: "debugger", sql: "SELECT" };
    for (const id of LANGUAGE_IDS) {
      const prefix = expected[id].slice(0, 3).toLowerCase();
      const result = await offered(id, `${prefix}`, { explicit: true });
      assert.ok(result, id);
      assert.ok(result.labels.some((l) => l.toLowerCase() === expected[id].toLowerCase()), `${id} offers ${expected[id]}`);
      assert.ok(result.types.has("keyword"), `${id}: as keywords`);
    }
  });

  test("the keywords are the language's own: Python's list has no print, JavaScript's has no snippet", async () => {
    for (const id of ["python", "javascript"]) {
      const state = EditorState.create({ doc: "", extensions: [languageSupport(id)] });
      const sources = state.languageDataAt(KEYWORD_SOURCES, 0).flat();
      assert.equal(sources.length, 1);
      const context = new CompletionContext(state, 0, true);
      const labels = sources[0](context).options.map((o) => o.label);
      assert.ok(labels.every((l) => /^[A-Za-z_]+$/.test(l)), `${id}: plain words, no template`);
      assert.ok(!labels.includes("print") && !labels.includes("console"), `${id}: no globals`);
    }
  });

  test("the words are offered where there are no keywords: plain text and a language with none", async () => {
    const result = await offered("plain", "needle_value = 1\nneed");
    assert.deepEqual(result.labels, ["needle_value"]);
  });

  test("nothing opens by itself on one letter, but Ctrl-Space opens at any length", async () => {
    assert.equal(await offered("python", "alpha_beta = 1\na"), null);
    const asked = await offered("python", "alpha_beta = 1\na", { explicit: true });
    assert.ok(asked.labels.includes("alpha_beta"));
  });

  test("nothing in a comment or a string", async () => {
    assert.equal(await offered("python", "total_cost = 1\n# tot"), null);
    assert.equal(await offered("python", 'total_cost = 1\nname = "tot'), null);
    assert.equal(await offered("java", "int total_cost = 1;\n// tot"), null);
    assert.equal(await offered("java", 'int total_cost = 1;\nString s = "tot|";'), null);
    assert.equal(await offered("javascript", "const total_cost = 1;\n/* tot"), null);
    assert.equal(await offered("javascript", "const total_cost = 1;\nconst s = `tot"), null);
  });

  test("with several cursors, a fragment typed at the others is not offered back", async () => {
    const doc = "frontier = 1\nfro\nfro";
    const state = EditorState.create({
      doc,
      selection: EditorSelection.create([EditorSelection.cursor(doc.length), EditorSelection.cursor(doc.length - 4)], 0),
      extensions: [languageSupport("python"), EditorState.allowMultipleSelections.of(true)],
    });
    const context = new CompletionContext(state, doc.length, false);
    const labels = (await wordSource()(context)).options.map((o) => o.label);
    assert.ok(labels.includes("frontier"));
    assert.ok(!labels.includes("fro"));
  });

  test("a one or two letter word is never offered", async () => {
    const result = await offered("python", "i = 0\nxy = 1\nin_range = 2\nin");
    assert.ok(!result.labels.includes("i") && !result.labels.includes("xy"));
    assert.ok(result.labels.includes("in_range"));
  });

  test("the word source and keyword source work alone", async () => {
    const state = EditorState.create({ doc: "alpha_one\nalpha", selection: { anchor: 15 } });
    const context = new CompletionContext(state, state.doc.length, false);
    assert.deepEqual((await wordSource()(context)).options.map((o) => o.label), ["alpha_one"]);
    assert.deepEqual((await keywordSource(["alpha"])(context)).options.map((o) => o.label), ["alpha"]);
  });

  test("on adds the list's keys (Tab, Enter, Esc), off adds nothing", () => {
    const keysOf = (extensions) => EditorState.create({ doc: "", extensions }).facet(keymap).flat().map((b) => b.key);
    const on = keysOf([autocompleteExtension()]);
    assert.deepEqual(["Tab", "Enter", "Escape"].filter((k) => !on.includes(k)), []);
    assert.deepEqual(keysOf([]), []);
    // None of them is the room's own key.
    assert.ok(!on.includes("Mod-Enter"));
  });
});
