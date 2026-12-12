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
    const title = map.querySelector('.rmap-h .t'), small = map.querySelector('.rmap-h small'), newer = map.querySelector('.rmap-f .new');
    if (path) {
      title.textContent = 'The way through';
      small.textContent = steps === 1 ? '1 step' : steps + ' steps';
      return;
    }
    title.textContent = kind === 'step' ? 'The design so far' : 'The whole design';
    small.textContent = kind !== 'step' || mapParts.length === 0 ? '' : (held ? 'before step ' : 'after step ') + page.dataset.number;
    if (mapParts.length) {
      if (animate && owns && !still && at > 0) {
        setStage(mapParts, at - 1, false);
        requestAnimationFrame(() => requestAnimationFrame(() => setStage(mapParts, at, true)));
      } else {
        setStage(mapParts, at, owns);
      }
    }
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
      if (page === current) { show(page, true); }
    });
    row.appendChild(button);
    think.parentNode.insertBefore(row, think.nextSibling);
  });

  // A staged picture in the text: a stepper under it, from its first stage.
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
    go(0, false);
  }));

  if (!map) { return; }
  // Folded above the page on a narrow window: a tap opens it.
  map.querySelector('.rmap-h').addEventListener('click', () => map.classList.toggle('open'));
  // The map opened large, at the stage it shows.
  const big = map.querySelector('.rmap-f .big');
  if (big && svg) {
    big.addEventListener('click', () => {
      const handler = window.webkit && window.webkit.messageHandlers && window.webkit.messageHandlers.expandFigure;
      if (handler) { handler.postMessage({ svg: svg.outerHTML, caption: map.querySelector('.rmap-h .t').textContent }); }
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
