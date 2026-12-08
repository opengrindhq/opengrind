// Builds pictures.json from picks.json and a directory of downloaded library files.
//
//   node mac/board/pictures/build-pictures.mjs <directory of library files>
//
// A library file is found by the file name of the pick's "source". Pick fields:
//   library, source, item, name, aliases, nodes        the pick itself
//   notext, outer, keep, drop, stroke, unfill           optional clean-up of one item
//   custom + elements                                   a picture drawn here, not taken from a library
// The output is deterministic: pictures sorted by name, one per line.
import { readFileSync, writeFileSync } from "node:fs";
import { basename, dirname, join } from "node:path";
import { fileURLToPath } from "node:url";

const here = dirname(fileURLToPath(import.meta.url));
const libDir = process.argv[2];
if (!libDir) {
  console.error("usage: node build-pictures.mjs <directory of library files>");
  process.exit(1);
}

const SIZE = 80; // larger side of every picture
const MAX_ELEMENTS = 80;
const MAX_BYTES = 12 * 1024;
const MAX_POINTS = 60;
const RDP_TOLERANCE = 0.6;

const round1 = (n) => Math.round(n * 10) / 10;
const cache = new Map();

function loadItems(source) {
  const file = basename(source);
  if (!cache.has(file)) {
    const data = JSON.parse(readFileSync(join(libDir, file), "utf8"));
    const list = data.libraryItems
      ? data.libraryItems.map((it) => (Array.isArray(it) ? it : it.elements))
      : data.library;
    cache.set(file, list);
  }
  return cache.get(file);
}

function rotatePoint(px, py, cx, cy, a) {
  const c = Math.cos(a);
  const s = Math.sin(a);
  return [cx + (px - cx) * c - (py - cy) * s, cy + (px - cx) * s + (py - cy) * c];
}

// One line weight keeps the library looking like one hand; dense pictures ask for 1 in picks.json.
function strokeOf() {
  return 2;
}

function isLight(color) {
  const m = /^#([0-9a-f]{3}|[0-9a-f]{6})$/i.exec(color || "");
  if (!m) return false;
  let h = m[1];
  if (h.length === 3) h = [...h].map((ch) => ch + ch).join("");
  const v = [0, 2, 4].map((i) => parseInt(h.slice(i, i + 2), 16));
  return v.every((n) => n >= 0xf0);
}

function isBlack(color) {
  const m = /^#([0-9a-f]{3}|[0-9a-f]{6})$/i.exec(color || "");
  if (!m) return false;
  let h = m[1];
  if (h.length === 3) h = [...h].map((ch) => ch + ch).join("");
  return [0, 2, 4].every((i) => parseInt(h.slice(i, i + 2), 16) <= 0x30);
}

// Library element -> internal element (absolute coordinates, rotation baked into lines).
function fromLibrary(e) {
  const out = { type: e.type, x: e.x, y: e.y, stroke: strokeOf() };
  if (e.strokeStyle === "dashed" || e.strokeStyle === "dotted") out.style = e.strokeStyle;
  const colored = e.backgroundColor && e.backgroundColor !== "transparent" && e.fillStyle === "solid" && !isBlack(e.backgroundColor);
  out.bg = colored ? (isLight(e.backgroundColor) ? "light" : "dark") : "none";
  if (e.type === "text") {
    out.text = e.text;
    out.fontSize = e.fontSize || 16;
    out.width = e.width;
    out.height = e.height;
    return out;
  }
  if (e.type === "rectangle" || e.type === "ellipse" || e.type === "diamond") {
    out.width = e.width;
    out.height = e.height;
    if (e.angle) out.angle = e.angle;
    if (e.type === "rectangle" && e.roundness) out.round = true;
    return out;
  }
  if (e.type === "line" || e.type === "arrow" || e.type === "freedraw") {
    let pts = e.points.map((p) => [e.x + p[0], e.y + p[1]]);
    if (e.angle) {
      const cx = e.x + (e.width || 0) / 2;
      const cy = e.y + (e.height || 0) / 2;
      pts = pts.map((p) => rotatePoint(p[0], p[1], cx, cy, e.angle));
    }
    out.points = pts;
    if (e.type !== "freedraw" && e.roundness) out.round = true;
    return out;
  }
  return null;
}

function bounds(e) {
  if (e.points) {
    const xs = e.points.map((p) => p[0]);
    const ys = e.points.map((p) => p[1]);
    return [Math.min(...xs), Math.min(...ys), Math.max(...xs), Math.max(...ys)];
  }
  const x0 = e.x, y0 = e.y, x1 = e.x + e.width, y1 = e.y + e.height;
  if (e.angle) {
    const cx = (x0 + x1) / 2, cy = (y0 + y1) / 2;
    const c = [[x0, y0], [x1, y0], [x1, y1], [x0, y1]].map((p) => rotatePoint(p[0], p[1], cx, cy, e.angle));
    return [Math.min(...c.map((p) => p[0])), Math.min(...c.map((p) => p[1])), Math.max(...c.map((p) => p[0])), Math.max(...c.map((p) => p[1]))];
  }
  return [x0, y0, x1, y1];
}

function union(list) {
  const bs = list.map(bounds);
  return [Math.min(...bs.map((b) => b[0])), Math.min(...bs.map((b) => b[1])), Math.max(...bs.map((b) => b[2])), Math.max(...bs.map((b) => b[3]))];
}

function overlaps(a, b) {
  return a[0] < b[2] && b[0] < a[2] && a[1] < b[3] && b[1] < a[3];
}

function contains(outer, inner) {
  return inner[0] >= outer[0] - 0.5 && inner[1] >= outer[1] - 0.5 && inner[2] <= outer[2] + 0.5 && inner[3] <= outer[3] + 0.5;
}

function isClosed(e) {
  if (e.type === "rectangle" || e.type === "ellipse" || e.type === "diamond") return true;
  if (e.type === "line" && e.points.length > 2) {
    const a = e.points[0], b = e.points[e.points.length - 1];
    return Math.hypot(a[0] - b[0], a[1] - b[1]) < 1.5;
  }
  return false;
}

// Douglas-Peucker on a polyline.
function rdp(pts, tol) {
  if (pts.length < 3) return pts;
  const keep = new Array(pts.length).fill(false);
  keep[0] = keep[pts.length - 1] = true;
  const stack = [[0, pts.length - 1]];
  while (stack.length) {
    const [a, b] = stack.pop();
    let worst = -1, index = -1;
    const [ax, ay] = pts[a], [bx, by] = pts[b];
    const dx = bx - ax, dy = by - ay, len = Math.hypot(dx, dy);
    for (let i = a + 1; i < b; i++) {
      const d = len === 0
        ? Math.hypot(pts[i][0] - ax, pts[i][1] - ay)
        : Math.abs(dy * pts[i][0] - dx * pts[i][1] + bx * ay - by * ax) / len;
      if (d > worst) { worst = d; index = i; }
    }
    if (worst > tol) {
      keep[index] = true;
      stack.push([a, index], [index, b]);
    }
  }
  return pts.filter((_, i) => keep[i]);
}

function simplify(pts) {
  let tol = RDP_TOLERANCE;
  let out = rdp(pts, tol);
  while (out.length > MAX_POINTS) {
    tol *= 1.3;
    out = rdp(pts, tol);
  }
  return out;
}

// Internal elements -> picture elements (translated to 0,0, scaled so the larger side is SIZE).
function normalize(els, strokeOverride, unfill) {
  const [bx0, by0, bx1, by1] = union(els);
  const w = Math.max(bx1 - bx0, 1e-6), h = Math.max(by1 - by0, 1e-6);
  const s = SIZE / Math.max(w, h);
  const out = [];
  const drawn = [];
  for (const e of els) {
    const o = { type: e.type };
    const b = bounds(e);
    let fill = false;
    if (!unfill && e.bg !== "none" && isClosed(e)) {
      // A light fill only stood in for "hide what is behind": keep it when it partly covers something drawn before.
      fill = e.bg === "dark" || drawn.some((d) => overlaps(d, b) && !contains(b, d));
    }
    drawn.push(b);
    if (e.type === "text") {
      o.x = round1((e.x - bx0) * s);
      o.y = round1((e.y - by0) * s);
      o.text = e.text;
      o.fontSize = Math.max(8, Math.round(e.fontSize * s));
    } else if (e.points) {
      const pts = simplify(e.points.map((p) => [(p[0] - bx0) * s, (p[1] - by0) * s]));
      const ox = pts[0][0], oy = pts[0][1];
      o.x = round1(ox);
      o.y = round1(oy);
      o.points = pts.map((p) => [round1(p[0] - ox), round1(p[1] - oy)]);
    } else {
      o.x = round1((e.x - bx0) * s);
      o.y = round1((e.y - by0) * s);
      o.width = round1(e.width * s);
      o.height = round1(e.height * s);
    }
    if (e.round) o.round = true;
    if (fill) o.fill = true;
    o.strokeWidth = strokeOverride || e.stroke;
    if (e.style) o.strokeStyle = e.style;
    if (e.angle) o.angle = round1(e.angle * 100) / 100;
    out.push(o);
  }
  return { width: round1(w * s), height: round1(h * s), elements: out };
}

function fromCustom(list) {
  return list.map((c) => {
    const e = { type: c.type, x: c.x, y: c.y, stroke: c.strokeWidth || 2, bg: c.fill ? "dark" : "none" };
    if (c.strokeStyle) e.style = c.strokeStyle;
    if (c.round) e.round = true;
    if (c.angle) e.angle = c.angle;
    if (c.type === "text") {
      e.text = c.text;
      e.fontSize = c.fontSize || 16;
      e.width = c.width || c.text.length * e.fontSize * 0.55;
      e.height = c.height || e.fontSize * 1.25;
    } else if (c.points) {
      e.points = c.points.map((p) => [c.x + p[0], c.y + p[1]]);
    } else {
      e.width = c.width;
      e.height = c.height;
    }
    return e;
  });
}

function build(pick) {
  let els;
  if (pick.custom) {
    els = fromCustom(pick.elements);
  } else {
    const raw = loadItems(pick.source)[pick.item];
    if (!raw) throw new Error(`${pick.name}: no item ${pick.item} in ${pick.source}`);
    if (raw.some((e) => e.type === "image")) throw new Error(`${pick.name}: has an embedded image`);
    els = raw.filter((e) => !e.isDeleted).map(fromLibrary).filter(Boolean);
    if (pick.keep) els = els.filter((_, i) => pick.keep.includes(i));
    if (pick.drop) els = els.filter((_, i) => !pick.drop.includes(i));
    if (pick.notext) els = els.filter((e) => e.type !== "text");
    if (pick.outer && els.length > 1) {
      const whole = union(els);
      const inside = (b, o) => b[0] >= o[0] - 1 && b[1] >= o[1] - 1 && b[2] <= o[2] + 1 && b[3] <= o[3] + 1;
      const first = els.find((e) => (e.type === "ellipse" || e.type === "rectangle" || e.type === "diamond") && inside(whole, bounds(e)));
      if (first) els = els.filter((e) => e !== first);
    }
  }
  if (!els.length) throw new Error(`${pick.name}: nothing left`);
  if (els.length > MAX_ELEMENTS) throw new Error(`${pick.name}: ${els.length} elements`);
  const n = normalize(els, pick.stroke, pick.unfill);
  const picture = {
    name: pick.name,
    aliases: pick.aliases || [],
    nodes: pick.nodes || [],
    source: pick.library,
    width: n.width,
    height: n.height,
    elements: n.elements,
  };
  const size = JSON.stringify(picture).length;
  if (size > MAX_BYTES) throw new Error(`${pick.name}: ${size} bytes`);
  return picture;
}

const picks = JSON.parse(readFileSync(join(here, "picks.json"), "utf8"));
const pictures = picks.map(build).sort((a, b) => (a.name < b.name ? -1 : a.name > b.name ? 1 : 0));

// Names and aliases must be unique across the library.
const seen = new Map();
for (const p of pictures) {
  for (const w of [p.name, ...p.aliases]) {
    if (seen.has(w)) throw new Error(`"${w}" is used by both ${seen.get(w)} and ${p.name}`);
    seen.set(w, p.name);
  }
}
const nodeSeen = new Map();
for (const p of pictures) {
  for (const w of p.nodes) {
    if (nodeSeen.has(w)) throw new Error(`node "${w}" is used by both ${nodeSeen.get(w)} and ${p.name}`);
    nodeSeen.set(w, p.name);
  }
}

const lines = pictures.map((p) => {
  const head = JSON.stringify({ name: p.name, aliases: p.aliases, nodes: p.nodes, source: p.source, width: p.width, height: p.height });
  return `${head.slice(0, -1)},"elements":${JSON.stringify(p.elements)}}`;
});
writeFileSync(join(here, "pictures.json"), `{"version":1,"pictures":[\n${lines.join(",\n")}\n]}\n`);
console.log(`${pictures.length} pictures`);
