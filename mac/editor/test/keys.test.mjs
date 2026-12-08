import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { defaultKeymap } from "@codemirror/commands";

import { editorBindings } from "../src/keys.js";

describe("editor keys", () => {
  test("⌘[ is left to the app's Back; Tab, ⇧Tab and ⌘] still indent", () => {
    const keys = editorBindings().flatMap((b) => [b.key, b.mac]).filter(Boolean);
    assert.ok(defaultKeymap.some((b) => b.key === "Mod-["), "CodeMirror binds it by default");
    assert.ok(!keys.includes("Mod-["));
    assert.ok(keys.includes("Tab"));
    assert.ok(keys.includes("Mod-]"));
    const tab = editorBindings().find((b) => b.key === "Tab");
    assert.ok(tab.shift, "⇧Tab outdents");
  });
});
