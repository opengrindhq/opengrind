// One canvas over the whole board, under nobody's pointer, for what the teacher shows without
// drawing it: the laser and the pen-tip dot. Not part of the scene. It runs requestAnimationFrame
// only while something on it moves, and recomputes every point from Excalidraw's scroll and zoom
// each frame, so a dot stays on its target while the view moves.

import { penDotColour } from "./accent.js";

/**
 * @typedef {object} OverlaySource
 * @property {(now: number) => boolean} tick Moves on to `now`; false once it has nothing left to show.
 * @property {(ctx: CanvasRenderingContext2D, toScreen: (x: number, y: number) => {x: number, y: number}, now: number, zoom: number) => void} [draw]
 */

export class BoardOverlay {
  #canvas;
  #ctx;
  #view;
  #raf = null;
  #sources = new Set();
  #size = { width: 0, height: 0, ratio: 0 };
  #dirty = false;

  /** @param {{view: () => object | null}} options `view` returns Excalidraw's app state (scroll, zoom, offsets). */
  constructor({ view }) {
    this.#view = view;
    const canvas = document.createElement("canvas");
    canvas.className = "opengrind-overlay";
    canvas.setAttribute("aria-hidden", "true");
    document.body.appendChild(canvas);
    this.#canvas = canvas;
    this.#ctx = canvas.getContext("2d");
  }

  /** Starts showing `source` until its `tick` says it is done. */
  add(source) {
    this.#sources.add(source);
    this.#kick();
  }

  /** Whether anything is moving on the overlay. */
  get busy() {
    return this.#sources.size > 0;
  }

  #kick() {
    if (this.#raf === null) this.#raf = requestAnimationFrame((now) => this.#frame(now));
  }

  #frame(now) {
    this.#raf = null;
    const ctx = this.#ctx;
    this.#fit();
    ctx.setTransform(1, 0, 0, 1, 0, 0);
    ctx.clearRect(0, 0, this.#canvas.width, this.#canvas.height);
    ctx.setTransform(this.#size.ratio, 0, 0, this.#size.ratio, 0, 0);
    const app = this.#view();
    const zoom = app?.zoom?.value ?? 1;
    const scrollX = app?.scrollX ?? 0;
    const scrollY = app?.scrollY ?? 0;
    const offsetLeft = app?.offsetLeft ?? 0;
    const offsetTop = app?.offsetTop ?? 0;
    const toScreen = (x, y) => ({ x: (x + scrollX) * zoom + offsetLeft, y: (y + scrollY) * zoom + offsetTop });
    for (const source of [...this.#sources]) {
      let alive = false;
      try {
        alive = source.tick(now);
        source.draw?.(ctx, toScreen, now, zoom);
      } catch (error) {
        // A source that throws stops, rather than take the frame loop with it.
        alive = false;
        setTimeout(() => {
          throw error;
        });
      }
      if (!alive) this.#sources.delete(source);
    }
    this.#dirty = true;
    if (this.#sources.size > 0) this.#kick();
    else this.#clear();
  }

  #clear() {
    if (!this.#dirty) return;
    this.#ctx.setTransform(1, 0, 0, 1, 0, 0);
    this.#ctx.clearRect(0, 0, this.#canvas.width, this.#canvas.height);
    this.#dirty = false;
  }

  /** The canvas at the window's size, in device pixels. */
  #fit() {
    const ratio = window.devicePixelRatio || 1;
    const width = window.innerWidth;
    const height = window.innerHeight;
    if (width === this.#size.width && height === this.#size.height && ratio === this.#size.ratio) return;
    this.#size = { width, height, ratio };
    this.#canvas.width = Math.round(width * ratio);
    this.#canvas.height = Math.round(height * ratio);
  }
}

/** The pen-tip dot while a drawing comes in: the interviewer's indigo, lighter on the dark panel (accent.js). */
export function drawPenDot(ctx, p, alpha, dark) {
  const colour = penDotColour(dark);
  ctx.save();
  ctx.globalAlpha = alpha;
  const halo = ctx.createRadialGradient(p.x, p.y, 0, p.x, p.y, 9);
  halo.addColorStop(0, `rgba(${colour}, 0.45)`);
  halo.addColorStop(1, `rgba(${colour}, 0)`);
  ctx.fillStyle = halo;
  ctx.beginPath();
  ctx.arc(p.x, p.y, 9, 0, 2 * Math.PI);
  ctx.fill();
  ctx.fillStyle = `rgb(${colour})`;
  ctx.beginPath();
  ctx.arc(p.x, p.y, 3.2, 0, 2 * Math.PI);
  ctx.fill();
  ctx.restore();
}
