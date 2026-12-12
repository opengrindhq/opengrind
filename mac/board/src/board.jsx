// The whiteboard: Excalidraw with the app's chrome, trimmed to what an interview needs, and the
// glue between its events and the reporter. The contract is in docs/mac/modules/board.md.

import {
  CaptureUpdateAction,
  Excalidraw,
  MainMenu,
  convertToExcalidrawElements,
  exportToBlob,
  exportToCanvas,
  getCommonBounds,
  getVisibleSceneBounds,
  newElementWith,
  restore,
  serializeAsJSON,
} from "@excalidraw/excalidraw";
import { StrictMode } from "react";
import { createRoot } from "react-dom/client";

import { accentCss, checkAccent } from "./accent.js";
import { createHost, engineFigure } from "./engine/host.js";
import { FONT_FACES } from "./engine/ink.js";
import { TAG_SUFFIX } from "./engine/classmap.js";
import { LaserPointer } from "./laser.js";
import { ACCENT } from "./ink.js";
import { NotesColumn } from "./notes.js";
import { BoardOverlay, drawPenDot } from "./overlay.js";
import { PADDING, PICTURE_BACKGROUND, candidateElementCount, elementCount, pictureDimensions, sceneVersion } from "./picture.js";
import { BoardReporter, systemClock } from "./reporter.js";
import { glideAt, leaveAt, penAt, revealAt } from "./reveal.js";
import { parseScene } from "./scene.js";
import { READABLE, freeArea, freeAreas, planShow } from "./view.js";
import { checkThemeName, resolveTheme } from "./theme.js";

/**
 * The drawing fonts loaded as soon as the board is up: Excalidraw loads a family only when a
 * scene uses it, and text drawn before its font arrives is painted in a fallback (a serif, here)
 * until something redraws it. A few hundred KB from local files; Xiaolai isn't shipped.
 */
const PRELOADED_FAMILIES = new Set(["Excalifont", "Nunito", "Comic Shanns", "Lilita One", "Virgil", "Cascadia", "Liberation Sans"]);

/** What an empty board says until the first stroke. */
const DEFAULT_HINT = Object.freeze({ title: "Whiteboard", detail: "Sketch arrays, trees and pointers here." });

/**
 * Excalidraw's UI, cut down: no export, saving, loading or background colour (the app owns the
 * file and the colours), no image tool, no theme switch (the app's appearance decides). The
 * library, the extra tools menu (frames, web embeds, the laser, text-to-diagram, AI) and the help
 * button are hidden in opengrind.css; collaboration and share have no button without their props.
 */
const UI_OPTIONS = Object.freeze({
  canvasActions: {
    changeViewBackgroundColor: false,
    clearCanvas: true,
    export: false,
    loadScene: false,
    saveToActiveFile: false,
    saveAsImage: false,
    toggleTheme: null,
  },
  tools: { image: false },
});

/** `customData.opengrind` on every element the interviewer drew. */
export const INTERVIEWER = "interviewer";

/** The least height on screen of a lesson's map's smallest words when it is shown whole, in CSS px (figure.json engine.map). */
const MAP_READABLE = 7;

/** Excalidraw's tools sit over the top of the canvas, and the room's reply bar over the bottom. */
const CHROME = Object.freeze({ top: 60, bottom: 90 });

/** How long the view glides when a show moves it, in ms. */
const VIEW_MOVE_MS = 300;

/** Element types that outline a part: a part with one and words names what is inside it. */
const OUTLINES = new Set(["rectangle", "ellipse", "diamond"]);

/** The engine's part key of a figure's title (figure.json). */
const TITLE_PART = "/title";

/** The canvas is transparent so the page's panel colour shows; the picture paints white. */
/** Excalidraw's own default pen. */
const DEFAULT_PEN = "#1e1e1e";

const CANVAS_APP_STATE = Object.freeze({ viewBackgroundColor: "transparent" });

export class OpenGrindBoard {
  #api = null;
  #root;
  #post;
  #prefersDark;
  #themeSetting = "system";
  /** The app's colour theme (accent.js): the stylesheet that restyles the chrome, the interviewer's ink, the pen-tip dot. */
  #accentStyle = null;
  #hint = DEFAULT_HINT;
  #empty = true;
  /** The element versions' sum Excalidraw last reported; a change in it is an edit. */
  #version = 0;
  /** Set while `load` replaces the scene, so its onChange isn't taken for the candidate's. */
  #loading = false;
  #initial;
  #reporter;
  /** Whether the whole drawing was on screen at the last change, and when a resize began. */
  #inView = false;
  #resize = null;
  #readyResolve;
  /** The laser and the pen-tip dot's canvas, over the board. */
  #overlay = null;
  #laser = new LaserPointer();
  #laserSource = {
    tick: (now) => this.#laser.tick(now),
    draw: (ctx, toScreen, now, zoom) => this.#laser.draw(ctx, toScreen, now, zoom),
  };
  /** A figure coming in piece by piece (`#engineReveal`), or null. */
  #anim = null;
  #reducedMotion = null;
  /** The app's own Reduce animations, from opengrindConfig.reduceMotion: still, as the system's reduced motion is. */
  #appReduced = false;
  /** Frames of drawings coming in, and their cost: for the smoke test's numbers. */
  #frameStats = { count: 0, totalMs: 0, maxMs: 0 };
  /** The board engine's host (engine/host.js), made on first use: nothing changes until then. */
  #engineHost = null;
  /** Until when (performance.now) the view glides to where a show put it, and where that is. */
  #viewMoveUntil = 0;
  #viewTarget = null;
  /** The engine's last laser targets, and when the laser last started: for the replay and the smoke test. */
  #lastPointed = null;
  #laserStartedAt = null;
  /** A lesson's notes column and the map's inset (notes.js); the map the engine keeps, {figure, lit}, or null; the figure
   *  the view last showed, so the view is planned again when the column comes or goes. */
  #notes = null;
  #map = null;
  #mask = null;
  #mapDrawn = null;
  #lastShown = null;

  /**
   * @param {object} options
   * @param {HTMLElement} options.parent
   * @param {(message: object) => void} options.post
   * @param {MediaQueryList} [options.prefersDark]
   * @param {{theme?: string, scene?: string, bottomInset?: number, hint?: {title: string, detail: string}, reduceMotion?: boolean}} [options.initial]
   * @param {(message: string) => void} [options.warn]
   * @param {typeof systemClock} [options.clock]
   */
  constructor({ parent, post, prefersDark, initial = {}, warn = () => {}, clock = systemClock }) {
    this.#post = post;
    this.#prefersDark = prefersDark;
    this.#initial = this.#initialScene(initial, warn);
    if (initial.theme !== undefined) {
      try {
        this.#themeSetting = checkThemeName(initial.theme);
      } catch (error) {
        warn(`opengrindConfig.theme: ${error.message}`);
      }
    }
    if (initial.accent !== undefined) {
      try {
        this.#useAccent(checkAccent(initial.accent));
      } catch (error) {
        warn(`opengrindConfig.accent: ${error.message}`);
      }
    }
    if (initial.bottomInset !== undefined) {
      try {
        this.setBottomInset(initial.bottomInset);
      } catch (error) {
        warn(`opengrindConfig.bottomInset: ${error.message}`);
      }
    }
    if (initial.reduceMotion !== undefined) {
      if (typeof initial.reduceMotion === "boolean") this.#appReduced = initial.reduceMotion;
      else warn("opengrindConfig.reduceMotion: expected true or false");
    }
    if (initial.hint !== undefined) {
      if (typeof initial.hint?.title === "string" && typeof initial.hint?.detail === "string") {
        this.#hint = { title: initial.hint.title, detail: initial.hint.detail };
      } else {
        warn("opengrindConfig.hint: expected {title, detail} strings");
      }
    }
    const elements = this.#initial?.elements ?? [];
    this.#version = sceneVersion(elements);
    this.#empty = elementCount(elements) === 0;
    this.#reporter = new BoardReporter({
      post,
      clock,
      state: () => this.#state(),
      serialize: () => this.getScene(),
      takeSnapshot: () => this.#takeSnapshot(),
      baseline: { version: this.#version, elementCount: elementCount(elements) },
    });
    prefersDark?.addEventListener?.("change", () => {
      if (this.#themeSetting === "system") this.#render();
    });
    this.#applyPageTheme();
    this.#reducedMotion = window.matchMedia?.("(prefers-reduced-motion: reduce)") ?? null;
    this.#overlay = new BoardOverlay({ view: () => this.#api?.getAppState() ?? null });
    this.#notes = new NotesColumn(document.body, { onChange: () => this.#columnChanged(), onMap: () => this.#mapToView() });
    this.#notes.resize(window.innerWidth);
    this.#root = createRoot(parent);
    this.ready = new Promise((resolve) => {
      this.#readyResolve = resolve;
    });
    this.#render();
    window.addEventListener("resize", () => this.#resized());
  }

  // MARK: - API

  /** Replaces the drawing (clears undo history). Sends nothing; the loaded scene is the new baseline. */
  load(input) {
    const scene = parseScene(input);
    const restored = restore({ elements: scene.elements, files: scene.files, appState: scene.appState }, null, null);
    this.#finishAnimation({ cut: true });
    this.#loading = true;
    try {
      this.#api.updateScene({ elements: restored.elements, captureUpdate: CaptureUpdateAction.NEVER });
      const files = Object.values(restored.files ?? {});
      if (files.length) this.#api.addFiles(files);
      this.#api.history.clear();
    } finally {
      this.#loading = false;
    }
    const elements = this.#api.getSceneElementsIncludingDeleted();
    this.#version = sceneVersion(elements);
    this.#setEmpty(elementCount(elements) === 0);
    this.#reporter.sceneLoaded(this.#state());
    this.#api.scrollToContent(undefined, { fitToContent: true, animate: false });
    return elementCount(elements);
  }

  getScene() {
    return serializeAsJSON(this.#settled(this.#api.getSceneElementsIncludingDeleted()), this.#api.getAppState(), this.#api.getFiles(), "local");
  }

  /** How many things are drawn. */
  getElementCount() {
    return this.#state().elementCount;
  }

  setTheme(name) {
    this.#themeSetting = checkThemeName(name);
    this.#applyPageTheme();
    this.#maskTop();
    this.#render();
  }

  /**
   * The app's colour theme, live: the board's chrome. The interviewer's ink is no theme's, so the drawings are untouched.
   * Sends nothing: a colour change is no drawing, so it makes no picture for the models.
   */
  setAccent(accent) {
    this.#useAccent(checkAccent(accent));
  }

  /** Takes `accent` as the one in use. */
  #useAccent(accent) {
    if (!this.#accentStyle) {
      this.#accentStyle = document.createElement("style");
      this.#accentStyle.id = "opengrind-accent";
      document.head.appendChild(this.#accentStyle);
    }
    this.#accentStyle.textContent = accentCss(accent);
  }

  /**
   * Room for what the app floats over the board's bottom edge (the interview's control dock),
   * in CSS pixels: Excalidraw's zoom and undo buttons sit above it. Returns the applied inset.
   */
  setBottomInset(px) {
    if (typeof px !== "number" || !Number.isFinite(px)) throw new TypeError("bottom inset must be a number");
    const inset = Math.min(Math.max(0, px), 400);
    document.documentElement.style.setProperty("--opengrind-bottom-inset", `${inset}px`);
    return inset;
  }

  /**
   * A session opened in `name`, or closed (null). In a lesson, debrief or help room the learner's pen is the accent
   * (indigo, light in dark mode), so the models can tell their drawings from the teacher's plain pen. An interview and no
   * session keep Excalidraw's own pen.
   */
  #roomIs(name) {
    const plain = name != null && name !== "interview";
    this.#api?.updateScene({
      appState: { currentItemStrokeColor: plain ? ACCENT.stroke : DEFAULT_PEN },
      captureUpdate: CaptureUpdateAction.NEVER,
    });
  }

  /** Keyboard focus to the canvas, so tool keys (R, O, A, T...) work at once. */
  focus() {
    const container = document.querySelector(".excalidraw-container") ?? document.querySelector(".excalidraw");
    container?.focus({ preventScroll: true });
  }

  /** Takes the picture now, whatever the timing; for tests and the snapshot tour's log. */
  snapshotNow() {
    return this.#takeSnapshot();
  }

  /**
   * For the WebKit smoke test only: whether a drawing is still coming in or the overlay is
   * moving, the interviewer's elements on the canvas now (not the settled scene), and what the
   * frames of drawings coming in have cost.
   */
  debugState() {
    return {
      animating: this.#anim !== null,
      overlayBusy: this.#overlay.busy,
      elements: this.#api
        .getSceneElements()
        .filter((el) => el.customData?.opengrind === INTERVIEWER)
        .map((el) => ({ key: el.customData.drawing, part: el.customData.part, text: el.text ?? null, opacity: el.opacity, x: el.x, y: el.y })),
      frames: { ...this.#frameStats },
      view: (({ zoom, scrollX, scrollY, width, height }) => ({ zoom: zoom?.value ?? 1, scrollX, scrollY, width, height }))(this.#api.getAppState()),
      viewMoving: performance.now() < this.#viewMoveUntil,
      pointed: this.#lastPointed,
      laserFor: this.#laserStartedAt === null ? null : performance.now() - this.#laserStartedAt,
    };
  }

  /** For the smoke test: the view back at zoom 1, scrolled to the origin, so each figure's show starts alike. */
  debugResetView() {
    this.#api.updateScene({ appState: { zoom: { value: 1 }, scrollX: 0, scrollY: 0 }, captureUpdate: CaptureUpdateAction.NEVER });
  }

  get theme() {
    return resolveTheme(this.#themeSetting, this.#prefersDark?.matches ?? false);
  }

  // MARK: - Excalidraw

  #render() {
    const theme = this.theme;
    this.#root.render(
      <StrictMode>
        <div className="opengrind-board" data-empty={this.#empty ? "true" : "false"}>
          <Excalidraw
            excalidrawAPI={(api) => this.#apiArrived(api)}
            initialData={{
              elements: this.#initial?.elements ?? [],
              files: this.#initial?.files ?? {},
              appState: { ...CANVAS_APP_STATE, theme },
              scrollToContent: true,
            }}
            theme={theme}
            langCode="en"
            name="Whiteboard"
            UIOptions={UI_OPTIONS}
            aiEnabled={false}
            validateEmbeddable={false}
            onChange={(elements, appState) => this.#changed(elements, appState)}
            onPointerDown={() => {
              this.#reporter.pointerDown();
              // The candidate takes the pen: a drawing still coming in is put in at once.
              this.#finishAnimation({ cut: true });
            }}
            onPointerUp={() => this.#reporter.pointerUp()}
          >
            <MainMenu>
              <MainMenu.DefaultItems.ClearCanvas />
            </MainMenu>
          </Excalidraw>
          <div className="opengrind-board__hint" aria-hidden="true">
            <div className="opengrind-board__hint-title">{this.#hint.title}</div>
            <div className="opengrind-board__hint-detail">{this.#hint.detail}</div>
          </div>
        </div>
      </StrictMode>,
    );
  }

  #apiArrived(api) {
    if (!api || this.#api === api) return;
    this.#api = api;
    this.#preloadFonts();
    this.#readyResolve(this);
  }

  /**
   * Excalidraw adds its font faces to `document.fonts` while it initialises the scene, a frame
   * or two after the API arrives; it redraws text whenever one finishes loading.
   */
  #preloadFonts(attempts = 60) {
    let found = false;
    for (const face of document.fonts) {
      if (!PRELOADED_FAMILIES.has(face.family.replace(/"/g, ""))) continue;
      found = true;
      if (face.status === "unloaded") face.load().catch(() => {});
    }
    if (!found && attempts > 0) requestAnimationFrame(() => this.#preloadFonts(attempts - 1));
  }

  #changed(elements, appState) {
    if (this.#resize === null) this.#inView = drawingInView(elements, appState);
    const version = sceneVersion(elements);
    if (version === this.#version) return; // selection, zoom, scroll: not the drawing
    this.#version = version;
    this.#setEmpty(elementCount(elements) === 0);
    if (!this.#loading) this.#reporter.userEdited();
  }

  // MARK: - The interviewer's figures

  /**
   * The engine's show (view.js planShow): the figure a write was for, whole in the free area when it fits at a
   * readable zoom, else what the write put in with its names; every other figure of the engine's wholly in or out. A
   * write that put nothing in moves the view only when the figure is out of the free area altogether.
   */
  #showEngine(added, figureId = null, { with: owner = null, step = false, again = false } = {}) {
    if (this.#reporter.isPointerDown) return;
    const id = figureId ?? engineFigure(added[0]);
    if (id === null || id === undefined) return;
    const fresh = added.filter((el) => !el.isDeleted);
    const target = this.#engineTarget(id, fresh.length ? boxOf(fresh) : null, owner);
    if (!target) return;
    if (id !== "@board") this.#lastShown = { id, owner };
    if (fresh.length === 0 && !again && overlaps(this.#toScreen(target.whole), target.free)) return this.#insetNow();
    // A figure all of whose ink is new was just put up.
    const ids = new Set(fresh.map((el) => el.id));
    const all = fresh.length > 0 && this.#settled(this.#api.getSceneElements()).every((el) => engineFigure(el) !== id || ids.has(el.id));
    let plan = planShow({ ...target, fresh: all, top: step && !all });
    // A note framed with its figure gives way rather than cut another figure: it is shown on its own, its figure wholly
    // in view or out like any other.
    if (owner !== null && plan?.cuts > 0) {
      const alone = this.#engineTarget(id, fresh.length ? boxOf(fresh) : null);
      const other = alone ? planShow({ ...alone, fresh: all }) : null;
      if (alone && (other === null || other.cuts < plan.cuts)) plan = other;
    }
    this.#moveView(plan);
    this.#insetNow();
  }

  /** The laser of the engine's point: the view brought to what it points at, as a cue's part, then the laser. */
  #pointEngine(rects) {
    // A point never moves the view when what it points at is in the free area already, and a point at the map while the map
    // stands small in the notes column lights it there, with a pulse in place of the laser.
    if (rects.length > 0 && this.#api) {
      const box = [Math.min(...rects.map((r) => r.x)), Math.min(...rects.map((r) => r.y)), Math.max(...rects.map((r) => r.x + r.width)), Math.max(...rects.map((r) => r.y + r.height))];
      const free = freeArea(this.#plannedView(), this.#chrome());
      const screen = this.#toScreen(box);
      const inside = screen[0] >= free[0] - 2 && screen[1] >= free[1] - 2 && screen[2] <= free[2] + 2 && screen[3] <= free[3] + 2;
      const map = this.#map;
      const mapInk = map ? this.#settled(this.#api.getSceneElements()).filter((el) => !el.isDeleted && engineFigure(el) === map.figure) : [];
      const onMap = mapInk.length > 0 && overlaps(boxOf(mapInk), box);
      const mapInView = mapInk.length > 0 && overlaps(this.#toScreen(boxOf(mapInk)), free);
      if (onMap && !mapInView) {
        this.#insetNow();
        this.#notes.pulse?.();
        this.#lastPointed = rects.map((r) => ({ x: r.x, y: r.y, width: r.width, height: r.height }));
        return;
      }
      if (inside) {
        this.#insetNow();
        this.#lastPointed = rects.map((r) => ({ x: r.x, y: r.y, width: r.width, height: r.height }));
        this.#pointAt(rects, { follow: false });
        return;
      }
    }
    if (!this.#reporter.isPointerDown && rects.length > 0) {
      const part = boxOf(rects.map((r) => ({ type: "rectangle", x: r.x, y: r.y, width: r.width, height: r.height, angle: 0, isDeleted: false })));
      const elements = this.#settled(this.#api.getSceneElements()).filter((el) => !el.isDeleted && engineFigure(el) !== null);
      // The figure pointed at: the one whose ink holds the first target's middle, else the nearest.
      const [cx, cy] = [rects[0].x + rects[0].width / 2, rects[0].y + rects[0].height / 2];
      const distance = (el) => {
        const [x0, y0, x1, y1] = getCommonBounds([el]);
        return Math.hypot(Math.max(x0 - cx, 0, cx - x1), Math.max(y0 - cy, 0, cy - y1));
      };
      const nearest = elements.reduce((best, el) => (!best || distance(el) < distance(best) ? el : best), null);
      const target = nearest ? this.#engineTarget(engineFigure(nearest), part) : null;
      if (target) this.#moveView(planShow(target));
      this.#insetNow();
    }
    this.#lastPointed = rects.map((r) => ({ x: r.x, y: r.y, width: r.width, height: r.height }));
    this.#pointAt(rects, { follow: false });
  }

  /**
   * What planShow needs to show figure `id` with `part` (scene box; null: the whole figure): the view, the free area,
   * the figure's box, the part's context (the name of the innermost box round it and that box, the names of the boxes
   * round that, then the figure's title; planShow keeps as many as fit, from the first), the
   * other figures' boxes and the figure's smallest words.
   */
  #engineTarget(id, part, owner = null) {
    const appState = this.#api.getAppState();
    if (!appState?.width) return null;
    const live = this.#settled(this.#api.getSceneElements()).filter((el) => !el.isDeleted && engineFigure(el) !== null);
    const mine = live.filter((el) => engineFigure(el) === id);
    if (mine.length === 0) return null;
    // A note is shown with the figure it belongs to, or as much of it as fits, nearest the note (figure.json engine.note).
    const theirs = owner !== null ? live.filter((el) => engineFigure(el) === owner) : [];
    const whole = boxOf([...mine, ...theirs]);
    const others = new Map();
    for (const el of live) {
      const other = engineFigure(el);
      if (other !== id && other !== owner) others.set(other, [...(others.get(other) ?? []), el]);
    }
    const context = [];
    if (theirs.length) {
      const own = boxOf(mine);
      part ??= own;
      const [x0, y0, x1, y1] = boxOf(theirs);
      // The part of it nearest the note: its right part when the note stands to its right, else its lower part. Smallest
      // slice first, so planShow keeps the largest slice that fits with the note.
      const right = own[0] >= x1 - 1;
      for (const share of [0.25, 0.5, 0.75]) context.push(right ? [x1 - (x1 - x0) * share, y0, x1, y1] : [x0, y1 - (y1 - y0) * share, x1, y1]);
      context.push([x0, y0, x1, y1]);
    }
    if (part) {
      const byPart = new Map();
      for (const el of mine) {
        const key = el.customData.engine.part ?? "";
        byPart.set(key, [...(byPart.get(key) ?? []), el]);
      }
      const holding = [];
      for (const list of byPart.values()) {
        const outline = list.find((el) => OUTLINES.has(el.type));
        const words = list.filter((el) => el.type === "text");
        if (!outline || words.length === 0) continue;
        const box = boxOf([outline]);
        if (box[0] <= part[0] + 1 && box[1] <= part[1] + 1 && box[2] >= part[2] - 1 && box[3] >= part[3] - 1) {
          holding.push({ area: (box[2] - box[0]) * (box[3] - box[1]), box, words: boxOf(words) });
        }
      }
      holding.sort((a, b) => a.area - b.area);
      // The innermost box's name, then that box whole (a pointed class, a marked cell), then the names round it.
      context.push(...holding.flatMap((h, i) => (i === 0 ? [h.words, h.box] : [h.words])));
      const title = byPart.get(TITLE_PART);
      if (title) context.push(boxOf(title));
    }
    const sizes = [...mine, ...theirs].filter((el) => el.type === "text" && el.fontSize > 0).map((el) => el.fontSize);
    const view = this.#plannedView();
    const chrome = this.#chrome();
    const floorOf = (els) => {
      const least = Math.min(...els.filter((el) => el.type === "text" && el.fontSize > 0).map((el) => el.fontSize));
      return Number.isFinite(least) ? Math.min(1, READABLE / least) : 0;
    };
    return {
      // What stands under the notes column is out of view: the column is opaque, so a figure there is never cut by it.
      view: { ...view, width: view.width - chrome.right },
      free: freeArea(view, chrome),
      frees: freeAreas(view, chrome),
      whole,
      part: part ?? whole,
      context,
      others: [...others.values()].map(boxOf),
      floors: [...others.values()].map(floorOf),
      // A lesson's map is shown whole down to smaller words than other figures: it is the overview (figure.json engine.map).
      ...(id === this.#map?.figure ? { readable: MAP_READABLE } : {}),
      smallest: sizes.length ? Math.min(...sizes) : null,
      // Every figure's words, and the page's controls over the canvas: no words are left under one when a view helps it.
      words: live.filter((el) => el.type === "text" && (el.text ?? "").trim() !== "").map((el) => boxOf([el])),
      controls: chrome.controls,
      // Each other figure's note with its figure, so a note leaves the view with its figure.
      notes: [...others.keys()].flatMap((note) => {
        const of = this.#engineHost?.ownerOf?.(note);
        if (of === null || of === undefined || of === id) return [];
        const theirs = live.filter((el) => engineFigure(el) === of);
        return [[boxOf(others.get(note)), theirs.length ? boxOf(theirs) : null]];
      }),
    };
  }

  /** What covers the canvas, read from the page: the tool bar and menu button, the zoom and undo buttons, the app's inset. */
  #chrome() {
    const rects = (selector) =>
      [...document.querySelectorAll(selector)]
        .map((el) => el.getBoundingClientRect())
        .filter((r) => r.width > 0 && r.height > 0)
        .map((r) => [r.left, r.top, r.right, r.bottom]);
    const top = [...rects(".excalidraw .App-toolbar"), ...rects(".excalidraw .main-menu-trigger")];
    const bottom = rects(".excalidraw .layer-ui__wrapper__footer-left");
    const inset = parseFloat(getComputedStyle(document.documentElement).getPropertyValue("--opengrind-bottom-inset")) || 0;
    // The controls words must not sit under: the tool bar, the menu button, the zoom and undo buttons, a lesson's notes.
    const column = this.#notes.rect;
    const controls = [...top, ...bottom, ...(column ? [column] : [])];
    const right = column ? Math.max(0, window.innerWidth - column[0]) : 0;
    // Before the chrome is laid out, the room it is known to take.
    return { top: top.length ? top : [[0, 0, 0, CHROME.top]], bottom, inset: bottom.length ? inset : Math.max(inset, CHROME.bottom), right, controls };
  }

  /**
   * The view as planShow reads it: where a glide still under way will end, so a point in the same reply as a show
   * plans from the show's view, not from a frame of the glide.
   */
  #plannedView() {
    const appState = this.#api.getAppState();
    const now = { width: appState.width, height: appState.height, zoom: appState.zoom?.value ?? 1, scrollX: appState.scrollX, scrollY: appState.scrollY };
    return this.#viewMoving() && this.#viewTarget ? { ...now, ...this.#viewTarget } : now;
  }

  /** A scene box [x0, y0, x1, y1] on screen, in CSS px of the canvas, in the planned view. */
  #toScreen(box) {
    const { zoom: z, scrollX, scrollY } = this.#plannedView();
    return [(box[0] + scrollX) * z, (box[1] + scrollY) * z, (box[2] + scrollX) * z, (box[3] + scrollY) * z];
  }

  /** Moves the view as planShow says: glides there, or goes at once with reduced motion. */
  #moveView(plan) {
    if (!plan) return;
    const appState = this.#api.getAppState();
    // Excalidraw centres a box at a zoom: the box the view will cover, centred where the plan puts it.
    const centre = { type: "rectangle", x: -plan.scrollX, y: -plan.scrollY, width: appState.width / plan.zoom, height: appState.height / plan.zoom, angle: 0, isDeleted: false };
    const animate = !this.#reduced();
    this.#api.scrollToContent([centre], { fitToViewport: true, viewportZoomFactor: 1, minZoom: plan.zoom, maxZoom: plan.zoom, animate, duration: VIEW_MOVE_MS });
    this.#viewMoveUntil = animate ? performance.now() + VIEW_MOVE_MS : 0;
    this.#viewTarget = { zoom: plan.zoom, scrollX: plan.scrollX, scrollY: plan.scrollY };
  }

  /** Whether the view is still gliding to where a show put it. */
  #viewMoving() {
    return performance.now() < this.#viewMoveUntil;
  }

  // MARK: - The notes column and the map's inset

  /** The column came, went or changed its width: the figure last shown is planned again in the free area left. */
  #columnChanged() {
    this.#maskTop();
    if (!this.#api || !this.#lastShown) return;
    const { id, owner } = this.#lastShown;
    requestAnimationFrame(() => this.#showEngine([], id, { with: owner, again: true }));
  }

  /**
   * In a lesson the strip above the free area is the panel's own colour, the tool bar and the menu button left showing: a figure
   * cut at the view's top never shows behind the tool bar.
   */
  #maskTop() {
    let c = this.#mask;
    if (!this.#notes.width) {
      if (c) c.hidden = true;
      return;
    }
    if (!c) document.body.append((c = this.#mask = Object.assign(document.createElement("canvas"), { className: "og-mask" })));
    const top = this.#chrome().top;
    const w = window.innerWidth;
    const h = Math.max(...top.map((r) => r[3])) + 8;
    const k = window.devicePixelRatio || 1;
    Object.assign(c, { hidden: false, width: w * k, height: h * k });
    Object.assign(c.style, { width: `${w}px`, height: `${h}px` });
    const g = c.getContext("2d");
    g.scale(k, k);
    g.fillStyle = getComputedStyle(document.documentElement).getPropertyValue("--opengrind-background").trim() || "#fff";
    g.fillRect(0, 0, w, h);
    for (const r of top) g.clearRect(r[0] - 2, r[1] - 2, r[2] - r[0] + 4, r[3] - r[1] + 4);
  }

  /** The inset was clicked: the map comes back into view. */
  #mapToView() {
    if (this.#map) this.#showEngine([], this.#map.figure, { again: true });
  }

  /**
   * The map's inset (figure.json engine.map): while the map stands on the board and the view leaves it out of the free area,
   * the column shows a picture of its shapes, what is lit in the accent, and what is lit in words; else no inset.
   */
  #insetNow() {
    if (!this.#api) return;
    const map = this.#map;
    const ink = map ? this.#settled(this.#api.getSceneElements()).filter((el) => !el.isDeleted && engineFigure(el) === map.figure) : [];
    const none = () => {
      this.#mapDrawn = null;
      this.#notes.inset(null);
    };
    if (!ink.length) return none();
    const chrome = this.#chrome();
    const free = freeArea(this.#plannedView(), chrome);
    const box = this.#toScreen(boxOf(ink));
    // Any of the map in view is the map: no inset beside it.
    const inView = overlaps(box, free);
    if (inView) return none();
    const words = map.lit ? `You are here: ${map.lit}` : map.title;
    // The map's shapes without their words, which would be too small to read, nor the paper under a line's words: what is
    // lit filled in the interviewer's ink, the rest pale, so where we are shows at a glance.
    const lit = new Set(map.keys ?? []);
    // A class map's tags (engine.classMap) are words too small to read here, so they go as well.
    const tagged = (el) => String(el.customData?.engine?.part ?? "").endsWith(TAG_SUFFIX);
    const shapes = ink.filter((el) => el.type !== "text" && el.backgroundColor !== "#ffffff" && !tagged(el)).map((el) => {
      const on = lit.has(el.customData?.engine?.part);
      const filled = el.backgroundColor && el.backgroundColor !== "transparent";
      return { ...el, strokeColor: on ? ACCENT.stroke : "#bdbccc", backgroundColor: filled ? (on ? ACCENT.muted : "#f1f0f6") : el.backgroundColor, strokeWidth: on ? 2.5 : el.strokeWidth };
    });
    const key = JSON.stringify([words, shapes.map((el) => [el.id, el.version])]);
    if (key === this.#mapDrawn) return;
    this.#mapDrawn = key;
    const room = this.#notes.insetRoom();
    const ratio = window.devicePixelRatio || 1;
    exportToCanvas({
      elements: shapes,
      appState: { exportBackground: false, viewBackgroundColor: "transparent", exportWithDarkMode: false },
      files: this.#api.getFiles(),
      exportPadding: 6,
      getDimensions: (w, h) => {
        const scale = Math.min(room.width / w, room.height / h, 1) * ratio;
        return { width: Math.round(w * scale), height: Math.round(h * scale), scale };
      },
    }).then((canvas) => {
      if (this.#mapDrawn !== key) return;
      canvas.style.width = `${canvas.width / ratio}px`;
      canvas.style.height = `${canvas.height / ratio}px`;
      this.#notes.inset(canvas, words);
    }).catch(none);
  }

  // MARK: - Drawn, not pasted

  /**
   * Runs a reveal: `order` (elements, already in the scene at their end state) fade in one after
   * another behind the pen-tip dot, and `moved` glide from where they were.
   */
  #runReveal(order, moved, timeline, live, gone = []) {
    const final = new Map();
    for (const el of order) final.set(el.id, { opacity: el.opacity });
    for (const m of moved) final.set(m.id, { ...final.get(m.id), x: m.to.x, y: m.to.y });
    // A part that left fades out and is gone at the end: what saving and the picture see is its end, gone.
    for (const el of gone) final.set(el.id, { isDeleted: true });
    const anim = {
      startedAt: performance.now(),
      timeline,
      appear: new Map(order.map((el, i) => [el.id, i])),
      glide: new Map(moved.map((m) => [m.id, m])),
      leave: new Map(gone.map((el) => [el.id, el.opacity])),
      final,
      pen: order.map((el) => penPoint(el, live)),
      cut: false,
    };
    this.#anim = anim;
    // The first frame now, in the same turn as the end state went in, so it never shows whole.
    this.#frame(anim, 0);
    let t = 0;
    this.#overlay.add({
      tick: (time) => {
        t = time - anim.startedAt;
        if (this.#anim === anim) {
          if (this.#reporter.isPointerDown || t >= timeline.end) this.#finishAnimation({ cut: this.#reporter.isPointerDown });
          else this.#frame(anim, t);
        }
        // Ticks while this drawing is coming in, then while its pen tip fades. The pen alone isn't
        // enough: on a redraw that moves things it isn't out yet on the first frames.
        return !anim.cut && (this.#anim === anim || penAt(anim.pen, timeline, t) !== null);
      },
      draw: (ctx, toScreen) => {
        const pen = anim.cut ? null : penAt(anim.pen, timeline, t);
        if (pen) drawPenDot(ctx, toScreen(pen.x, pen.y), pen.alpha, this.theme === "dark");
      },
    });
  }

  /**
   * One frame of a drawing coming in, at `t` ms. Reads the live scene and changes only the
   * interviewer's elements being revealed, so a stroke the candidate is making is never lost; out
   * of undo, and the version is taken after it so it never reads as the candidate's edit.
   */
  #frame(anim, t) {
    const started = performance.now();
    const live = this.#api.getSceneElementsIncludingDeleted();
    // Something changed the scene since the last version this page knew of (the candidate, by
    // keyboard): reported now, or this frame's version would hide it.
    if (sceneVersion(live) !== this.#version && !this.#loading) {
      this.#version = sceneVersion(live);
      this.#reporter.userEdited();
    }
    const { timeline } = anim;
    let changed = false;
    const next = live.map((el) => {
      const end = anim.final.get(el.id);
      if (!end || el.isDeleted) return el;
      const update = {};
      const i = anim.appear.get(el.id);
      if (i !== undefined) update.opacity = Math.round(end.opacity * revealAt(timeline, i, t));
      if (anim.leave.has(el.id)) {
        const k = leaveAt(timeline, t);
        if (k >= 1) update.isDeleted = true;
        else update.opacity = Math.round(anim.leave.get(el.id) * (1 - k));
      }
      const glide = anim.glide.get(el.id);
      if (glide) {
        const k = glideAt(timeline, t);
        update.x = glide.from.x + (glide.to.x - glide.from.x) * k;
        update.y = glide.from.y + (glide.to.y - glide.from.y) * k;
      }
      if (Object.keys(update).every((key) => update[key] === el[key])) return el;
      changed = true;
      return newElementWith(el, update);
    });
    if (!changed) return;
    this.#api.updateScene({ elements: next, captureUpdate: CaptureUpdateAction.NEVER });
    this.#version = sceneVersion(this.#api.getSceneElementsIncludingDeleted());
    const ms = performance.now() - started;
    this.#frameStats = { count: this.#frameStats.count + 1, totalMs: this.#frameStats.totalMs + ms, maxMs: Math.max(this.#frameStats.maxMs, ms) };
  }

  /** Puts a drawing still coming in in at once, as it ends. `cut`: also drop its pen-tip dot. */
  #finishAnimation({ cut = false } = {}) {
    const anim = this.#anim;
    if (!anim) return;
    this.#frame(anim, Infinity);
    this.#anim = null;
    if (cut) anim.cut = true;
  }

  /** The scene as it will be once a drawing coming in is all in: what saving, the picture and the plans see. */
  #settled(elements) {
    const anim = this.#anim;
    if (!anim) return elements;
    return elements.map((el) => {
      const end = anim.final.get(el.id);
      return end && !el.isDeleted ? { ...el, ...end } : el;
    });
  }

  // MARK: - The board engine's ink

  /**
   * The host the board engine draws through (engine/host.js), over this scene. Its writes are the
   * interviewer's: out of undo, never the candidate's edit, and pictured for the models as `draw`'s are.
   */
  engineHost() {
    if (this.#engineHost) return this.#engineHost;
    this.#engineHost = createHost({
      elements: () => this.#settled(this.#api.getSceneElementsIncludingDeleted()),
      convert: (skeletons) => convertToExcalidrawElements(skeletons, { regenerateIds: false }),
      commit: (elements) => this.#commitEngine(elements),
      settle: () => this.#finishAnimation({ cut: true }),
      reveal: ({ order, timeline, moved, leaving }) => this.#engineReveal(order, timeline, moved, leaving),
      show: (elements, figureId, options) => this.#showEngine(elements, figureId, options),
      view: () => {
        const appState = this.#api.getAppState();
        const [left, top, right, bottom] = getVisibleSceneBounds(appState);
        // The notes column's share is no room for figures.
        const less = this.#notes.width / (appState.zoom?.value ?? 1);
        return Number.isFinite(left) ? { x: left, y: top, width: Math.max(right - left - less, 1), height: bottom - top } : undefined;
      },
      column: (groups) => this.#notes.set(groups),
      room: (name) => this.#roomIs(name),
      inset: (info) => {
        this.#map = info ?? null;
        this.#mapDrawn = null;
        this.#insetNow();
      },
      pointAt: (rects) => this.#pointEngine(rects),
      lastLaser: () => this.#laser.last,
      reducedMotion: () => this.#reduced() || this.#reporter.isPointerDown,
      move: (el, at) => newElementWith(el, at),
    });
    return this.#engineHost;
  }

  /**
   * Resolves once the faces the engine measures with (engine/ink.js FONT_FACES) are loaded, so no
   * text is first painted in a fallback; after `timeoutMs` at most, so an open never hangs.
   */
  fontsReady(timeoutMs = 3000) {
    const families = new Set(Object.values(FONT_FACES));
    const familyOf = (face) => face.family.replace(/"/g, "");
    const wait = async () => {
      for (let frame = 0; frame < 600; frame++) {
        const faces = [...document.fonts].filter((face) => families.has(familyOf(face)));
        if (new Set(faces.map(familyOf)).size === families.size) {
          await Promise.all(faces.map((face) => face.load().catch(() => {})));
          return true;
        }
        await new Promise((resolve) => requestAnimationFrame(resolve));
      }
      return false;
    };
    return Promise.race([wait(), new Promise((resolve) => setTimeout(() => resolve(false), timeoutMs))]);
  }

  /** Writes the engine's scene: out of undo, read as no edit of the candidate's. */
  #commitEngine(elements) {
    this.#api.updateScene({ elements, captureUpdate: CaptureUpdateAction.NEVER });
    const now = this.#api.getSceneElementsIncludingDeleted();
    this.#version = sceneVersion(now);
    this.#setEmpty(elementCount(now) === 0);
    this.#reporter.interviewerDrew();
  }

  /** Whether motion is still: the system's reduced motion, or the app's own Reduce animations. */
  #reduced() {
    return this.#reducedMotion?.matches === true || this.#appReduced;
  }

  /** The engine's new elements come in in the order it gives; moved ones glide. */
  #engineReveal(order, timeline, moved, leaving = []) {
    const live = new Map(this.#api.getSceneElementsIncludingDeleted().map((el) => [el.id, el]));
    const elements = order.map((id) => live.get(id)).filter((el) => el && !el.isDeleted);
    const gone = leaving.map((id) => live.get(id)).filter((el) => el && !el.isDeleted);
    if (elements.length === 0 && moved.length === 0 && gone.length === 0) return;
    this.#runReveal(elements, moved, timeline, live, gone);
  }

  // MARK: - The laser

  /**
   * The teacher's laser on `rects` (scene coordinates): after a drawing still coming in, and after
   * bringing the targets into view if they aren't (never while the candidate's pointer is down).
   */
  #pointAt(rects, { follow = true } = {}) {
    let delay = 0;
    if (this.#anim) delay = Math.max(0, this.#anim.startedAt + this.#anim.timeline.end - performance.now());
    const appState = this.#api.getAppState();
    const targets = rects.map((r) => ({ type: "rectangle", x: r.x, y: r.y, width: r.width, height: r.height, angle: 0, isDeleted: false }));
    if (follow && !drawingInView(targets, appState, CHROME) && !this.#reporter.isPointerDown) {
      this.#api.scrollToContent(targets, { animate: true, duration: 300 });
      delay = Math.max(delay, 330);
    }
    // After the view has glided to what a show or the engine's point brought into view.
    delay = Math.max(delay, this.#viewMoveUntil - performance.now() + 30);
    const start = () => {
      this.#laserStartedAt = performance.now();
      this.#laser.point(rects, performance.now(), { reducedMotion: this.#reduced() });
      this.#overlay.add(this.#laserSource);
    };
    if (delay > 0) setTimeout(start, delay);
    else start();
  }

  /**
   * The panel changed layout (a tab shown, stacked, side by side, a divider dragged): if the whole
   * drawing was on screen before, keep it on screen, centred, rather than leave it where the old
   * viewport had it (cut off at the bottom of a stacked half). A drawing the candidate had panned
   * away from is left alone.
   */
  #resized() {
    this.#notes.resize(window.innerWidth);
    this.#maskTop();
    if (!this.#api) return;
    if (this.#resize === null) this.#resize = { wasInView: this.#inView, timer: null };
    clearTimeout(this.#resize.timer);
    this.#resize.timer = setTimeout(() => {
      const { wasInView } = this.#resize;
      this.#resize = null;
      const elements = this.#api.getSceneElements();
      const appState = this.#api.getAppState();
      this.#inView = drawingInView(elements, appState);
      if (wasInView && !this.#inView) {
        this.#api.scrollToContent(elements, { animate: false });
        this.#inView = drawingInView(elements, this.#api.getAppState());
      }
    }, 250);
  }

  #setEmpty(empty) {
    if (empty === this.#empty) return;
    this.#empty = empty;
    document.querySelector(".opengrind-board")?.setAttribute("data-empty", empty ? "true" : "false");
  }

  #state() {
    const elements = this.#api ? this.#api.getSceneElementsIncludingDeleted() : this.#initial?.elements ?? [];
    return { version: sceneVersion(elements), elementCount: elementCount(elements) };
  }

  #applyPageTheme() {
    document.documentElement.dataset.theme = this.theme;
  }

  #initialScene(initial, warn) {
    if (initial.scene === undefined || initial.scene === null) return null;
    try {
      const scene = parseScene(initial.scene);
      const restored = restore({ elements: scene.elements, files: scene.files, appState: scene.appState }, null, null);
      return { elements: restored.elements, files: restored.files ?? {} };
    } catch (error) {
      warn(`opengrindConfig.scene: ${error.message}`);
      return null;
    }
  }

  // MARK: - The picture

  async #takeSnapshot() {
    const elements = this.#settled(this.#api.getSceneElements());
    if (elements.length === 0) return blankPicture();
    let dimensions = null;
    const blob = await exportToBlob({
      elements,
      files: this.#api.getFiles(),
      appState: {
        exportBackground: true,
        viewBackgroundColor: PICTURE_BACKGROUND,
        exportWithDarkMode: false,
        exportEmbedScene: false,
      },
      mimeType: "image/png",
      exportPadding: PADDING,
      getDimensions: (width, height) => {
        dimensions = pictureDimensions(width, height);
        return dimensions;
      },
    });
    return {
      png: await base64(blob),
      width: dimensions.width,
      height: dimensions.height,
      elementCount: elements.length,
      candidateElements: candidateElementCount(elements, INTERVIEWER),
    };
  }
}

/** Whether every drawn element is inside the visible part of the canvas. */
function drawingInView(elements, appState, chrome = { top: 0, bottom: 0 }) {
  const drawn = elements.filter((element) => !element.isDeleted);
  if (drawn.length === 0 || !appState?.width) return false;
  const [minX, minY, maxX, maxY] = getCommonBounds(drawn);
  const [left, top, right, bottom] = getVisibleSceneBounds(appState);
  const zoom = appState.zoom?.value ?? 1;
  return minX >= left && minY >= top + chrome.top / zoom && maxX <= right && maxY <= bottom - chrome.bottom / zoom;
}

/** The box [x0, y0, x1, y1] of elements, in scene coordinates. */
function boxOf(elements) {
  return getCommonBounds(elements);
}

/** Whether two boxes [x0, y0, x1, y1] share any area. */
function overlaps(a, b) {
  return a[0] < b[2] && b[0] < a[2] && a[1] < b[3] && b[1] < a[3];
}

/** Where the pen-tip dot goes for an element: a line's start, the middle of anything else. */
function penPoint(el, live) {
  if (el.type === "line" || el.type === "arrow") return { x: el.x, y: el.y };
  const box = el.containerId ? live.get(el.containerId) ?? el : el;
  const [minX, minY, maxX, maxY] = getCommonBounds([box]);
  return { x: (minX + maxX) / 2, y: (minY + maxY) / 2 };
}

/** A cleared board's picture: plain white, small, so the models see "empty" rather than nothing. */
async function blankPicture() {
  const canvas = document.createElement("canvas");
  canvas.width = 320;
  canvas.height = 180;
  const context = canvas.getContext("2d");
  context.fillStyle = PICTURE_BACKGROUND;
  context.fillRect(0, 0, canvas.width, canvas.height);
  const blob = await new Promise((resolve, reject) =>
    canvas.toBlob((b) => (b ? resolve(b) : reject(new Error("the canvas made no PNG"))), "image/png"),
  );
  return { png: await base64(blob), width: canvas.width, height: canvas.height, elementCount: 0, candidateElements: 0 };
}

async function base64(blob) {
  const bytes = new Uint8Array(await blob.arrayBuffer());
  let binary = "";
  for (let i = 0; i < bytes.length; i += 0x8000) binary += String.fromCharCode(...bytes.subarray(i, i + 0x8000));
  return btoa(binary);
}
