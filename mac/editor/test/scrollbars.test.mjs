import assert from "node:assert/strict";
import { beforeEach, describe, test } from "node:test";

import {
  ALWAYS_ATTRIBUTE,
  SCROLLBAR_CLASSES,
  SCROLLBAR_CSS,
  SCROLLBAR_TIMING,
  installScrollbars,
  nearScrollEdge,
} from "../src/scrollbars.js";
import { FakeClock } from "./fake-clock.mjs";

/** Just enough DOM for the script: elements with classes, boxes and overflow, and listeners. */
class FakeElement {
  constructor({ parent = null, rect = { left: 0, top: 0, right: 0, bottom: 0 }, overflow = "visible", size = {} } = {}) {
    this.nodeType = 1;
    this.parentElement = parent;
    this.rect = rect;
    this.overflow = overflow;
    this.clientWidth = size.clientWidth ?? 100;
    this.clientHeight = size.clientHeight ?? 100;
    this.scrollWidth = size.scrollWidth ?? this.clientWidth;
    this.scrollHeight = size.scrollHeight ?? this.clientHeight;
    this.classes = new Set();
    this.attributes = new Map();
    this.children = [];
    this.listeners = new Map();
    const classes = this.classes;
    this.classList = {
      add: (...names) => names.forEach((name) => classes.add(name)),
      remove: (...names) => names.forEach((name) => classes.delete(name)),
      contains: (name) => classes.has(name),
    };
  }
  getBoundingClientRect() {
    return this.rect;
  }
  setAttribute(name, value) {
    this.attributes.set(name, value);
  }
  append(child) {
    this.children.push(child);
    child.parent = this;
  }
  addEventListener(type, fn) {
    this.listeners.set(type, fn);
  }
  removeEventListener(type, fn) {
    if (this.listeners.get(type) === fn) this.listeners.delete(type);
  }
}

function fakeWindow() {
  const root = new FakeElement({ size: { clientWidth: 800, clientHeight: 600 } });
  const head = new FakeElement({ parent: root });
  const body = new FakeElement({ parent: root, rect: { left: 0, top: 0, right: 800, bottom: 600 } });
  const doc = new FakeElement();
  Object.assign(doc, {
    nodeType: 9,
    documentElement: root,
    head,
    body,
    scrollingElement: root,
    createElement: () => ({ textContent: "", remove() { this.removed = true; } }),
  });
  return {
    document: doc,
    innerWidth: 800,
    innerHeight: 600,
    getComputedStyle: (element) => ({ overflowX: element.overflow, overflowY: element.overflow }),
  };
}

const { scroller, scrolling, near } = SCROLLBAR_CLASSES;
const { lingerMs } = SCROLLBAR_TIMING;

describe("nearScrollEdge", () => {
  const rect = { left: 100, top: 50, right: 400, bottom: 350 };
  const both = { vertical: true, horizontal: true };

  test("near the right edge of a vertical scroller", () => {
    assert.equal(nearScrollEdge(rect, 390, 200, both), true);
    assert.equal(nearScrollEdge(rect, 384, 200, both), true);
    assert.equal(nearScrollEdge(rect, 383, 200, both), false);
  });

  test("near the bottom edge of a horizontal scroller", () => {
    assert.equal(nearScrollEdge(rect, 200, 340, both), true);
    assert.equal(nearScrollEdge(rect, 200, 340, { vertical: true, horizontal: false }), false);
  });

  test("never outside the box, nor for a box that doesn't scroll", () => {
    assert.equal(nearScrollEdge(rect, 405, 200, both), false);
    assert.equal(nearScrollEdge(rect, 390, 360, both), false);
    assert.equal(nearScrollEdge(rect, 390, 200, { vertical: false, horizontal: false }), false);
  });
});

describe("installScrollbars", () => {
  let win, doc, clock, panel, paragraph, handle;

  beforeEach(() => {
    win = fakeWindow();
    doc = win.document;
    clock = new FakeClock();
    // A panel that scrolls vertically, with a paragraph inside it.
    panel = new FakeElement({
      parent: doc.body,
      rect: { left: 0, top: 0, right: 300, bottom: 200 },
      overflow: "auto",
      size: { clientHeight: 200, scrollHeight: 900 },
    });
    paragraph = new FakeElement({ parent: panel, rect: { left: 0, top: 0, right: 290, bottom: 40 } });
    handle = installScrollbars(win, { clock });
  });

  const scroll = (target) => doc.listeners.get("scroll")({ target });
  const move = (target, clientX, clientY) => doc.listeners.get("mousemove")({ target, clientX, clientY });

  test("adds its stylesheet and leaves thumbs to fade unless asked", () => {
    assert.equal(doc.head.children.length, 1);
    assert.equal(doc.head.children[0].textContent, SCROLLBAR_CSS);
    assert.equal(doc.documentElement.attributes.has(ALWAYS_ATTRIBUTE), false);
  });

  test("always keeps every thumb visible", () => {
    const other = fakeWindow();
    installScrollbars(other, { always: true, clock });
    assert.equal(other.document.documentElement.attributes.get(ALWAYS_ATTRIBUTE), "always");
  });

  test("a scroll shows the thumb, which goes a second after the last scroll", () => {
    scroll(panel);
    assert.ok(panel.classes.has(scroller) && panel.classes.has(scrolling));
    clock.advance(lingerMs - 100);
    scroll(panel);
    clock.advance(lingerMs - 1);
    assert.ok(panel.classes.has(scrolling), "a second scroll restarts the wait");
    clock.advance(1);
    assert.equal(panel.classes.has(scrolling), false);
    assert.ok(panel.classes.has(scroller), "keeps the class that carries the fade");
    assert.equal(clock.pendingTimers, 0);
  });

  test("the page's own scroll marks the scrolling element", () => {
    scroll(doc);
    assert.ok(doc.documentElement.classes.has(scrolling));
  });

  test("the pointer near a scroller's edge shows its thumb, and leaving lingers", () => {
    move(paragraph, 150, 20);
    assert.equal(panel.classes.has(near), false, "not near the edge");
    move(paragraph, 289, 20);
    assert.ok(panel.classes.has(near), "found by walking out from the element under the pointer");
    move(panel, 296, 150);
    assert.ok(panel.classes.has(near), "still near over the bar itself");
    move(paragraph, 150, 20);
    assert.equal(panel.classes.has(near), false);
    assert.ok(panel.classes.has(scrolling), "lingers like after a scroll");
    clock.advance(lingerMs);
    assert.equal(panel.classes.has(scrolling), false);
  });

  test("leaving the page lets the thumb go", () => {
    move(panel, 296, 150);
    doc.documentElement.listeners.get("mouseleave")();
    assert.equal(panel.classes.has(near), false);
  });

  test("an element that overflows but can't scroll is passed over", () => {
    panel.overflow = "hidden";
    move(panel, 296, 150);
    assert.equal(panel.classes.has(near), false);
  });

  test("the page's own bar is near the window's edge", () => {
    doc.documentElement.scrollHeight = 2000;
    const wide = new FakeElement({ parent: doc.body, rect: { left: 0, top: 300, right: 800, bottom: 340 } });
    move(wide, 795, 320);
    assert.ok(doc.documentElement.classes.has(near));
  });

  test("dispose removes the listeners, timers and stylesheet", () => {
    scroll(panel);
    handle.dispose();
    assert.equal(doc.listeners.size, 0);
    assert.equal(doc.documentElement.listeners.size, 0);
    assert.equal(clock.pendingTimers, 0);
    assert.ok(doc.head.children[0].removed);
  });
});

describe("stylesheet", () => {
  test("the thumb's colour follows the shown property, not the classes directly", () => {
    // WebKit doesn't restyle a scroll bar thumb when only a class on its element changes,
    // so a thumb coloured by `.opengrind-scrolling::-webkit-scrollbar-thumb` would never appear.
    assert.match(SCROLLBAR_CSS, /@property --opengrind-scrollbar-shown \{ syntax: "<number>"; inherits: true;/);
    assert.match(SCROLLBAR_CSS, /::-webkit-scrollbar-thumb \{[^}]*calc\(var\(--opengrind-scrollbar-alpha\) \* var\(--opengrind-scrollbar-shown\)\)/);
    assert.doesNotMatch(SCROLLBAR_CSS, /\.opengrind-[a-z-]+::-webkit-scrollbar/);
  });

  test("a 6 px thumb in a 10 px bar with no track", () => {
    assert.match(SCROLLBAR_CSS, /::-webkit-scrollbar \{ width: 10px; height: 10px; background: transparent; \}/);
    assert.match(SCROLLBAR_CSS, /::-webkit-scrollbar-thumb \{[^}]*border: 2px solid transparent;[^}]*background-clip: padding-box/);
  });

  test("follows the editor's data-theme as well as the system appearance", () => {
    assert.match(SCROLLBAR_CSS, /@media \(prefers-color-scheme: dark\)/);
    assert.match(SCROLLBAR_CSS, /:root\[data-theme="dark"\] \{ --opengrind-scrollbar-ink: 255 255 255;/);
    assert.match(SCROLLBAR_CSS, /:root\[data-theme="light"\] \{ --opengrind-scrollbar-ink: 20 24 52;/);
  });
});
