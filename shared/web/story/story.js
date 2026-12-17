// A design question written as a story, read in either app's solution reader: run by the app on the page StoryPage built, in the
// app's own script world (the page itself runs no script). One copy for both apps, as story.css.
//
// Each section.page says what it is (data-kind, data-number). The map, div.story-map (hidden), is drawn once with every stage:
// svg[data-stages], and a part shown at some stages only wrapped in g[data-in][data-out] (indices; no data-out, to the end). Each
// step ends with section.sofar[data-stage][data-owns]: the map is copied there at that stage, cut to what it shows by then, the
// parts the step adds marked. With body.thinking it waits, with the step's answer, until its Show the answer (story.css).
//
// A figure the build drew that steps, on any other page (a DSA solution's run, figure.drawn[data-steps]): a stepper under it, Back,
// the step, Next and Play. A run opens at its start (data-opens="start"); Play walks it a step a second to its end. The step shown is
// kept on the drawing (data-at; data-run for a run), so Expand opens the picture at that step and steps it there too.
//
// Expand's page (body.stage) holds the drawing alone: a stepped one gets the same stepper under it, and ← → and Space. Each step there
// is told to the app (figureStep: the id Expand put on the drawing, data-expanded, and the step), which hands it to the page Expand
// was pressed on (ogFigureStep), so the picture there is at the same step when Expand closes.
window.ogFigureStep = (id, at) => {
  if (!document.body || document.body.classList.contains('stage')) { return; }
  const svg = Array.from(document.querySelectorAll('svg[data-expanded]')).find((one) => one.getAttribute('data-expanded') === id);
  if (svg && svg.ogGo) { svg.ogGo(at); }
};
(() => {
  const body = document.body;
  if (!body || body.classList.contains('story')) { return; }
  // Back, the step, Next and Play (for a run) for svg's stages, at stage `from`; onGo(at) hears each step. Returns the row; keys(e)
  // steps it from a key press. svg.ogGo(i) steps it from outside.
  const stepper = (svg, run, from, onGo) => {
    const count = (svg.getAttribute('data-stages') || '').split(/\s+/).filter(Boolean).length;
    const list = Array.from(svg.querySelectorAll('g[data-in], g[data-out]'));
    if (count < 2 || list.length === 0) { return null; }
    const row = document.createElement('div');
    row.className = 'stepper';
    row.innerHTML = '<button class="prev" aria-label="Step before">‹</button><span class="of" aria-live="polite"></span>'
      + '<button class="next" aria-label="Next step">›</button>' + (run ? '<button class="play" aria-label="Play">▶</button>' : '');
    const of = row.querySelector('.of'), prev = row.querySelector('.prev'), next = row.querySelector('.next'), play = row.querySelector('.play');
    let at = 0, timer = null;
    const stop = () => { if (timer) { clearInterval(timer); timer = null; } if (play) { play.textContent = '▶'; play.setAttribute('aria-label', 'Play'); } };
    const go = (i) => {
      at = Math.max(0, Math.min(count - 1, i));
      list.forEach((g) => {
        const a = g.hasAttribute('data-in') ? parseInt(g.getAttribute('data-in'), 10) : 0;
        const b = g.hasAttribute('data-out') ? parseInt(g.getAttribute('data-out'), 10) : Infinity;
        g.style.opacity = a <= at && at < b ? '1' : '0';
      });
      svg.setAttribute('data-at', String(at));
      of.textContent = run ? (at === 0 ? 'Start' : 'Step ' + at + ' of ' + (count - 1)) : (at + 1) + ' of ' + count;
      prev.disabled = at === 0;
      next.disabled = at === count - 1;
      if (onGo) { onGo(at); }
    };
    const toggle = () => {
      if (!play) { return; }
      if (timer) { stop(); return; }
      if (at === count - 1) { go(0); }
      play.textContent = '❚❚';
      play.setAttribute('aria-label', 'Pause');
      timer = setInterval(() => { if (at >= count - 1) { stop(); } else { go(at + 1); } }, 1000);
    };
    prev.addEventListener('click', () => { stop(); go(at - 1); });
    next.addEventListener('click', () => { stop(); go(at + 1); });
    if (play) { play.addEventListener('click', toggle); }
    if (run) { svg.setAttribute('data-run', ''); }
    svg.ogGo = (i) => { if (i !== at) { stop(); go(i); } };
    go(from);
    row.keys = (e) => {
      if (e.key === 'ArrowLeft') { stop(); go(at - 1); } else if (e.key === 'ArrowRight') { stop(); go(at + 1); } else if (e.key === ' ' && play) { toggle(); } else { return; }
      e.preventDefault();
    };
    return row;
  };

  if (body.classList.contains('stage')) {
    const svg = document.querySelector('body > svg[data-stages][data-at]');
    const handler = window.webkit && window.webkit.messageHandlers && window.webkit.messageHandlers.figureStep;
    const id = svg && svg.getAttribute('data-expanded');
    const told = handler && id ? (at) => handler.postMessage({ id, at }) : null;
    const row = svg && stepper(svg, svg.hasAttribute('data-run'), parseInt(svg.getAttribute('data-at'), 10) || 0, told);
    if (!row) { return; }
    body.classList.add('stepped');
    body.appendChild(row);
    document.addEventListener('keydown', row.keys);
    return;
  }
  document.querySelectorAll('figure.drawn[data-steps]').forEach((figure) => {
    const svg = figure.querySelector('svg[data-stages]');
    const run = figure.getAttribute('data-opens') === 'start';
    const row = svg && stepper(svg, run, run ? 0 : Infinity);
    if (row) { figure.insertBefore(row, figure.querySelector('figcaption')); }
  });
})();

(() => {
  const body = document.body;
  if (!body || !body.classList.contains('story')) { return; }
  const pages = Array.from(document.querySelectorAll('section.page'));
  const parts = (root) => Array.from(root.querySelectorAll('g[data-in], g[data-out]'));
  const drawnMap = document.querySelector('.story-map figure') || document.querySelector('.story-map svg[data-stages]');

  // Stage s shows the parts with in <= s < out; those that come in at s are marked while `fresh`.
  const setStage = (list, s, fresh) => {
    list.forEach((g) => {
      const a = g.hasAttribute('data-in') ? parseInt(g.getAttribute('data-in'), 10) : 0;
      const b = g.hasAttribute('data-out') ? parseInt(g.getAttribute('data-out'), 10) : Infinity;
      const on = a <= s && s < b;
      g.style.opacity = on ? '1' : '0';
      g.classList.toggle('fresh', !!fresh && on && a === s && a > 0);
    });
  };

  // A picture's frame, fitted to what it shows. The page draws a picture placed at one stage in the whole figure's frame: it is cut to
  // its own ink, so no empty room is kept around it.
  // Measured once the picture is laid out (one hidden under Think first or a folded map waits until it shows).
  const PAD = 12;
  const shownAt = (el, root, s) => {
    for (let e = el.parentNode; e && e !== root; e = e.parentNode) {
      if (e.hasAttribute && (e.hasAttribute('data-in') || e.hasAttribute('data-out'))) {
        const a = e.hasAttribute('data-in') ? parseInt(e.getAttribute('data-in'), 10) : 0;
        const b = e.hasAttribute('data-out') ? parseInt(e.getAttribute('data-out'), 10) : Infinity;
        if (s === null ? b !== Infinity : !(a <= s && s < b)) { return false; }
      }
    }
    return true;
  };
  // The ink at stage s (null: what the picture shows as drawn), in the svg's own units; null when it isn't laid out.
  const ink = (svg, s) => {
    const screen = svg.getScreenCTM();
    if (!screen || svg.getBoundingClientRect().width === 0) { return null; }
    const back = screen.inverse();
    let box = null;
    svg.querySelectorAll('path, use, rect, circle, ellipse, line, polyline, polygon, text, image').forEach((el) => {
      if (el.closest('defs') || !shownAt(el, svg, s)) { return; }
      let b;
      try { b = el.getBBox(); } catch (e) { return; }
      if (b.width === 0 && b.height === 0) { return; }
      const m = back.multiply(el.getScreenCTM());
      [[b.x, b.y], [b.x + b.width, b.y], [b.x, b.y + b.height], [b.x + b.width, b.y + b.height]].forEach(([x, y]) => {
        const px = m.a * x + m.c * y + m.e, py = m.b * x + m.d * y + m.f;
        box = box ? [Math.min(box[0], px), Math.min(box[1], py), Math.max(box[2], px), Math.max(box[3], py)] : [px, py, px, py];
      });
    });
    return box;
  };
  const frame = (svg, box) => {
    if (!svg.dataset.frame) { svg.dataset.frame = svg.getAttribute('viewBox') || ''; }
    const whole = svg.dataset.frame.split(/[\s,]+/).map(Number);
    if (!box || whole.length !== 4) { return; }
    const x0 = Math.max(whole[0], box[0] - PAD), y0 = Math.max(whole[1], box[1] - PAD);
    const x1 = Math.min(whole[0] + whole[2], box[2] + PAD), y1 = Math.min(whole[1] + whole[3], box[3] + PAD);
    const w = Math.ceil(x1 - x0), h = Math.ceil(y1 - y0);
    svg.setAttribute('viewBox', [x0, y0, w, h].map((v) => Math.round(v * 10) / 10).join(' '));
    svg.style.maxWidth = w + 'px';
    const figure = svg.closest('figure');
    if (figure) { figure.style.setProperty('--w', w + 'px'); }
  };
  // A picture in the text with no stepper: cut to its ink, once. A stepped one keeps the frame of all its stages, so it doesn't move.
  const fitted = new WeakSet();
  const fit = () => {
    document.querySelectorAll('article figure svg.sd').forEach((svg) => {
      if (fitted.has(svg) || svg.hasAttribute('data-stages')) { return; }
      const box = ink(svg, null);
      if (box) { frame(svg, box); fitted.add(svg); }
    });
  };
  const WORDS = 16;        // a label's size in a drawing's own units
  const READABLE = 11;     // the least a label may come out on the final design's own page
  const around = (list) => list.reduce((b, { box }) => (b ? [Math.min(b[0], box[0]), Math.min(b[1], box[1]), Math.max(b[2], box[2]),
    Math.max(b[3], box[3])] : box.slice()), null);
  const wide = (box) => box[2] - box[0], tall = (box) => box[3] - box[1];
  const roomy = (box, by) => [box[0] - by, box[1] - by, box[2] + by, box[3] + by];
  const view = (el, box) => el.setAttribute('viewBox', [box[0], box[1], wide(box), tall(box)].map((v) => Math.round(v * 10) / 10).join(' '));

  // The end of a step: the map at its stage, cut to its ink at that stage and drawn at its own size (story.css keeps it within the
  // window). Drawn once laid out: one under Think first waits until its answer shows.
  const drawSoFar = (box) => {
    if (!drawnMap || box.dataset.drawn) { return; }
    const s = parseInt(box.dataset.stage || '-1', 10);
    const hold = box.querySelector('.sofar-fig');
    if (s < 0 || !hold) { return; }
    const copy = drawnMap.cloneNode(true);
    copy.querySelectorAll('figcaption, .expand, .expand-row').forEach((c) => c.remove());
    hold.appendChild(copy);
    const svg = copy.matches('svg') ? copy : copy.querySelector('svg');
    if (!svg) { return; }
    const list = parts(svg);
    list.forEach((g) => { g.style.transition = 'none'; });
    setStage(list, s, box.dataset.owns === '1');
    const at = ink(svg, s);
    if (!at) { hold.removeChild(copy); return; }
    box.dataset.drawn = '1';
    list.forEach((g) => { if (g.style.opacity === '0') { g.style.display = 'none'; } });
    const full = roomy(at, PAD);
    view(svg, full);
    svg.style.width = Math.round(wide(full)) + 'px';
    const row = document.createElement('div');
    row.className = 'expand-row';
    const big = document.createElement('button');
    big.className = 'big';
    big.textContent = 'Expand';
    big.addEventListener('click', () => {
      const handler = window.webkit && window.webkit.messageHandlers && window.webkit.messageHandlers.expandFigure;
      if (!handler) { return; }
      const large = svg.cloneNode(true);
      large.style.width = '';
      large.style.maxWidth = Math.round(wide(full)) + 'px';
      handler.postMessage({ svg: large.outerHTML, caption: box.querySelector('h4').textContent });
    });
    row.appendChild(big);
    hold.appendChild(row);
  };
  const soFar = Array.from(document.querySelectorAll('section.sofar[data-stage]'));
  const drawAll = () => soFar.forEach((box) => { if (box.getBoundingClientRect().width > 0) { drawSoFar(box); } });

  // Think first: each step's question, and the rest of it behind a tap.
  pages.forEach((page) => {
    const think = page.querySelector('p.think');
    if (!think) { return; }
    const row = document.createElement('div');
    row.className = 'reveal-row';
    const button = document.createElement('button');
    button.className = 'reveal';
    button.textContent = 'Show the answer';
    button.addEventListener('click', () => {
      page.classList.add('shown');
      fit();
      drawAll();
    });
    row.appendChild(button);
    think.parentNode.insertBefore(row, think.nextSibling);
  });

  // A staged picture in the text: shown whole, as the page draws it, with a stepper under it to build it up again stage by stage.
  pages.forEach((page) => page.querySelectorAll('figure[data-stages]').forEach((figure) => {
    const own = figure.querySelector('svg[data-stages]');
    const names = ((own && own.getAttribute('data-stages')) || figure.getAttribute('data-stages') || '').split(/\s+/).filter(Boolean);
    const list = own ? parts(own) : [];
    if (list.length === 0 || names.length < 2) { return; }
    const row = document.createElement('div');
    row.className = 'stepper';
    row.innerHTML = '<button class="prev" aria-label="Stage before">‹</button><span class="of"></span><button class="next" aria-label="Next stage">›</button>';
    let at = 0;
    const go = (i, fresh) => {
      at = Math.max(0, Math.min(names.length - 1, i));
      setStage(list, at, fresh);
      own.setAttribute('data-at', String(at));
      row.querySelector('.of').textContent = (at + 1) + ' of ' + names.length;
      row.querySelector('.prev').disabled = at === 0;
      row.querySelector('.next').disabled = at === names.length - 1;
    };
    row.querySelector('.prev').addEventListener('click', () => go(at - 1, false));
    row.querySelector('.next').addEventListener('click', () => go(at + 1, true));
    own.ogGo = (i) => go(i, false); // the step reached in Expand (ogFigureStep)
    const caption = figure.querySelector('figcaption');
    figure.insertBefore(row, caption);
    go(names.length - 1, false);
  }));

  fit();
  window.addEventListener('resize', fit);

  // The final design's own page: its picture is the whole map, so the map beside it steps aside and the picture has the room.
  if (pages.length === 1 && pages[0].dataset.kind === 'final') {
    const grid = document.querySelector('.story-grid');
    if (grid) { grid.classList.add('solo'); }
    fit();
    // The whole design in one look: as tall as what the window has left under the title, while its labels read.
    const picture = document.querySelector('article figure.sketch'), drawing = picture && picture.querySelector('svg');
    const whole = () => {
      if (!drawing) { return; }
      const box = drawing.viewBox.baseVal;
      const left = window.innerHeight - 250;
      const scale = Math.min(1, Math.max(READABLE / WORDS, left / box.height));
      picture.style.setProperty('--w', Math.round(box.width * scale) + 'px');
    };
    whole();
    window.addEventListener('resize', whole);
    return;
  }

  // Each step's end, drawn as it comes near: on a page of every section most are far below.
  if ('IntersectionObserver' in window) {
    const near = new IntersectionObserver((seen) => seen.forEach((e) => { if (e.isIntersecting) { drawSoFar(e.target); } }), { rootMargin: '800px' });
    soFar.forEach((box) => near.observe(box));
  }
  drawAll();
})();
