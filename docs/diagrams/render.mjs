// Draws every diagram in specs/ as a light and a dark SVG beside this file, in a hand-drawn look.
//   node docs/diagrams/render.mjs            all diagrams
//   node docs/diagrams/render.mjs how        only the ones whose name starts with this
//   node docs/diagrams/render.mjs --check    draws nothing; fails if a committed SVG differs from its spec
// A spec is plain data: zones, boxes, arrows and notes on a fixed canvas. Seeds come from ids, so the same spec
// always gives the same SVG and a diff shows only what changed. rough.js and the font come from the board's
// packages (mac/board, `npm ci` there first), so nothing third-party is copied here.
import fs from 'node:fs';
import path from 'node:path';

const here = path.dirname(decodeURIComponent(new URL(import.meta.url).pathname));
const board = path.join(here, '..', '..', 'mac', 'board', 'node_modules');
if (!fs.existsSync(board)) { console.error('diagrams: run `npm ci` in mac/board first (rough.js and the font come from there)'); process.exit(2); }
const rough = (await import(path.join(board, 'roughjs', 'bundled', 'rough.esm.js'))).default;
const font = fs.readFileSync(path.join(board, '@excalidraw', 'excalidraw', 'dist', 'prod', 'fonts', 'Excalifont',
  'Excalifont-Regular-a88b72a24fb54c9f94e3b5fdaa7481c9.woff2')).toString('base64');

const THEMES = {
  light: {
    text: '#1e1e1e', muted: '#495057', knock: '#ffffff',
    tones: {
      blue: ['#d0ebff', '#1971c2'], green: ['#d3f9d8', '#2f9e44'], yellow: ['#fff3bf', '#e67700'],
      red: ['#ffe3e3', '#e03131'], violet: ['#e5dbff', '#6741d9'], cyan: ['#c5f6fa', '#0c8599'],
      orange: ['#ffe8cc', '#e8590c'], pink: ['#ffdeeb', '#c2255c'], grey: ['#f1f3f5', '#495057'],
      ink: ['none', '#1e1e1e'],
    },
  },
  dark: {
    text: '#e6edf3', muted: '#b6bec8', knock: '#0d1117',
    tones: {
      blue: ['#13304d', '#74c0fc'], green: ['#163c22', '#69db7c'], yellow: ['#3d3208', '#ffd43b'],
      red: ['#4a1b1b', '#ff8787'], violet: ['#2b2350', '#b197fc'], cyan: ['#0d383d', '#66d9e8'],
      orange: ['#45260d', '#ffa94d'], pink: ['#44182c', '#f783ac'], grey: ['#21262d', '#adb5bd'],
      ink: ['none', '#e6edf3'],
    },
  },
};

const seedOf = (s) => { let h = 2166136261; for (const c of String(s)) { h ^= c.charCodeAt(0); h = Math.imul(h, 16777619); } return (h >>> 0) % 2 ** 31 || 1; };
const esc = (s) => String(s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
const textWidth = (s, size) => String(s).length * size * 0.56;

function draw(gen, drawable, { dash, opacity } = {}) {
  let out = '';
  for (const set of drawable.sets) {
    const d = gen.opsToPath(set, 1);
    const o = drawable.options;
    if (set.type === 'path') {
      out += `<path d="${d}" stroke="${o.stroke}" stroke-width="${o.strokeWidth}" fill="none" stroke-linecap="round"${dash ? ` stroke-dasharray="${dash}"` : ''}/>`;
    } else if (set.type === 'fillPath') {
      out += `<path d="${d}" fill="${o.fill}" stroke="none"${opacity ? ` fill-opacity="${opacity}"` : ''}/>`;
    } else if (set.type === 'fillSketch') {
      out += `<path d="${d}" stroke="${o.fill}" stroke-width="${o.fillWeight}" fill="none"${opacity ? ` stroke-opacity="${opacity}"` : ''}/>`;
    }
  }
  return out;
}

const roundRect = (x, y, w, h, r = 14) =>
  `M${x + r} ${y} H${x + w - r} Q${x + w} ${y} ${x + w} ${y + r} V${y + h - r} Q${x + w} ${y + h} ${x + w - r} ${y + h} H${x + r} Q${x} ${y + h} ${x} ${y + h - r} V${y + r} Q${x} ${y} ${x + r} ${y} Z`;

function text(x, y, s, { size = 17, color, anchor = 'middle', weight } = {}) {
  return `<text x="${x.toFixed(1)}" y="${y.toFixed(1)}" font-size="${size}" fill="${color}" text-anchor="${anchor}"${weight ? ` font-weight="${weight}"` : ''}>${esc(s)}</text>`;
}

// The point where the line from a box's centre towards (tx, ty) leaves the box, or a named side: l r t b, with an
// optional offset along it ("r+20", "b-40").
function anchor(box, side, tx, ty) {
  const cx = box.x + box.w / 2, cy = box.y + box.h / 2;
  if (side) {
    const m = /^([lrtb])([+-]\d+)?$/.exec(side);
    const off = m[2] ? Number(m[2]) : 0;
    if (m[1] === 'l') return [box.x, cy + off];
    if (m[1] === 'r') return [box.x + box.w, cy + off];
    if (m[1] === 't') return [cx + off, box.y];
    return [cx + off, box.y + box.h];
  }
  const dx = tx - cx, dy = ty - cy;
  const sx = Math.abs(dx) / (box.w / 2), sy = Math.abs(dy) / (box.h / 2);
  const s = Math.max(sx, sy) || 1;
  return [cx + dx / s, cy + dy / s];
}

function arrowHead(gen, tip, from, opts, seed) {
  const a = Math.atan2(tip[1] - from[1], tip[0] - from[0]);
  const len = 13, spread = 0.5;
  const p1 = [tip[0] - len * Math.cos(a - spread), tip[1] - len * Math.sin(a - spread)];
  const p2 = [tip[0] - len * Math.cos(a + spread), tip[1] - len * Math.sin(a + spread)];
  return draw(gen, gen.linearPath([p1, tip, p2], { ...opts, roughness: 0.5, seed }));
}

export function render(spec, themeName) {
  const T = THEMES[themeName];
  const gen = rough.generator();
  const [W, H] = spec.size;
  const tone = (name) => T.tones[name || 'grey'];
  const byId = Object.fromEntries((spec.boxes || []).map((b) => [b.id, b]));
  let zones = '', boxes = '', arrows = '', labels = '';

  for (const z of spec.zones || []) {
    const [fill, stroke] = tone(z.tone);
    const seed = seedOf(z.id || z.label);
    zones += draw(gen, gen.path(roundRect(z.x, z.y, z.w, z.h, 18), {
      seed, roughness: 0.9, stroke, strokeWidth: 1.3, fill: stroke, fillStyle: 'hachure', hachureGap: 11, fillWeight: 0.7, hachureAngle: -41,
    }), { dash: '7 7', opacity: 0.16 });
    zones += text(z.x + 16, z.y + 28, z.label, { size: 19, color: stroke, anchor: 'start' });
  }

  for (const b of spec.boxes || []) {
    const [fill, stroke] = tone(b.tone);
    const seed = seedOf(b.id);
    const o = { seed, roughness: b.roughness ?? 1, bowing: b.roughness ?? 1, preserveVertices: b.roughness !== undefined, stroke, strokeWidth: b.thin ? 1.2 : 1.7, fill, fillStyle: 'solid' };
    if (b.shape === 'db') {
      const ry = 11, x = b.x, y = b.y, w = b.w, h = b.h;
      boxes += draw(gen, gen.path(`M${x} ${y + ry} V${y + h - ry} A${w / 2} ${ry} 0 0 0 ${x + w} ${y + h - ry} V${y + ry}`, o));
      boxes += draw(gen, gen.ellipse(x + w / 2, y + ry, w, ry * 2, { ...o, seed: seed + 1 }));
    } else if (b.shape === 'note') {
      boxes += draw(gen, gen.rectangle(b.x, b.y, b.w, b.h, { ...o, roughness: 1.4 }));
    } else if (b.shape === 'pill') {
      boxes += draw(gen, gen.path(roundRect(b.x, b.y, b.w, b.h, b.h / 2), o));
    } else {
      boxes += draw(gen, gen.path(roundRect(b.x, b.y, b.w, b.h, 12), o));
    }
    const titleSize = b.titleSize || 22, lineSize = b.lineSize || 17;
    const lines = b.lines || [];
    const total = (b.title ? titleSize * 1.25 : 0) + lines.length * lineSize * 1.32;
    const top = b.shape === 'db' ? b.y + 10 : b.y;
    const left = b.align === 'left';
    const tx = left ? b.x + 16 : b.x + b.w / 2;
    let y = top + (b.y + b.h - top - total) / 2;
    if (b.title) { y += titleSize; boxes += text(tx, y, b.title, { size: titleSize, color: T.text, anchor: left ? 'start' : 'middle' }); y += titleSize * 0.25; }
    for (const l of lines) { y += lineSize * 1.32; boxes += text(tx, y - lineSize * 0.32, l, { size: lineSize, color: T.muted, anchor: left ? 'start' : 'middle' }); }
  }

  for (const z of spec.zones || []) if (z.id) byId[z.id] = z;

  for (const r of spec.rules || []) {
    const stroke = r.tone ? tone(r.tone)[1] : T.muted;
    arrows += draw(gen, gen.line(r.x1, r.y1, r.x2, r.y2, { seed: seedOf(`${r.x1},${r.y1},${r.x2},${r.y2}`), roughness: 0.8, stroke, strokeWidth: r.width || 1.4 }), { dash: r.dash ? '8 7' : null });
  }

  for (const a of spec.arrows || []) {
    const from = byId[a.from], to = byId[a.to];
    if (!from || !to) throw new Error(`arrow ${a.from} -> ${a.to}: no such box`);
    const via = a.via || [];
    const fc = [from.x + from.w / 2, from.y + from.h / 2], tc = [to.x + to.w / 2, to.y + to.h / 2];
    const p0 = anchor(from, a.fromSide, ...(via[0] || tc));
    const p1 = anchor(to, a.toSide, ...(via[via.length - 1] || fc));
    const pts = [p0, ...via, p1];
    const seed = seedOf(`${a.from}>${a.to}${a.label || ''}`);
    const stroke = a.tone ? tone(a.tone)[1] : T.tones.ink[1];
    const o = { seed, roughness: 0.9, bowing: 1.2, stroke, strokeWidth: 1.5 };
    arrows += draw(gen, pts.length === 2 ? gen.line(...p0, ...p1, o) : gen.linearPath(pts, o), { dash: a.dashed ? '8 7' : null });
    arrows += arrowHead(gen, p1, pts[pts.length - 2], o, seed + 2);
    if (a.both) arrows += arrowHead(gen, p0, pts[1], o, seed + 3);
    if (a.label) {
      const seg = a.labelAt ?? Math.floor((pts.length - 1) / 2);
      const [x0, y0] = pts[seg], [x1, y1] = pts[seg + 1];
      const [lx, ly] = a.labelPos || [(x0 + x1) / 2 + (a.dx || 0), (y0 + y1) / 2 + (a.dy || 0)];
      const ls = String(a.label).split('\n');
      const size = 16;
      const w = Math.max(...ls.map((s) => textWidth(s, size))) + 10, h = ls.length * size * 1.25 + 4;
      labels += `<rect x="${(lx - w / 2).toFixed(1)}" y="${(ly - h / 2).toFixed(1)}" width="${w.toFixed(1)}" height="${h.toFixed(1)}" rx="6" fill="${T.knock}" fill-opacity="0.92"/>`;
      ls.forEach((s, i) => { labels += text(lx, ly - h / 2 + 2 + size * (i + 1) * 1.25 - size * 0.25, s, { size, color: T.muted }); });
    }
  }

  for (const n of spec.notes || []) {
    const color = n.tone ? tone(n.tone)[1] : T.muted;
    String(n.text).split('\n').forEach((s, i) => { labels += text(n.x, n.y + i * (n.size || 17) * 1.3, s, { size: n.size || 17, color, anchor: n.anchor || 'start' }); });
  }

  // The drawing's own bounds, plus a margin, so no spec carries empty space at an edge.
  const pts = [];
  for (const r of [...(spec.zones || []), ...(spec.boxes || [])]) pts.push([r.x, r.y], [r.x + r.w, r.y + r.h]);
  for (const n of spec.notes || []) {
    const ls = String(n.text).split('\n'), size = n.size || 17, w = Math.max(...ls.map((l) => textWidth(l, size)));
    const x0 = n.anchor === 'middle' ? n.x - w / 2 : n.anchor === 'end' ? n.x - w : n.x;
    pts.push([x0, n.y - size], [x0 + w, n.y + (ls.length - 1) * size * 1.3 + size * 0.3]);
  }
  for (const r of spec.rules || []) pts.push([r.x1, r.y1], [r.x2, r.y2]);
  const m = 14;
  const minX = Math.max(0, Math.min(...pts.map((p) => p[0])) - m), minY = Math.max(0, Math.min(...pts.map((p) => p[1])) - m);
  const maxX = Math.min(W, Math.max(...pts.map((p) => p[0])) + m), maxY = Math.min(H, Math.max(...pts.map((p) => p[1])) + m);
  const vw = Math.round(maxX - minX), vh = Math.round(maxY - minY);
  return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="${Math.round(minX)} ${Math.round(minY)} ${vw} ${vh}" width="${vw}" height="${vh}" role="img" aria-label="${esc(spec.title)}">
<title>${esc(spec.title)}</title>
<style>@font-face{font-family:Excalifont;src:url(data:font/woff2;base64,${font}) format("woff2")}text{font-family:Excalifont,"Comic Sans MS","Segoe Print",cursive}</style>
<g>${zones}</g><g>${arrows}</g><g>${boxes}</g><g>${labels}</g>
</svg>
`;
}

if (process.argv[1] && path.resolve(process.argv[1]) === path.join(here, 'render.mjs')) {
  const args = process.argv.slice(2);
  const check = args.includes('--check');
  const want = args.filter((a) => a !== '--check');
  const dir = path.join(here, 'specs');
  const stale = [];
  for (const f of fs.readdirSync(dir).filter((f) => f.endsWith('.mjs')).sort()) {
    const name = f.replace(/\.mjs$/, '');
    if (want.length && !want.some((w) => name.startsWith(w))) continue;
    const spec = (await import(path.join(dir, f))).default;
    for (const theme of ['light', 'dark']) {
      const file = path.join(here, `${name}.${theme}.svg`);
      const svg = render(spec, theme);
      if (check) { if (!fs.existsSync(file) || fs.readFileSync(file, 'utf8') !== svg) stale.push(path.basename(file)); }
      else fs.writeFileSync(file, svg);
    }
    if (!check) console.log('drew', name);
  }
  if (check && stale.length) {
    console.error(`diagrams: out of date: ${stale.join(', ')}. Run: node docs/diagrams/render.mjs`);
    process.exit(1);
  }
}
