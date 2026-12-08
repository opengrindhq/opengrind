import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { MESSAGE_EVENT, createPoster } from "../src/bridge.js";

describe("createPoster", () => {
  test("posts to the opengrind message handler inside WKWebView", () => {
    const received = [];
    const target = new EventTarget();
    target.webkit = { messageHandlers: { opengrind: { postMessage: (m) => received.push(m) } } };
    createPoster(target)({ type: "ready" });
    assert.deepEqual(received, [{ type: "ready" }]);
  });

  test("works without WebKit, as in a plain browser, and dispatches an event either way", () => {
    const target = new EventTarget();
    const events = [];
    target.addEventListener(MESSAGE_EVENT, (e) => events.push(e.detail));
    const post = createPoster(target);
    assert.doesNotThrow(() => post({ type: "run", code: "x", version: 3 }));
    assert.deepEqual(events, [{ type: "run", code: "x", version: 3 }]);
  });

  test("ignores other message handlers", () => {
    const target = new EventTarget();
    target.webkit = { messageHandlers: { somethingElse: { postMessage: () => assert.fail("wrong handler") } } };
    assert.doesNotThrow(() => createPoster(target)({ type: "ready" }));
  });
});
