import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { EditorState } from "@codemirror/state";

import { caretSelection, checkCaret, starterSelection } from "../src/caret.js";
import { languageSupport } from "../src/languages.js";

function state(language, doc) {
  return EditorState.create({ doc, extensions: [languageSupport(language)] });
}

/** The selection as text: the line and column of its head, and the selected text when it spans any. */
function where(language, doc) {
  const s = state(language, doc);
  const range = starterSelection(s, language).main;
  const line = s.doc.lineAt(range.head);
  return { line: line.number, column: range.head - line.from + 1, selected: s.sliceDoc(range.from, range.to) };
}

describe("a starter's caret", () => {
  test("C++: the indented line inside the method, past the comment above it", () => {
    const doc = "/**\n * Definition for singly-linked list.\n\n */\nclass Solution {\npublic:\n    int f(int a) {\n        \n    }\n};\n";
    assert.deepEqual(where("cpp", doc), { line: 8, column: 9, selected: "" });
  });

  test("Java: the constructor's body comes first", () => {
    const doc = "class KthLargest {\n\n    public KthLargest(int k) {\n        \n    }\n\n    public int add(int val) {\n        \n    }\n}\n";
    assert.deepEqual(where("java", doc), { line: 4, column: 9, selected: "" });
  });

  test("JavaScript: a top-level function, past the note and the JSDoc", () => {
    const doc = "// Preloaded: MinPriorityQueue.\n\n\n/**\n * @param {number} a\n */\nfunction f(a) {\n    \n}\n";
    assert.deepEqual(where("javascript", doc), { line: 8, column: 5, selected: "" });
  });

  test("JavaScript: a class method's body", () => {
    const doc = "class A {\n\n    constructor(k) {\n        \n    }\n}\n";
    assert.deepEqual(where("javascript", doc), { line: 4, column: 9, selected: "" });
  });

  test("an empty body line with no indentation still takes the caret", () => {
    assert.deepEqual(where("java", "class S {\n    int f() {\n\n    }\n}\n"), { line: 3, column: 1, selected: "" });
  });

  test("Python: the first pass in a function, selected so typing replaces it", () => {
    const doc = "from typing import List\n\nclass KthLargest:\n\n    def __init__(self, k: int):\n        pass\n\n    def add(self, val: int) -> int:\n        pass\n";
    assert.deepEqual(where("python", doc), { line: 6, column: 13, selected: "pass" });
  });

  test("Python: a blank line between methods is no function's", () => {
    const doc = "def f(a):\n    pass\n\ndef g():\n    pass\n";
    assert.deepEqual(where("python", doc), { line: 2, column: 9, selected: "pass" });
  });

  test("SQL: the end, after SELECT", () => {
    const doc = "-- Return the columns a.\n-- One SELECT.\n\nSELECT ";
    assert.deepEqual(where("sql", doc), { line: 4, column: 8, selected: "" });
  });

  test("code with no body to start in: the end", () => {
    assert.deepEqual(where("java", "class S {}\n"), { line: 2, column: 1, selected: "" });
  });
});

describe("caret requests", () => {
  test("end, a kept place, and the top", () => {
    const s = state("java", "class S {\n    int f() {\n        return 1;\n    }\n}\n");
    assert.equal(caretSelection(s, "java", "end").main.head, s.doc.length);
    assert.equal(caretSelection(s, "java", null).main.head, 0);
    assert.equal(caretSelection(s, "java", { line: 3, column: 9 }).main.head, s.doc.line(3).from + 8);
    // A place past the code goes to the nearest one in it.
    assert.equal(caretSelection(s, "java", { line: 99, column: 99 }).main.head, s.doc.length);
    assert.equal(caretSelection(s, "java", { line: 2, column: 99 }).main.head, s.doc.line(2).to);
  });

  test("anything else is refused", () => {
    assert.equal(checkCaret(undefined), null);
    assert.equal(checkCaret("start"), "start");
    assert.deepEqual(checkCaret({ line: 2, column: 3 }), { line: 2, column: 3 });
    assert.throws(() => checkCaret("middle"), TypeError);
    assert.throws(() => checkCaret({ line: "2" }), TypeError);
  });
});
