// A design question written as a story, read in either app's solution reader: run by the app on the page StoryPage built, in the
// app's own script world (the page itself runs no script). One copy for both apps, as story.css.
//
// Each section.page says what it is (data-kind, data-number), the map's stage read beside it (data-stage, an index; -1 none) and
// whether it adds that stage (data-owns). The map, aside.rmap, is drawn once with every stage: svg[data-stages], and a part shown at
// some stages only wrapped in g[data-in][data-out] (indices; no data-out, to the end). With body.thinking a step that adds a stage
// keeps the map as it was until its Show the answer. On a page of every section the map follows the scroll.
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
  const still = body.classList.contains('still') || (window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches);
  const pages = Array.from(document.querySelectorAll('section.page'));
  const map = document.querySelector('aside.rmap');
  const svg = map ? map.querySelector('.rmap-fig svg[data-stages]') : null;
  const parts = (root) => Array.from(root.querySelectorAll('g[data-in], g[data-out]'));
  const mapParts = svg ? parts(svg) : [];
  // Counted from the way through, which lists every step: a page of one section holds one step at most.
  const steps = map ? map.querySelectorAll('.rmap-path li').length : 0;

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

  // The map's first stage is put in place at once. As drawn, the map shows its last stage; set with the fade on, the parts of
  // later steps would show and fade out over the first page read.
  let placed = false;
  const place = (list, s, fresh) => {
    list.forEach((g) => { g.style.transition = 'none'; });
    setStage(list, s, fresh);
    if (svg) { svg.getBoundingClientRect(); }
    list.forEach((g) => { g.style.transition = ''; });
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
  // The map's shapes in the drawing's units, once it is laid out: the stages each shows at, and its box.
  let shapes = null;
  const measure = () => {
    if (shapes) { return shapes; }
    const screen = svg.getScreenCTM();
    if (!screen || svg.getBoundingClientRect().width === 0) { return null; }
    const back = screen.inverse();
    shapes = [];
    svg.querySelectorAll('path, use, rect, circle, ellipse, line, polyline, polygon, text, image').forEach((el) => {
      if (el.closest('defs')) { return; }
      let b;
      try { b = el.getBBox(); } catch (e) { return; }
      if (b.width === 0 && b.height === 0) { return; }
      const m = back.multiply(el.getScreenCTM());
      const at = ([x, y]) => [m.a * x + m.c * y + m.e, m.b * x + m.d * y + m.f];
      const corners = [[b.x, b.y], [b.x + b.width, b.y], [b.x, b.y + b.height], [b.x + b.width, b.y + b.height]].map(at);
      const xs = corners.map((c) => c[0]), ys = corners.map((c) => c[1]);
      let from = 0, to = Infinity;
      for (let e = el.parentNode; e && e !== svg; e = e.parentNode) {
        if (e.hasAttribute('data-in')) { from = Math.max(from, parseInt(e.getAttribute('data-in'), 10)); }
        if (e.hasAttribute('data-out')) { to = Math.min(to, parseInt(e.getAttribute('data-out'), 10)); }
      }
      shapes.push({ from, to, box: [Math.min(...xs), Math.min(...ys), Math.max(...xs), Math.max(...ys)] });
    });
    return shapes;
  };
  const around = (list) => list.reduce((b, { box }) => (b ? [Math.min(b[0], box[0]), Math.min(b[1], box[1]), Math.max(b[2], box[2]),
    Math.max(b[3], box[3])] : box.slice()), null);
  const wide = (box) => box[2] - box[0], tall = (box) => box[3] - box[1];
  const roomy = (box, by) => [box[0] - by, box[1] - by, box[2] + by, box[3] + by];
  const view = (el, box) => el.setAttribute('viewBox', [box[0], box[1], wide(box), tall(box)].map((v) => Math.round(v * 10) / 10).join(' '));

  let mapAt = null;
  // The design so far at stage mapAt, in the drawing's units: what shows beside the page and what Expand opens.
  let full = null;
  const fitMap = (s) => {
    if (!svg) { return; }
    if (s !== null && s !== undefined) { mapAt = s; }
    if (mapAt === null) { return; }
    const all = measure();
    if (!all) { return; }
    const box = around(all.filter((p) => p.from <= mapAt && mapAt < p.to));
    if (!box) { return; }
    full = roomy(box, PAD);
    view(svg, full);
    svg.style.width = wide(full) + 'px'; // never wider than the column (story.css)
  };

  let current = null;
  const show = (page, animate) => {
    if (!map || !page) { return; }
    current = page;
    const kind = page.dataset.kind;
    const stage = parseInt(page.dataset.stage || '-1', 10);
    const held = body.classList.contains('thinking') && page.dataset.owns === '1' && !page.classList.contains('shown') && !!page.querySelector('p.think');
    const owns = page.dataset.owns === '1' && !held;
    const at = held ? stage - 1 : stage;
    const early = kind === 'question' || kind === 'scope' || kind === 'numbers';
    const path = early || at < 0 || !svg;
    map.classList.toggle('path', path);
    const title = map.querySelector('.rmap-h .t'), after = map.querySelector('.rmap-h small'), newer = map.querySelector('.rmap-f .new');
    if (path) {
      title.textContent = 'The way through';
      after.textContent = steps === 1 ? '1 step' : steps + ' steps';
      return;
    }
    title.textContent = kind === 'step' ? 'The design so far' : 'The whole design';
    after.textContent = kind !== 'step' || mapParts.length === 0 ? '' : (held ? 'before step ' : 'after step ') + page.dataset.number;
    if (mapParts.length) {
      const first = !placed;
      placed = true;
      if (animate && owns && !still && at > 0) {
        (first ? place : setStage)(mapParts, at - 1, false);
        requestAnimationFrame(() => requestAnimationFrame(() => setStage(mapParts, at, true)));
      } else {
        (first ? place : setStage)(mapParts, at, owns);
      }
    }
    fitMap(at);
    map.querySelectorAll('.rmap-f .dots i').forEach((dot, i) => { dot.classList.toggle('on', i <= at); dot.classList.toggle('now', i === at); });
    newer.textContent = owns && mapParts.length && mapParts.some((g) => {
      const a = g.hasAttribute('data-in') ? parseInt(g.getAttribute('data-in'), 10) : 0;
      return a === at && a > 0;
    }) ? 'New in this step' : '';
  };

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
      if (page === current) { show(page, true); }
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
  window.addEventListener('resize', () => { fit(); fitMap(); });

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

  if (!map) { return; }
  // Folded above the page on a narrow window: a tap opens it.
  map.querySelector('.rmap-h').addEventListener('click', () => { map.classList.toggle('open'); fitMap(); });
  // The map opened large, at the stage it shows.
  const big = map.querySelector('.rmap-f .big');
  if (big && svg) {
    big.addEventListener('click', () => {
      const handler = window.webkit && window.webkit.messageHandlers && window.webkit.messageHandlers.expandFigure;
      if (!handler) { return; }
      const copy = svg.cloneNode(true);
      if (full) { view(copy, full); copy.style.width = ''; copy.style.maxWidth = wide(full) + 'px'; }
      handler.postMessage({ svg: copy.outerHTML, caption: map.querySelector('.rmap-h .t').textContent });
    });
  }

  // One section: its stage, the parts it adds coming in. Every section: the one scrolled to.
  if (pages.length === 1) {
    show(pages[0], true);
    return;
  }
  const scroller = () => {
    const doc = document.getElementById('doc');
    return doc && doc.scrollHeight > doc.clientHeight + 1 ? doc : (document.scrollingElement || document.documentElement);
  };
  const follow = () => {
    const page = scroller();
    const top = page.id === 'doc' ? page.getBoundingClientRect().top : 0;
    let read = pages[0];
    pages.forEach((p) => { if (p.getBoundingClientRect().top - top <= 160) { read = p; } });
    if (page.scrollTop >= page.scrollHeight - page.clientHeight - 2) { read = pages[pages.length - 1]; }
    if (read !== current) { show(read, false); }
  };
  document.addEventListener('scroll', follow, { capture: true, passive: true });
  window.addEventListener('resize', follow);
  follow();
})();
