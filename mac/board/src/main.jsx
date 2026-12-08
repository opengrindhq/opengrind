// Entry point: builds the board, publishes `window.opengrind`, and tells Swift it is ready.
// The contract (API, messages, timing) is documented in docs/mac/modules/board.md.

import "./assets.js";
import { OpenGrindBoard } from "./board.jsx";
import { createPoster } from "./bridge.js";
import { createBoard } from "./engine/board.js";
import { engineFigure } from "./engine/host.js";
import { check } from "./engine/layout/check.js";
import { layout } from "./engine/layout/index.js";
import { measure } from "./engine/layout/measure.js";
import { placeMarks } from "./engine/layout/marks.js";
import { createProtocol } from "./engine/protocol.js";
import { isAppShortcut } from "./keys.js";
import { PICTURES } from "./pictures.js";

const post = createPoster(window);

// WKWebView swallows page errors unless the inspector is open, so report them to Swift.
window.addEventListener("error", (event) => {
  post({ type: "error", message: String(event.message), source: event.filename ?? "", line: event.lineno ?? 0 });
});
window.addEventListener("unhandledrejection", (event) => {
  post({ type: "error", message: String(event.reason), source: "", line: 0 });
});

// The app's tab and layout keys go to its menu untouched (keys.js says why). Capturing on the
// window runs before Excalidraw's own listeners; not calling preventDefault leaves the event
// unhandled, which is what makes WebKit pass it back to AppKit.
window.addEventListener(
  "keydown",
  (event) => {
    if (isAppShortcut(event)) event.stopImmediatePropagation();
  },
  { capture: true },
);

const board = new OpenGrindBoard({
  parent: document.getElementById("board"),
  post,
  prefersDark: window.matchMedia("(prefers-color-scheme: dark)"),
  // Optional starting state, injected by a WKUserScript at document start: the theme, a scene
  // to open with, the dock's inset and the empty board's hint.
  initial: window.opengrindConfig ?? {},
  warn: (message) => {
    console.warn(message);
    post({ type: "error", message, source: "opengrindConfig", line: 0 });
  },
});

board.ready.then(() => {
  // The board engine: idle until a host calls `open`, so a page nobody opens
  // behaves exactly as before. Its ink goes through the board's own host.
  const host = board.engineHost();
  const engine = createBoard({ layout, placeMarks, check, host });
  const protocol = createProtocol({ board: engine, post, prepare: () => board.fontsReady(), reset: () => host.reset() });

  /**
   * The API Swift calls through `callAsyncJavaScript`. Invalid arguments throw a TypeError,
   * which reaches Swift as a JavaScript exception. `board.call` is the engine's one entry point
   * (plan section 3.4): it never throws, and answers {ok: false, error} instead.
   */
  window.opengrind = Object.freeze({
    board: Object.freeze({ call: (request) => protocol.call(request) }),
    load: (scene) => board.load(scene),
    getScene: () => board.getScene(),
    getElementCount: () => board.getElementCount(),
    setTheme: (name) => board.setTheme(name),
    setAccent: (accent) => board.setAccent(accent),
    setBottomInset: (px) => board.setBottomInset(px),
    focus: () => board.focus(),
    snapshotNow: () => board.snapshotNow(),
  });
  // Not part of the API: what the WebKit smoke test reads to see a drawing come in and settle.
  window.opengrindTest = Object.freeze({
    state: () => board.debugState(),
    resetView: () => board.debugResetView(),
    pictureNames: () => [...PICTURES.keys()],
    // The engine's host straight on a laid figure, and its ink as it is in the scene: for the
    // smoke test's checks of ink against Laid while the rest of the engine is built.
    host,
    measure,
    engineElements: () =>
      JSON.parse(board.getScene())
        .elements.filter((el) => engineFigure(el) !== null)
        .map((el) => ({
          id: el.id,
          figure: el.customData.engine.figure,
          part: el.customData.engine.part,
          ident: el.customData.engine.ident,
          type: el.type,
          x: el.x,
          y: el.y,
          width: el.width,
          height: el.height,
          points: el.points ?? null,
          text: el.text ?? null,
          fontSize: el.fontSize ?? null,
          fontFamily: el.fontFamily ?? null,
          isDeleted: el.isDeleted === true,
        })),
  });
  post({ type: "ready" });
});
