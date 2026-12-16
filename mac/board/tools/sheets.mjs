// Contact sheets of a built question's pictures: every placed figure drawn at every stage (each step of a run, each reveal
// group), side by side and labelled, so a writer can look at every step at once.
//
//   node mac/board/tools/sheets.mjs <built q/<id>.json> <out dir> [figure id]
//
// Writes <id>--<figure>.html for each drawn figure, and a .png beside it when Playwright can be loaded.

import { mkdirSync, readFileSync, writeFileSync } from "node:fs";
import { createRequire } from "node:module";
import path from "node:path";

const [file, out, only] = process.argv.slice(2);
if (!file || !out) {
  console.error("usage: node mac/board/tools/sheets.mjs <built q/<id>.json> <out dir> [figure id]");
  process.exit(2);
}
const q = JSON.parse(readFileSync(file, "utf8"));
mkdirSync(out, { recursive: true });

/** One page: the figure's SVG once in a template, and a script that clones it for each stage and shows only that stage. */
function page(f) {
  return `<!DOCTYPE html><html><head><meta charset="utf-8"><title>${q.id} ${f.id}</title></head>
<body style="margin:0;background:#fff;font:14px sans-serif">
<div id="sheet" style="display:flex;flex-wrap:wrap;gap:6px;padding:6px;width:1580px"></div>
<template id="svg">${f.svg}</template>
<script>
  const holder = document.createElement("div");
  holder.innerHTML = document.getElementById("svg").innerHTML;
  const svg = holder.querySelector("svg");
  const ids = (svg.getAttribute("data-stages") || "").split(/\\s+/).filter(Boolean);
  const n = ids.length || 1;
  for (let s = 0; s < n; s += 1) {
    const box = document.createElement("div");
    box.style.cssText = "border:1px solid #ccc;padding:2px";
    const label = document.createElement("div");
    label.style.font = "bold 13px sans-serif";
    label.textContent = ${JSON.stringify(f.id)} + (n > 1 ? " · " + (s === 0 && ids[0] === "step-0" ? "Start" : /^step-\d+$/.test(ids[s] || "") ? "Step " + ids[s].slice(5) : ids[s] || "stage " + s) : "");
    box.appendChild(label);
    const copy = svg.cloneNode(true);
    const vb = (copy.getAttribute("viewBox") || "0 0 500 300").split(/[ ,]+/).map(Number);
    const w = Math.min(vb[2], n > 6 ? 380 : 520);
    copy.setAttribute("width", w);
    copy.setAttribute("height", (w * vb[3]) / vb[2]);
    copy.querySelectorAll("g[data-in],g[data-out]").forEach((g) => {
      const a = g.hasAttribute("data-in") ? +g.getAttribute("data-in") : 0;
      const z = g.hasAttribute("data-out") ? +g.getAttribute("data-out") : Infinity;
      g.style.opacity = a <= s && s < z ? 1 : 0;
    });
    box.appendChild(copy);
    document.getElementById("sheet").appendChild(box);
  }
</script></body></html>`;
}

let chromium = null;
try {
  chromium = createRequire(path.join(process.cwd(), "x.js"))("playwright").chromium;
} catch {
  try {
    chromium = (await import("playwright")).chromium;
  } catch {
    chromium = null;
  }
}
const browser = chromium ? await chromium.launch() : null;
for (const f of [...(q.figures ?? []), ...(q.placedFigures ?? [])]) {
  if (f.kind !== "drawn" || (only && f.id !== only)) continue;
  const base = path.join(out, `${q.id}--${f.id}`);
  const html = page(f);
  writeFileSync(`${base}.html`, html);
  if (browser) {
    const tab = await browser.newPage({ viewport: { width: 1600, height: 1000 } });
    await tab.setContent(html);
    await (await tab.$("#sheet")).screenshot({ path: `${base}.png` });
    await tab.close();
  }
  console.log(`${base}.${browser ? "png" : "html"}  ${f.steps ?? 1} stage${(f.steps ?? 1) === 1 ? "" : "s"}`);
}
await browser?.close();
