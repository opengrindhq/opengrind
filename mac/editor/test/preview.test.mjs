import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { PREVIEW_CSS, PreviewStore, previewKeyAction } from "../src/preview.js";

describe("PreviewStore", () => {
  test("a file is in read mode with its HTML until it is set back to source", () => {
    const store = new PreviewStore();
    assert.equal(store.html("README.md"), null);
    store.set("README.md", "<p>Hi</p>");
    assert.equal(store.html("README.md"), "<p>Hi</p>");
    store.set("README.md", "<p>Hi again</p>");
    assert.equal(store.html("README.md"), "<p>Hi again</p>", "the app's newer rendering replaces the old");
    store.set("README.md", null);
    assert.equal(store.html("README.md"), null);
    assert.deepEqual(store.paths, []);
  });

  test("drop says whether the file was in read mode", () => {
    const store = new PreviewStore();
    store.set("README.md", "<p>x</p>");
    assert.equal(store.drop("README.md"), true);
    assert.equal(store.drop("README.md"), false);
    assert.equal(store.html("README.md"), null);
  });

  test("a rename keeps read mode only while the file is still Markdown", () => {
    const store = new PreviewStore();
    store.set("README.md", "<p>x</p>");
    store.rename("README.md", "docs/README.md", true);
    assert.equal(store.html("docs/README.md"), "<p>x</p>");
    assert.equal(store.html("README.md"), null);
    store.rename("docs/README.md", "notes.txt", false);
    assert.deepEqual(store.paths, []);
  });

  test("no file, nothing shown; clear drops every file", () => {
    const store = new PreviewStore();
    assert.equal(store.html(null), null);
    store.set("a.md", "<p>a</p>");
    store.set("b.md", "<p>b</p>");
    store.clear();
    assert.deepEqual(store.paths, []);
  });

  test("rejects a missing path and HTML that isn't text", () => {
    const store = new PreviewStore();
    assert.throws(() => store.set("", "<p>x</p>"), TypeError);
    assert.throws(() => store.set("a.md", 42), TypeError);
  });
});

describe("PreviewStore scroll", () => {
  test("each file keeps where its reading text was, through source and back, and a rename", () => {
    const store = new PreviewStore();
    assert.equal(store.scroll("README.md"), 0);
    store.set("README.md", "<p>x</p>");
    store.keepScroll("README.md", 420);
    store.drop("README.md");
    assert.equal(store.scroll("README.md"), 420, "showing the source keeps it");
    store.rename("README.md", "docs/README.md", true);
    assert.equal(store.scroll("docs/README.md"), 420);
    store.rename("docs/README.md", "notes.txt", false);
    assert.equal(store.scroll("notes.txt"), 0);
    store.keepScroll("a.md", 10);
    store.clear();
    assert.equal(store.scroll("a.md"), 0);
  });
});

describe("previewKeyAction", () => {
  const key = (key, mods = {}) => ({ key, metaKey: false, ctrlKey: false, altKey: false, shiftKey: false, ...mods });

  test("⌘F and ⌘↩ on a Mac are Find and Run", () => {
    assert.equal(previewKeyAction(key("f", { metaKey: true }), true), "find");
    assert.equal(previewKeyAction(key("Enter", { metaKey: true }), true), "run");
    assert.equal(previewKeyAction(key("f", { ctrlKey: true }), true), null, "Ctrl+F is no Find on a Mac");
  });

  test("Ctrl+F and Ctrl+Enter elsewhere", () => {
    assert.equal(previewKeyAction(key("F", { ctrlKey: true }), false), "find");
    assert.equal(previewKeyAction(key("Enter", { ctrlKey: true }), false), "run");
    assert.equal(previewKeyAction(key("f", { metaKey: true }), false), null);
  });

  test("anything else is left to the page: copy, select all, plain keys, extra modifiers", () => {
    assert.equal(previewKeyAction(key("c", { ctrlKey: true }), false), null);
    assert.equal(previewKeyAction(key("a", { metaKey: true }), true), null);
    assert.equal(previewKeyAction(key("f"), true), null);
    assert.equal(previewKeyAction(key("f", { metaKey: true, shiftKey: true }), true), null);
    assert.equal(previewKeyAction(key("Enter", { ctrlKey: true, altKey: true }), false), null);
  });
});

describe("read mode's styles", () => {
  test("light and dark, keyed off the page's theme as the editor's are", () => {
    assert.match(PREVIEW_CSS, /:root\[data-theme="dark"\] \.og-preview/);
    assert.match(PREVIEW_CSS, /--og-pv-text: #15161d/, "light text is the editor's");
    assert.match(PREVIEW_CSS, /--og-pv-text: #ecedf2/, "dark text is the editor's");
  });

  test("the renderer's code colours, tables and a reading width", () => {
    for (const token of ["tok-k", "tok-s", "tok-c", "tok-t", "tok-f", "tok-p"]) assert.ok(PREVIEW_CSS.includes(`.${token}`), token);
    assert.match(PREVIEW_CSS, /\.og-preview th, \.og-preview td/);
    assert.match(PREVIEW_CSS, /max-width: 760px/);
    assert.match(PREVIEW_CSS, /Segoe UI/, "Windows has its own font");
  });
});
