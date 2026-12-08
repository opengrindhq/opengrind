import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { insertBracket } from "@codemirror/autocomplete";
import { insertNewlineAndIndent, toggleComment } from "@codemirror/commands";
import { ensureSyntaxTree, indentUnit, syntaxTree } from "@codemirror/language";
import { EditorState } from "@codemirror/state";

import { FILE_LANGUAGE_IDS, LANGUAGE_IDS, checkLanguage, languageSupport } from "../src/languages.js";

// The same indentation settings the editor uses.
function state(id, doc, cursor = doc.length) {
  return EditorState.create({
    doc,
    selection: { anchor: cursor },
    extensions: [languageSupport(id), indentUnit.of("    "), EditorState.tabSize.of(4)],
  });
}

function run(command, s) {
  let result = s;
  assert.ok(command({ state: s, dispatch: (tr) => (result = tr.state) }), "command applied");
  return result;
}

const samples = {
  python: "class Solution:\n    def two_sum(self, nums: list[int], target: int) -> list[int]:\n        seen = {}\n        return []\n",
  cpp: "#include <vector>\nclass Solution {\npublic:\n    std::vector<int> twoSum(std::vector<int>& nums, int target) { return {}; }\n};\n",
  java: "class Solution {\n    public int[] twoSum(int[] nums, int target) { return new int[0]; }\n}\n",
  javascript: "function twoSum(nums, target) {\n  const seen = new Map();\n  return [];\n}\n",
  sql: "SELECT nickname\nFROM shoppers\nWHERE referred_by <> 3 OR referred_by IS NULL\nORDER BY shopper_id;\n",
};

describe("languages", () => {
  test("the ids match CodeLanguage in OpenGrindCore", () => {
    assert.deepEqual(LANGUAGE_IDS, ["python", "cpp", "java", "javascript", "sql"]);
  });

  for (const id of LANGUAGE_IDS) {
    test(`${id}: parses a typical solution without syntax errors`, () => {
      const s = state(id, samples[id]);
      const tree = syntaxTree(s);
      assert.equal(tree.length, s.doc.length, "the whole document is parsed");
      let errors = 0;
      tree.iterate({ enter: (node) => void (node.type.isError && errors++) });
      assert.equal(errors, 0);
    });

    test(`${id}: the support object is reused`, () => {
      assert.equal(languageSupport(id), languageSupport(id));
    });
  }

  test("python: Enter after a colon indents one level", () => {
    const s = run(insertNewlineAndIndent, state("python", "class A:\n    def f(self):"));
    assert.equal(s.doc.toString(), "class A:\n    def f(self):\n        ");
  });

  for (const [id, doc] of [
    ["cpp", "int f() {}"],
    ["java", "class A {}"],
    ["javascript", "function f() {}"],
  ]) {
    test(`${id}: Enter between braces opens an indented block`, () => {
      const s = run(insertNewlineAndIndent, state(id, doc, doc.length - 1));
      assert.equal(s.doc.toString(), doc.slice(0, -1) + "\n    \n}");
      assert.equal(s.selection.main.head, doc.length - 1 + 5, "cursor on the indented middle line");
    });
  }

  test("brackets and quotes close themselves", () => {
    for (const [bracket, expected] of [
      ["(", "()"],
      ["[", "[]"],
      ["{", "{}"],
      ['"', '""'],
    ]) {
      const tr = insertBracket(state("python", ""), bracket);
      assert.ok(tr, `${bracket} is handled`);
      assert.equal(tr.state.doc.toString(), expected);
    }
  });

  test("toggle comment uses each language's line comment", () => {
    for (const [id, prefix] of [
      ["python", "# "],
      ["cpp", "// "],
      ["java", "// "],
      ["javascript", "// "],
    ]) {
      const s = run(toggleComment, state(id, "x", 0));
      assert.equal(s.doc.toString(), `${prefix}x`, id);
    }
  });

  test("rejects unknown languages with the accepted list", () => {
    assert.throws(() => checkLanguage("rust"), /unknown language "rust"; expected one of python, cpp, java, javascript, sql/);
    assert.throws(() => checkLanguage("toString"), TypeError, "inherited object keys are not languages");
    assert.throws(() => languageSupport(42), TypeError);
  });
  const files = {
    markdown: "# Clinic\n\nA **booking** service.\n\n| Setting | Default |\n|---|---|\n| `zone` | UTC |\n\n```java\nclass A {}\n```\n",
    json: '{"name": "clinic", "port": 8080, "tags": ["a", null, true]}\n',
    xml: '<project><version>1.0</version><name a="b">clinic</name></project>\n',
    yaml: "name: clinic\nports:\n  - 8080\n  - 8443\n",
  };

  for (const [id, doc] of Object.entries(files)) {
    test(`${id}: a file of that kind parses without syntax errors`, () => {
      const s = state(id, doc);
      const tree = syntaxTree(s);
      assert.ok(tree.length > 0);
      let errors = 0;
      tree.iterate({ enter: (node) => void (node.type.isError && errors++) });
      assert.equal(errors, 0);
    });
  }

  test("markdown: a fenced block in one of the editor's languages is parsed as that language", () => {
    const doc = "Text\n\n```java\nclass A { int x; }\n```\n";
    const s = state("markdown", doc);
    // Inside `class`: the fence's text is mounted as Java.
    const node = ensureSyntaxTree(s, s.doc.length, 5000).resolveInner(doc.indexOf("class") + 1, 1);
    assert.equal(node.parent?.name, "ClassDeclaration", "the Java inside the fence has a Java syntax tree");
  });

  test("plain text has no syntax at all", () => {
    const s = state("plain", "public class Foo { int x = 1; }\n");
    assert.equal(syntaxTree(s).length, 0, "no parser ran");
  });

  test("the kinds of file are no session languages", () => {
    assert.deepEqual(FILE_LANGUAGE_IDS, ["markdown", "json", "xml", "yaml", "plain"]);
    for (const id of FILE_LANGUAGE_IDS) assert.throws(() => checkLanguage(id), TypeError, id);
  });
});
