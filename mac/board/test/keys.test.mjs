import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { isAppShortcut } from "../src/keys.js";

const key = (code, mods = {}) => ({ code, metaKey: false, ctrlKey: false, altKey: false, shiftKey: false, ...mods });

describe("isAppShortcut", () => {
  test("the editor panel's keys pass to the app", () => {
    assert.ok(isAppShortcut(key("Digit1", { metaKey: true })));
    assert.ok(isAppShortcut(key("Digit2", { metaKey: true })));
    assert.ok(isAppShortcut(key("Tab", { ctrlKey: true })));
    assert.ok(isAppShortcut(key("Tab", { ctrlKey: true, shiftKey: true })));
    assert.ok(isAppShortcut(key("BracketRight", { metaKey: true, shiftKey: true })));
    assert.ok(isAppShortcut(key("BracketLeft", { metaKey: true, shiftKey: true })));
    assert.ok(isAppShortcut(key("Backslash", { metaKey: true })));
  });

  test("⌘[ is Back, in a room too", () => {
    assert.ok(isAppShortcut(key("BracketLeft", { metaKey: true })));
  });

  test("Excalidraw keeps everything else", () => {
    assert.ok(!isAppShortcut(key("Digit1")), "1 picks the selection tool");
    assert.ok(!isAppShortcut(key("Digit1", { shiftKey: true })), "⇧1 zooms to fit");
    assert.ok(!isAppShortcut(key("Digit3", { metaKey: true })));
    assert.ok(!isAppShortcut(key("BracketRight", { metaKey: true })), "⌘] brings forward");
    assert.ok(!isAppShortcut(key("KeyZ", { metaKey: true })));
    assert.ok(!isAppShortcut(key("Tab")));
    assert.ok(!isAppShortcut(key("Tab", { ctrlKey: true, altKey: true })));
    assert.ok(!isAppShortcut(key("Digit1", { metaKey: true, ctrlKey: true })));
  });
});
