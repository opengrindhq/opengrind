// Prototype: an Excalidraw scene as a few lines of text for the interviewer, instead of a
// picture. Run in a page that has the scene (excalidraw.com keeps it in localStorage under
// "excalidraw"): paste this file, then describeBoard(JSON.parse(localStorage.excalidraw)).
// Node: `node try.js scene.json`. Handwriting is only located here; reading it is
// read-handwriting.swift's job.
//
// What it understands, from the first real board drawn in a recorded session: numbers written as text
// (with or without boxes round them) in a row are an array; arrows between values are a tree
// or graph whether or not the values sit in shapes; arcs drawn by hand between two values
// are links like arrows are; a mark through a word crosses it out.

function describeBoard(all) {
  const els = all.filter((e) => !e.isDeleted);
  if (els.length === 0) return "Board: empty.";
  const byId = new Map(els.map((e) => [e.id, e]));
  const shapes = els.filter((e) => ["rectangle", "ellipse", "diamond"].includes(e.type));
  const texts = els.filter((e) => e.type === "text");
  const strokes = els.filter((e) => e.type === "freedraw");

  const clean = (s) => s.replace(/\s+/g, " ").trim();
  const box = (e) => ({ x1: e.x, y1: e.y, x2: e.x + e.width, y2: e.y + e.height });
  const center = (e) => ({ x: e.x + e.width / 2, y: e.y + e.height / 2 });
  const inside = (p, b) => p.x >= b.x1 && p.x <= b.x2 && p.y >= b.y1 && p.y <= b.y2;
  const distance = (p, b) => Math.hypot(Math.max(b.x1 - p.x, 0, p.x - b.x2), Math.max(b.y1 - p.y, 0, p.y - b.y2));
  const ends = (e) => {
    const p = e.points, a = p[0], b = p[p.length - 1];
    return [{ x: e.x + a[0], y: e.y + a[1] }, { x: e.x + b[0], y: e.y + b[1] }];
  };

  // Labels: text bound to a shape or an arrow, or typed on top of a shape.
  const label = new Map();
  for (const t of texts) if (t.containerId && byId.has(t.containerId)) label.set(t.containerId, clean(t.text));
  const loose = texts.filter((t) => !t.containerId || !byId.has(t.containerId));
  const absorbed = new Set();
  for (const s of shapes) {
    if (label.has(s.id)) continue;
    const t = loose.find((t) => !absorbed.has(t.id) && inside(center(t), box(s)));
    if (t) { label.set(s.id, clean(t.text)); absorbed.add(t.id); }
  }
  // Things a link can join: shapes and loose text.
  const nodes = [...shapes, ...loose.filter((t) => !absorbed.has(t.id))];
  const name = (n) => (n.type === "text" ? clean(n.text) : label.get(n.id) ?? `an empty ${n.type === "rectangle" ? "box" : n.type}`);

  // Distance from a point to an element, in the element's own frame: rotated text ("binary
  // search tree" written along a tree's edge) has an axis-aligned box far larger than itself.
  const reachOf = (p, n) => {
    const c = center(n), a = -(n.angle ?? 0);
    const q = { x: c.x + (p.x - c.x) * Math.cos(a) - (p.y - c.y) * Math.sin(a), y: c.y + (p.x - c.x) * Math.sin(a) + (p.y - c.y) * Math.cos(a) };
    return distance(q, box(n));
  };
  // Of the things within reach, the one whose middle is nearest: an arrow ending between a value
  // and its label belongs to the value it points at.
  const nearest = (p, reach) => {
    let best = null, bestD = Infinity;
    for (const n of nodes) {
      if (reachOf(p, n) >= reach) continue;
      const d = Math.hypot(center(n).x - p.x, center(n).y - p.y);
      if (d < bestD) { bestD = d; best = n; }
    }
    return best;
  };
  // Links: arrows and lines (bound, or ending near something: people rarely bind), and hand-drawn
  // strokes whose two ends sit at two different things.
  const links = [];
  for (const a of els.filter((e) => e.type === "arrow" || e.type === "line")) {
    const [p, q] = ends(a);
    const pick = (binding, pt) => (binding && byId.has(binding.elementId) ? byId.get(binding.elementId) : nearest(pt, 40));
    links.push({ el: a, from: pick(a.startBinding, p), to: pick(a.endBinding, q),
                 directed: a.type === "arrow" && !!a.endArrowhead, label: label.get(a.id) });
  }
  const connectors = new Set();
  for (const s of strokes) {
    const [p, q] = ends(s);
    const from = nearest(p, 30), to = nearest(q, 30);
    if (from && to && from !== to) { links.push({ el: s, from, to, directed: false, drawn: true }); connectors.add(s.id); }
  }

  // Rows: three or more things side by side with even gaps (an array), or boxes touching.
  // A value joined to something below or above it is a tree node, not an array cell.
  const vertical = new Set();
  for (const l of links) {
    if (!l.from || !l.to) continue;
    const dy = Math.abs(center(l.from).y - center(l.to).y), h = Math.max(l.from.height, l.to.height);
    if (dy > h) { vertical.add(l.from.id); vertical.add(l.to.id); }
  }
  const rows = findRows(nodes.filter((n) => !vertical.has(n.id) && n.type !== "ellipse"));
  const rowOf = new Map();
  rows.forEach((r, i) => r.forEach((n, j) => rowOf.set(n.id, { row: i, index: j })));

  // Where things are, in words, relative to everything drawn.
  const xs = els.flatMap((e) => [box(e).x1, box(e).x2]), ys = els.flatMap((e) => [box(e).y1, box(e).y2]);
  const W = { x1: Math.min(...xs), x2: Math.max(...xs), y1: Math.min(...ys), y2: Math.max(...ys) };
  const where = (p) => {
    const fx = (p.x - W.x1) / Math.max(1, W.x2 - W.x1), fy = (p.y - W.y1) / Math.max(1, W.y2 - W.y1);
    const v = fy < 0.33 ? "top" : fy > 0.67 ? "bottom" : "";
    const h = fx < 0.33 ? "left" : fx > 0.67 ? "right" : "";
    return [v, h].filter(Boolean).join(" ") || "centre";
  };

  const said = new Set();  // nodes already described
  const lines = [];
  const cell = (n) => { const r = rowOf.get(n.id); return r ? `${name(n)} [${r.index}]` : name(n); };

  // Arrays, with the links drawn over them ("1 [0] → 3 [2]": a jump).
  rows.forEach((r, i) => {
    r.forEach((n) => said.add(n.id));
    const caption = captionFor(r);
    lines.push(`- Array${caption ? ` "${caption}"` : ""}, left to right (${where(center(r[0]))}): [${r.map(name).join(", ")}]`);
    const over = links.filter((l) => (l.from && rowOf.get(l.from.id)?.row === i) || (l.to && rowOf.get(l.to.id)?.row === i))
      .sort((a, b) => (a.from ? rowOf.get(a.from.id)?.index ?? 0 : 0) - (b.from ? rowOf.get(b.from.id)?.index ?? 0 : 0));
    if (over.length) {
      lines.push(`  Links over it: ${over.map((l) => `${l.from ? cell(l.from) : "?"} ${l.directed || l.drawn ? "→" : "—"} ${l.to ? cell(l.to) : "past the end"}`).join(", ")}`);
      over.forEach((l) => (l.done = true));
    }
  });

  // Trees and graphs: what is left of the links between two things.
  const edges = links.filter((l) => !l.done && l.from && l.to);
  if (edges.length) {
    const parents = new Map();
    edges.forEach((e) => parents.set(e.to.id, (parents.get(e.to.id) ?? 0) + 1));
    const isTree = edges.every((e) => e.directed || e.drawn) && [...parents.values()].every((n) => n === 1);
    if (isTree) {
      const children = new Map();
      edges.forEach((e) => children.set(e.from.id, [...(children.get(e.from.id) ?? []), e.to]));
      // Left child first, as drawn.
      children.forEach((c) => c.sort((a, b) => center(a).x - center(b).x));
      const roots = [...new Set(edges.map((e) => e.from))].filter((n) => !parents.has(n.id));
      for (const root of roots) {
        const levels = [];
        let level = [root];
        while (level.length) { levels.push(level); level = level.flatMap((n) => children.get(n.id) ?? []); }
        const pairs = edges.filter((e) => reaches(root, e.from, children)).map((e) => `${name(e.from)} → ${name(e.to)}`);
        lines.push(`- Tree (${where(center(root))}), root ${name(root)}; by level: ${levels.map((l) => l.map(name).join(" ")).join(" | ")}`);
        lines.push(`  Edges: ${pairs.join(", ")}`);
      }
    } else {
      lines.push(`- Graph: ${edges.map((e) => `${name(e.from)} ${e.directed ? "→" : "—"} ${name(e.to)}${e.label ? ` ("${e.label}")` : ""}`).join(", ")}`);
    }
    edges.forEach((e) => { said.add(e.from.id); said.add(e.to.id); e.done = true; });
  }
  for (const l of links.filter((l) => !l.done)) {
    lines.push(`- Arrow from ${l.from ? cell(l.from) : "nothing"} to ${l.to ? cell(l.to) : "nothing"} (${where(center(l.el))})`);
    for (const n of [l.from, l.to]) if (n) said.add(n.id);
  }

  // Whatever else is on the board: shapes on their own, notes, crossed-out words.
  const marks = [...strokes.filter((s) => !connectors.has(s.id)), ...els.filter((e) => e.type === "line")];
  for (const n of nodes) {
    if (said.has(n.id) || n.captioned) continue;
    if (n.type === "text") {
      const struck = marks.some((m) => crossesOut(box(m), box(n)));
      lines.push(`- ${struck ? "Crossed out" : "Note"} (${where(center(n))}): "${clean(n.text)}"`);
    } else {
      lines.push(`- ${n.type === "rectangle" ? "Box" : n.type === "ellipse" ? "Circle" : "Diamond"}${label.has(n.id) ? ` "${label.get(n.id)}"` : ""} (${where(center(n))})`);
    }
  }
  // Handwriting: strokes that join nothing, grouped by nearness, minus strike-throughs.
  const writing = strokes.filter((s) => !connectors.has(s.id) && !nodes.some((n) => n.type === "text" && crossesOut(box(s), box(n))));
  for (const c of cluster(writing)) lines.push(`- Handwriting or a sketch (${where(center(c))}), not read yet`);

  return "Board:\n" + lines.join("\n");

  function reaches(root, n, children) {
    if (root === n) return true;
    return (children.get(root.id) ?? []).some((c) => reaches(c, n, children));
  }
  // Text just above or left of a row names it ("nums").
  function captionFor(row) {
    const b = row.reduce((m, n) => ({ x1: Math.min(m.x1, n.x), y1: Math.min(m.y1, n.y), x2: Math.max(m.x2, n.x + n.width), y2: Math.max(m.y2, n.y + n.height) }),
      { x1: Infinity, y1: Infinity, x2: -Infinity, y2: -Infinity });
    const c = nodes.find((n) => n.type === "text" && !rowOf.has(n.id) && !vertical.has(n.id) && distance(center(n), b) < 60 && !/^-?\d+$/.test(clean(n.text)));
    if (c) c.captioned = true;
    return c ? clean(c.text) : null;
  }
  // A thin mark through the middle of most of a word.
  function crossesOut(m, t) {
    const mid = (t.y1 + t.y2) / 2, overlap = Math.min(m.x2, t.x2) - Math.max(m.x1, t.x1);
    return m.y1 <= mid + 6 && m.y2 >= mid - 6 && overlap > 0.6 * (t.x2 - t.x1) && m.y2 - m.y1 < 1.6 * (t.y2 - t.y1);
  }
  function findRows(candidates) {
    const sorted = [...candidates].sort((a, b) => a.x - b.x);
    const rows = [], taken = new Set();
    for (const s of sorted) {
      if (taken.has(s.id)) continue;
      const row = [s];
      for (const t of sorted) {
        if (taken.has(t.id) || row.includes(t) || t.x <= row[row.length - 1].x) continue;
        const last = row[row.length - 1], h = Math.max(last.height, t.height);
        const aligned = Math.abs(center(t).y - center(last).y) < h / 2;
        const gap = t.x - (last.x + last.width);
        // Touching boxes, or values a few characters apart.
        if (aligned && gap > -last.width / 3 && gap < Math.max(4 * h, last.width * 0.6)) row.push(t);
      }
      const steps = row.slice(1).map((n, i) => center(n).x - center(row[i]).x);
      const even = steps.length > 0 && Math.max(...steps) <= 1.8 * Math.min(...steps);
      const boxes = row.every((n) => n.type === "rectangle");
      if ((boxes && row.length >= 2) || (row.length >= 3 && even)) { rows.push(row); row.forEach((n) => taken.add(n.id)); }
    }
    return rows;
  }
  function cluster(items) {
    const groups = [];
    for (const it of items) {
      const b = box(it), grown = { x1: b.x1 - 30, y1: b.y1 - 20, x2: b.x2 + 30, y2: b.y2 + 20 };
      const near = groups.filter((g) => g.x1 < grown.x2 && g.x2 > grown.x1 && g.y1 < grown.y2 && g.y2 > grown.y1);
      const merged = near.reduce((m, g) => ({ x1: Math.min(m.x1, g.x1), y1: Math.min(m.y1, g.y1), x2: Math.max(m.x2, g.x2), y2: Math.max(m.y2, g.y2) }), b);
      for (const g of near) groups.splice(groups.indexOf(g), 1);
      groups.push(merged);
    }
    return groups.map((g) => ({ x: g.x1, y: g.y1, width: g.x2 - g.x1, height: g.y2 - g.y1 }));
  }
}

if (typeof module !== "undefined") module.exports = { describeBoard };
