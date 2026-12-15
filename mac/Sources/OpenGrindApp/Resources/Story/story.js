// A design question written as a story, read in either app's solution reader: run by the app on the page StoryPage built, in the
// app's own script world (the page itself runs no script). One copy for both apps, as story.css.
//
// Each section.page says what it is (data-kind, data-number), the map's stage read beside it (data-stage, an index; -1 none) and
// whether it adds that stage (data-owns). The map, aside.rmap, is drawn once with every stage: svg[data-stages], and a part shown at
// some stages only wrapped in g[data-in][data-out] (indices; no data-out, to the end). With body.thinking a step that adds a stage
// keeps the map as it was until its Show the answer. On a page of every section the map follows the scroll.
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
  // The map at stage s: cut to the design so far and, when that comes out too small to read beside the page, to a close-up of what
  // the step adds (`adds`) and the boxes it joins, with a small map of the whole under it that says where the close-up is.
  const WORDS = 16;        // a label's size in a drawing's own units
  const READABLE = 11;     // a map whose labels come out this big is shown whole
  const WORTH = 1.2;       // a close-up has to make the labels this much larger
  const LEAST = [380, 190]; // a close-up holds at least this much of the drawing
  const MARGIN = 18;       // around what a close-up shows; its edges fade over it
  // The map's shapes in the drawing's units, once it is laid out: the stages each shows at, its box, and where a line ends.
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
      const filled = (el.getAttribute('fill') || 'none') !== 'none';
      const d = el.tagName === 'path' && !filled ? (el.getAttribute('d') || '').match(/-?[\d.]+/g) || [] : [];
      shapes.push({
        el, from, to, filled, word: el.tagName === 'use' || el.tagName === 'text',
        box: [Math.min(...xs), Math.min(...ys), Math.max(...xs), Math.max(...ys)],
        ends: d.length > 3 ? [[+d[0], +d[1]], [+d[d.length - 2], +d[d.length - 1]]].map(at) : [],
      });
    });
    return shapes;
  };
  const around = (list) => list.reduce((b, { box }) => (b ? [Math.min(b[0], box[0]), Math.min(b[1], box[1]), Math.max(b[2], box[2]),
    Math.max(b[3], box[3])] : box.slice()), null);
  const holds = (box, [x, y], slack) => x > box[0] - slack && x < box[2] + slack && y > box[1] - slack && y < box[3] + slack;
  const wide = (box) => box[2] - box[0], tall = (box) => box[3] - box[1];
  // What stage s adds, with the boxes its lines end at and those whose words it changes; null when it adds nothing.
  const added = (seen, s) => {
    const fresh = seen.filter((p) => p.from === s);
    if (s === 0 || fresh.length === 0) { return null; }
    const boxes = seen.filter((p) => p.filled && !p.word && wide(p.box) > 60 && wide(p.box) < 320 && tall(p.box) > 24);
    const joined = (box) => fresh.some((p) => p.ends.some((end) => holds(box, end, 9)));
    const near = boxes.filter(({ box }) => joined(box)
      || fresh.some((p) => p.word && holds(box, [(p.box[0] + p.box[2]) / 2, (p.box[1] + p.box[3]) / 2], 0)));
    // A line that ends at a queue ends at its cap, a shape of its own: the queue is the box beside it.
    seen.filter((p) => p.filled && !p.word && wide(p.box) <= 60 && joined(p.box)).forEach((cap) => boxes.forEach((p) => {
      if (cap.box[0] <= p.box[2] + 3 && cap.box[2] >= p.box[0] - 3 && Math.abs(cap.box[1] + cap.box[3] - p.box[1] - p.box[3]) < 16) { near.push(p); }
    }));
    const box = around(fresh.concat(near)), all = around(seen);
    [0, 1].forEach((i) => {
      const short = LEAST[i] - (box[i + 2] - box[i]);
      if (short > 0 && all[i + 2] - all[i] > LEAST[i]) {
        box[i] = Math.max(all[i], Math.min(box[i] - short / 2, all[i + 2] - LEAST[i]));
        box[i + 2] = box[i] + LEAST[i];
      }
    });
    return box;
  };
  const roomy = (box, by) => [box[0] - by, box[1] - by, box[2] + by, box[3] + by];
  const view = (el, box) => el.setAttribute('viewBox', [box[0], box[1], wide(box), tall(box)].map((v) => Math.round(v * 10) / 10).join(' '));
  const svgNS = 'http://www.w3.org/2000/svg';

  // The small map of the whole design, made the first time a close-up needs it.
  let whole = null;
  const small = () => {
    if (whole) { return whole; }
    const holder = document.createElement('div');
    holder.className = 'rmap-whole';
    holder.setAttribute('aria-hidden', 'true');
    const copy = svg.cloneNode(true);
    ['style', 'data-frame', 'role', 'aria-label'].forEach((name) => copy.removeAttribute(name));
    copy.querySelectorAll('defs').forEach((defs) => defs.remove()); // its letters are the map's own, above it
    const mark = document.createElementNS(svgNS, 'rect');
    mark.setAttribute('class', 'here');
    copy.appendChild(mark);
    holder.appendChild(copy);
    const fig = map.querySelector('.rmap-fig');
    fig.parentNode.insertBefore(holder, fig.nextSibling);
    whole = { holder, copy, mark, parts: parts(copy) };
    return whole;
  };

  let mapAt = null, mapAdds = false;
  // The design so far at stage mapAt, in the drawing's units: what Expand opens, whatever is shown beside the page.
  let full = null;
  const fitMap = (s, adds) => {
    if (!svg) { return; }
    if (s !== null && s !== undefined) { mapAt = s; mapAdds = !!adds; }
    if (mapAt === null) { return; }
    const all = measure();
    if (!all) { return; }
    const seen = all.filter((p) => p.from <= mapAt && mapAt < p.to);
    const box = around(seen);
    if (!box) { return; }
    full = roomy(box, PAD);
    const room = svg.parentNode.clientWidth - parseFloat(getComputedStyle(svg.parentNode).paddingLeft) * 2;
    const scale = (b) => Math.min(1, room / wide(b), Math.max(240, window.innerHeight * 0.6) / tall(b));
    const part = mapAdds && WORDS * room / wide(full) < READABLE ? added(seen, mapAt) : null;
    const near = part && roomy(part, MARGIN);
    const close = !!near && scale(near) >= scale(full) * WORTH;
    const shown = close ? near : full;
    view(svg, shown);
    svg.style.width = wide(shown) * (close ? scale(shown) : 1) + 'px'; // never wider than the column (story.css)
    map.classList.toggle('close', close);
    // A label the close-up's edge would cut is left out.
    const words = new Map();
    all.forEach((p) => {
      if (p.word) { words.set(p.el.parentNode, (words.get(p.el.parentNode) || []).concat(p)); }
    });
    words.forEach((letters, label) => {
      const b = around(letters);
      label.classList.toggle('cut', close && !(b[0] >= near[0] && b[1] >= near[1] && b[2] <= near[2] && b[3] <= near[3]));
    });
    if (!close) { return; }
    const { copy, mark, parts: copied } = small();
    setStage(copied, mapAt, false);
    view(copy, full);
    const line = wide(full) / 110;
    Object.entries({ x: near[0], y: near[1], width: wide(near), height: tall(near), rx: line * 4, 'stroke-width': line })
      .forEach(([name, value]) => mark.setAttribute(name, Math.round(value * 10) / 10));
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
    fitMap(at, owns);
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
      row.querySelector('.of').textContent = (at + 1) + ' of ' + names.length;
      row.querySelector('.prev').disabled = at === 0;
      row.querySelector('.next').disabled = at === names.length - 1;
    };
    row.querySelector('.prev').addEventListener('click', () => go(at - 1, false));
    row.querySelector('.next').addEventListener('click', () => go(at + 1, true));
    const caption = figure.querySelector('figcaption');
    figure.insertBefore(row, caption);
    go(names.length - 1, false);
  }));

  // A picture's Expand (the app adds it on the figure) goes at the end of its caption, off the drawing.
  document.querySelectorAll('article figure').forEach((figure) => {
    const button = figure.querySelector(':scope > .expand'), caption = figure.querySelector('figcaption');
    if (button && caption) { caption.appendChild(button); }
  });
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
  // The map opened large, at the stage it shows: the whole of it, also from a close-up.
  const big = map.querySelector('.rmap-f .big');
  if (big && svg) {
    big.addEventListener('click', () => {
      const handler = window.webkit && window.webkit.messageHandlers && window.webkit.messageHandlers.expandFigure;
      if (!handler) { return; }
      const copy = svg.cloneNode(true);
      copy.querySelectorAll('.cut').forEach((label) => label.classList.remove('cut'));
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
