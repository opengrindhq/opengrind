// Expand's page (body.stage): the drawing alone in a view that zooms and pans, run by the app after story.js, in the app's own script
// world. One copy for both apps, as story.js.
//
// The view opens fitted: the whole drawing, as large as the room shows it. The scale is the drawing's own (its viewBox, as the page
// draws it inline), so 100% is its size in the text. What zooms it, all into this one scale:
// - ⌘ or Ctrl with + or = (in), − (out) and 0 (100%), ⇧1 (fit): the whiteboard's keys. The page answers them while it has the
//   keyboard; the app's buttons and its own keys call ogFigureZoom(what) otherwise.
// - ⌘ or Ctrl with the wheel, a trackpad pinch (WebKit's gesture events, or Chromium's Ctrl+wheel) and two fingers on a touch
//   screen: toward the pointer.
// - A double-click: in toward it, or back to fit when zoomed in.
// The wheel and a drag (hand cursor) pan a drawing larger than the view; one smaller is kept centred on that side. Every change is told
// to the app (figureZoom: percent, fitted, and whether it can zoom further either way), which shows the percentage.
(() => {
  const body = document.body;
  if (!body || !body.classList.contains('stage') || window.ogFigureZoom) { return; }
  const svg = document.querySelector('body > svg.sd');
  const box = svg && svg.viewBox && svg.viewBox.baseVal;
  if (!box || !(box.width > 0) || !(box.height > 0)) { return; }

  const LADDER = [0.25, 0.33, 0.5, 0.67, 0.75, 0.9, 1, 1.25, 1.5, 1.75, 2, 2.5, 3, 4, 5];
  const MOST = 5;
  const PAD = 28;
  const view = document.createElement('div');
  view.className = 'viewport';
  svg.parentNode.insertBefore(view, svg);
  view.appendChild(svg);
  // The text's drawing opens it on a click and says so with a zoom-in cursor, which comes along in its copy: here a click opens nothing.
  svg.style.removeProperty('cursor');
  svg.style.width = box.width + 'px';
  svg.style.height = box.height + 'px';

  // aim: where a step that is still easing ends, so a key pressed again before then steps on from there, not from part way.
  let scale = 1, x = 0, y = 0, fitted = true, frame = 0, said = '', aim = null;
  const handler = window.webkit && window.webkit.messageHandlers && window.webkit.messageHandlers.figureZoom;
  const still = () => window.ogFigureZoom.reduceMotion || window.matchMedia('(prefers-reduced-motion: reduce)').matches;
  const fitScale = () => Math.max(0.01, Math.min((view.clientWidth - 2 * PAD) / box.width, (view.clientHeight - 2 * PAD) / box.height));
  const least = () => Math.min(LADDER[0], fitScale());
  const most = () => Math.max(MOST, fitScale());
  const clampScale = (s) => Math.min(most(), Math.max(least(), s));

  // A side the drawing fills is kept within the view (PAD of room past its edge); a side it doesn't is centred.
  const keep = () => {
    const w = box.width * scale, h = box.height * scale, vw = view.clientWidth, vh = view.clientHeight;
    x = w + 2 * PAD <= vw ? (vw - w) / 2 : Math.min(PAD, Math.max(vw - w - PAD, x));
    y = h + 2 * PAD <= vh ? (vh - h) / 2 : Math.min(PAD, Math.max(vh - h - PAD, y));
  };
  const tell = () => {
    const pans = box.width * scale + 2 * PAD > view.clientWidth + 1 || box.height * scale + 2 * PAD > view.clientHeight + 1;
    view.classList.toggle('pans', pans);
    const now = { percent: Math.round(scale * 100), fitted, canIn: scale < most() - 1e-6, canOut: scale > least() + 1e-6 };
    const key = JSON.stringify(now);
    if (key === said) { return; }
    said = key;
    if (handler) { handler.postMessage(now); }
  };
  const draw = () => {
    keep();
    svg.style.transform = 'translate(' + x + 'px, ' + y + 'px) scale(' + scale + ')';
    tell();
  };
  // To scale `s` with the view point (px, py) staying where it is on the drawing.
  const zoomAt = (s, px, py) => {
    s = clampScale(s);
    x = px - ((px - x) / scale) * s;
    y = py - ((py - y) / scale) * s;
    scale = s;
    fitted = false;
    draw();
  };
  const centre = () => [view.clientWidth / 2, view.clientHeight / 2];
  // A step (a key, a button, a double-click) eases there in 0.18 s; the wheel, a pinch and a drag follow the hand at once.
  const ease = (s, px, py, fit) => {
    cancelAnimationFrame(frame);
    const end = () => {
      if (fit) { fitNow(); } else { zoomAt(s, px, py); }
    };
    if (still()) { end(); return; }
    const from = { scale, x, y };
    let to;
    if (fit) {
      const f = fitScale();
      to = { scale: f, x: (view.clientWidth - box.width * f) / 2, y: (view.clientHeight - box.height * f) / 2 };
    } else {
      const t = clampScale(s);
      to = { scale: t, x: px - ((px - x) / scale) * t, y: py - ((py - y) / scale) * t };
      // Where it ends once kept in the view, so the ease doesn't run past and jump back.
      const saved = { scale, x, y };
      scale = to.scale; x = to.x; y = to.y; keep();
      to = { scale, x, y };
      scale = saved.scale; x = saved.x; y = saved.y;
    }
    aim = to.scale;
    const start = performance.now();
    const step = (now) => {
      const t = Math.min(1, (now - start) / 180), k = 1 - Math.pow(1 - t, 3);
      scale = from.scale + (to.scale - from.scale) * k;
      x = from.x + (to.x - from.x) * k;
      y = from.y + (to.y - from.y) * k;
      if (t < 1) {
        svg.style.transform = 'translate(' + x + 'px, ' + y + 'px) scale(' + scale + ')';
        frame = requestAnimationFrame(step);
      } else { aim = null; end(); }
    };
    frame = requestAnimationFrame(step);
  };
  // The wheel, a pinch or a drag takes over from a step that is easing.
  const stop = () => { cancelAnimationFrame(frame); aim = null; };
  const fitNow = () => {
    scale = fitScale();
    x = (view.clientWidth - box.width * scale) / 2;
    y = (view.clientHeight - box.height * scale) / 2;
    fitted = true;
    draw();
  };
  // The next step of the ladder past the scale now, either way; the fitted scale is a step too.
  const next = (up) => {
    const steps = LADDER.concat([fitScale()]).sort((a, b) => a - b);
    const from = aim === null ? scale : aim;
    const found = up ? steps.find((s) => s > from * 1.01) : steps.slice().reverse().find((s) => s < from / 1.01);
    return found === undefined ? (up ? most() : least()) : found;
  };

  window.ogFigureZoom = (what) => {
    const [cx, cy] = centre();
    if (what === 'in') { ease(next(true), cx, cy, false); }
    else if (what === 'out') { ease(next(false), cx, cy, false); }
    else if (what === 'actual') { ease(1, cx, cy, false); }
    else if (what === 'fit') { ease(0, 0, 0, true); }
  };
  window.ogFigureZoom.reduceMotion = false;

  // The keys, while the page has the keyboard.
  document.addEventListener('keydown', (e) => {
    if (e.altKey || e.isComposing) { return; }
    const mod = e.metaKey || e.ctrlKey;
    let what = null;
    if (mod && (e.key === '=' || e.key === '+' || e.code === 'Equal' || e.code === 'NumpadAdd')) { what = 'in'; }
    else if (mod && (e.key === '-' || e.key === '_' || e.code === 'Minus' || e.code === 'NumpadSubtract')) { what = 'out'; }
    else if (mod && !e.shiftKey && (e.key === '0' || e.code === 'Digit0' || e.code === 'Numpad0')) { what = 'actual'; }
    else if (!mod && e.shiftKey && (e.code === 'Digit1' || e.key === '!')) { what = 'fit'; }
    if (!what) { return; }
    e.preventDefault();
    e.stopPropagation();
    window.ogFigureZoom(what);
  }, true);

  const point = (e) => {
    const r = view.getBoundingClientRect();
    return [e.clientX - r.left, e.clientY - r.top];
  };
  // A pinch WebKit tells as gesture events (Safari's); while one runs, its Ctrl+wheel twins (if any) are left alone.
  let gesture = null;
  view.addEventListener('gesturestart', (e) => { e.preventDefault(); stop(); gesture = { scale, at: point(e) }; });
  view.addEventListener('gesturechange', (e) => {
    e.preventDefault();
    if (gesture) { zoomAt(gesture.scale * e.scale, gesture.at[0], gesture.at[1]); }
  });
  view.addEventListener('gestureend', (e) => { e.preventDefault(); gesture = null; });
  view.addEventListener('wheel', (e) => {
    e.preventDefault();
    if (gesture) { return; }
    stop();
    const unit = e.deltaMode === 1 ? 16 : e.deltaMode === 2 ? view.clientHeight : 1;
    if (e.ctrlKey || e.metaKey) {
      const [px, py] = point(e);
      // A pinch sends small steps; a mouse wheel's notch (about 100) is held to about a quarter, as one press of a key.
      zoomAt(scale * Math.exp(-Math.max(-25, Math.min(25, e.deltaY * unit)) * 0.01), px, py);
      return;
    }
    const dx = (e.shiftKey && !e.deltaX ? e.deltaY : e.deltaX) * unit, dy = (e.shiftKey && !e.deltaX ? 0 : e.deltaY) * unit;
    x -= dx;
    y -= dy;
    draw();
  }, { passive: false });

  // A drag pans; two fingers on a touch screen pinch.
  const down = new Map();
  let pinch = null, drag = null;
  view.addEventListener('pointerdown', (e) => {
    if (e.button !== 0 && e.pointerType === 'mouse') { return; }
    stop();
    down.set(e.pointerId, point(e));
    view.setPointerCapture(e.pointerId);
    if (down.size === 2) {
      const [a, b] = Array.from(down.values());
      pinch = { scale, gap: Math.hypot(a[0] - b[0], a[1] - b[1]) || 1 };
      drag = null;
    } else if (down.size === 1) {
      drag = { at: point(e), x, y };
      view.classList.add('panning');
    }
  });
  view.addEventListener('pointermove', (e) => {
    if (!down.has(e.pointerId)) { return; }
    down.set(e.pointerId, point(e));
    if (pinch && down.size === 2) {
      const [a, b] = Array.from(down.values());
      zoomAt(pinch.scale * (Math.hypot(a[0] - b[0], a[1] - b[1]) / pinch.gap), (a[0] + b[0]) / 2, (a[1] + b[1]) / 2);
    } else if (drag) {
      const [px, py] = point(e);
      x = drag.x + px - drag.at[0];
      y = drag.y + py - drag.at[1];
      draw();
    }
  });
  const up = (e) => {
    down.delete(e.pointerId);
    if (down.size < 2) { pinch = null; }
    if (down.size === 0) { drag = null; view.classList.remove('panning'); }
  };
  view.addEventListener('pointerup', up);
  view.addEventListener('pointercancel', up);
  view.addEventListener('dblclick', (e) => {
    e.preventDefault();
    if (!fitted && scale > fitScale() * 1.01) { ease(0, 0, 0, true); return; }
    const [px, py] = point(e);
    ease(Math.max(fitScale() * 2, 1), px, py, false);
  });

  // A new size of window keeps a fitted drawing fitted, and any other where it was.
  new ResizeObserver(() => { if (fitted) { fitNow(); } else { draw(); } }).observe(view);
  fitNow();
})();
