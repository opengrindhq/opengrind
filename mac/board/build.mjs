// Bundles the whiteboard into shared/web/board, the one copy both apps load (jobs/local/local.sh sync writes the Mac's copy in Sources/OpenGrindApp/Resources/Board):
//   index.html                 the page the app loads from file://
//   board.js                   everything else, one classic (non-module) script
//   board.css                  Excalidraw's stylesheet, then the app's (src/opengrind.css)
//   fonts/                     the drawing fonts, served from the page's folder (no CDN)
//   THIRD_PARTY_LICENSES.txt   licence texts of every package in board.js, the fonts' and the pictures'
//
// and the reading page's drawer into jobs/verify/sketch.mjs: page/serve.mjs with the engine, rough.js and the sketch font's
// outlines (page/glyphs.json) in one Node module, its notices at its head, so building pages needs Node alone.
//
//   node build.mjs              build (minified)
//   node build.mjs --dev        unminified with an inline source map, for the Web Inspector
//   node build.mjs --check      build to a temporary directory and fail if the committed output differs,
//                               or if src/engine/layout/metrics.json differs from what tools/metrics.mjs makes
//   node build.mjs --out DIR    build into DIR instead, for a scratch build; nothing committed is written
//   node build.mjs --sizes      also print the minified bytes of each engine module, by package
//
// The format files the engine imports from formats/ are bundled with their prose taken out
// (src/engine/formats.js says how).
//
// Run through ./build.sh, which installs the pinned dependencies first. What is left out of
// Excalidraw and why is in docs/mac/modules/board.md § Trimmed.

import * as esbuild from "esbuild";
import { existsSync } from "node:fs";
import { copyFile, cp, mkdir, mkdtemp, readFile, readdir, rm, writeFile } from "node:fs/promises";
import { tmpdir } from "node:os";
import path from "node:path";
import { fileURLToPath } from "node:url";
import { gzipSync } from "node:zlib";

import { FONT_NOTICES, MIT } from "./fonts.mjs";
import { strip } from "./src/engine/formats.js";
import { glyphsProblem } from "./tools/glyphs.mjs";
import { metricsProblem } from "./tools/metrics.mjs";

const here = path.dirname(fileURLToPath(import.meta.url));
const committedDir = path.resolve(here, "../../shared/web/board");
const pictureLibrary = path.join(here, "pictures/pictures.json");
const pictureNotice = path.join(here, "pictures/NOTICE.txt");
const excalidrawDist = path.join(here, "node_modules/@excalidraw/excalidraw/dist/prod");
const committedSketch = path.resolve(here, "../../jobs/verify/sketch.mjs");

/**
 * Font families shipped. Left out: Xiaolai (12 MB of Chinese, Japanese and Korean glyphs, a
 * fallback inside Excalifont; such text falls back to a system font) and Assistant (Excalidraw's
 * UI font; the board's UI uses the system font instead, docs/mac/ui.md).
 */
const FONT_FAMILIES = ["Excalifont", "Nunito", "ComicShanns", "Lilita", "Virgil", "Cascadia", "Liberation"];

/**
 * Font families of the board's own, kept in fonts/ here: Kalam, the notes column's hand (opengrind.css), regular and
 * bold, latin only, from the npm package @fontsource/kalam.
 */
const OWN_FONT_FAMILIES = ["Kalam"];

/**
 * MIT packages published without their LICENSE file: the copyright line from their
 * repository's LICENSE, under the MIT text. A new package without one fails the build.
 */
const COPYRIGHT_WITHOUT_LICENSE_FILE = {
  "@excalidraw/excalidraw": "Copyright (c) 2020 Excalidraw",
  "@radix-ui/": "Copyright (c) 2022 WorkOS",
  "react-remove-scroll-bar": "Copyright (c) 2017 Anton Korzunov",
};

const argv = process.argv.slice(2);
const args = new Set(argv);
const dev = args.has("--dev");
const check = args.has("--check");
const sizes = args.has("--sizes");
const outIndex = argv.indexOf("--out");
const outDir = outIndex >= 0 ? argv[outIndex + 1] : null;
if (outIndex >= 0 && (!outDir || outDir.startsWith("--"))) throw new Error("--out needs a directory");
if (dev && check) throw new Error("--dev and --check can't be combined: the committed bundle is the minified one");
if (outDir && check) throw new Error("--out and --check can't be combined: --check builds to a temporary directory of its own");
for (const arg of argv) {
  if (arg.startsWith("--") && !["--dev", "--check", "--sizes", "--out"].includes(arg)) throw new Error(`unknown argument ${arg}`);
}

/** The repository's formats/ folder: the format files the engine imports. */
const formatsDir = path.resolve(here, "../../formats");

/** board.js may not pass this; test/bundle.test.mjs holds the same number and says why. */
const BOARD_CAP = 2_140_000;

/**
 * What the board never uses, replaced by modules that throw if reached:
 * - the 54 other languages' strings (the page is English);
 * - font subsetting, a 1.7 MB WebAssembly module used only to embed fonts in an SVG export;
 * - Mermaid's text-to-diagram, behind the hidden extra tools menu.
 * Each would otherwise be inlined: a classic script can't load chunks on demand.
 */
const STUBS = [
  {
    filter: /^\.\/locales\//,
    keep: (path) => path.startsWith("./locales/en-"),
    contents: "export default {};",
  },
  {
    filter: /^\.\/subset-(?:worker|shared)\.chunk\.js$/,
    contents:
      'const unavailable = () => { throw new Error("font subsetting is not bundled (SVG export only)"); };\n' +
      "export const Commands = {}; export const WorkerUrl = undefined;\n" +
      "export const subsetToBase64 = unavailable; export const subsetToBinary = unavailable; export const toBase64 = unavailable;",
  },
  {
    filter: /^@excalidraw\/mermaid-to-excalidraw$/,
    contents:
      'export const parseMermaidToExcalidraw = () => { throw new Error("text-to-diagram is not bundled"); };',
  },
];

/**
 * Excalidraw switches to its phone layout (tool bar at the bottom, where the room's dock floats)
 * below 730 px wide, or below 1000 px wide and 500 px tall: every stacked half of the panel.
 * Its breakpoint isn't a prop, so the build turns it off; the app keeps the board wide enough
 * for the desktop tool bar (docs/mac/modules/board.md § Minimum sizes). The build fails if
 * Excalidraw's code no longer has this shape, rather than shipping the phone layout silently.
 */
const PATCHES = [
  {
    file: /@excalidraw\/excalidraw\/dist\/prod\/index\.js$/,
    from: /C\(this,"isMobileBreakpoint",\(([a-z]),([a-z])\)=>\1<\w+\|\|\2<\w+&&\1<\w+\)/,
    to: 'C(this,"isMobileBreakpoint",()=>!1)',
  },
  // Excalidraw copies each element's cached picture with smoothing off, from wherever the view puts it. A word half a screen
  // pixel off (an odd width centred, or any zoom) is copied with columns doubled and dropped, jagged until the view moves.
  // A settled word is copied at a whole screen pixel instead: an exact copy at any zoom, scroll or pixel density.
  {
    file: /@excalidraw\/excalidraw\/dist\/prod\/chunk-\w+\.js$/,
    from: /(\w+)\.drawImage\((\w+)\.canvas,(\(\w+\+\w+\.scrollX\)\*window\.devicePixelRatio-\w+\*\2\.scale\/\2\.scale),(\(\w+\+\w+\.scrollY\)\*window\.devicePixelRatio-\w+\*\2\.scale\/\2\.scale),\2\.canvas\.width\/\2\.scale,\2\.canvas\.height\/\2\.scale\)/,
    to:
      "((X,Y)=>{if($2.element.type===\"text\"&&!$1.imageSmoothingEnabled){const k=$1.getTransform();" +
      "if(!k.b&&!k.c){X=(Math.round(k.a*X+k.e)-k.e)/k.a;Y=(Math.round(k.d*Y+k.f)-k.f)/k.d}}" +
      "$1.drawImage($2.canvas,X,Y,$2.canvas.width/$2.scale,$2.canvas.height/$2.scale)})($3,$4)",
  },
];

/** A format file from formats/ goes into the bundle with its prose taken out. */
const formats = {
  name: "opengrind-formats",
  setup(build) {
    build.onLoad({ filter: /\.json$/ }, async (args) => {
      if (path.dirname(args.path) !== formatsDir) return undefined;
      const data = JSON.parse(await readFile(args.path, "utf8"));
      return { contents: JSON.stringify(strip(path.basename(args.path), data)), loader: "json" };
    });
  },
};

const trim = {
  name: "opengrind-trim",
  setup(build) {
    for (const [index, stub] of STUBS.entries()) {
      build.onResolve({ filter: stub.filter }, (args) => {
        if (stub.filter.source.startsWith("^\\.") && !args.importer.includes("@excalidraw/excalidraw")) return undefined;
        if (stub.keep?.(args.path)) return undefined;
        return { path: String(index), namespace: "opengrind-stub" };
      });
    }
    build.onLoad({ filter: /.*/, namespace: "opengrind-stub" }, (args) => ({ contents: STUBS[Number(args.path)].contents, loader: "js" }));
    // A patch's file pattern may name several files: it applies once in all of them, or the build fails.
    const applied = new Map();
    build.onStart(() => applied.clear());
    for (const patch of PATCHES) {
      build.onLoad({ filter: patch.file }, async (args) => {
        const source = await readFile(args.path, "utf8");
        const matches = source.match(new RegExp(patch.from.source, "g")) ?? [];
        if (matches.length === 0) return undefined;
        applied.set(patch, (applied.get(patch) ?? 0) + matches.length);
        return { contents: source.replace(patch.from, patch.to), loader: "js" };
      });
    }
    build.onEnd(() => {
      for (const patch of PATCHES) {
        const n = applied.get(patch) ?? 0;
        if (n !== 1) throw new Error(`expected one match for ${patch.from}, found ${n}; Excalidraw changed, re-check the patch`);
      }
    });
  },
};

/** Builds into `outDir` and returns the esbuild metafile. */
async function build(outDir) {
  await mkdir(outDir, { recursive: true });
  const result = await esbuild.build({
    absWorkingDir: here,
    entryPoints: ["src/main.jsx"],
    outfile: path.join(outDir, "board.js"),
    bundle: true,
    // A classic script, not an ES module: module scripts from file:// are subject to CORS
    // with an opaque origin, which WebKit and Chromium handle differently.
    format: "iife",
    target: ["safari18"],
    jsx: "automatic",
    // React's and Excalidraw's production builds.
    conditions: ["production"],
    define: { "process.env.NODE_ENV": '"production"', "import.meta.env": "{}" },
    minify: !dev,
    sourcemap: dev ? "inline" : false,
    // Licence texts go to THIRD_PARTY_LICENSES.txt instead, complete rather than as fragments.
    legalComments: "none",
    metafile: true,
    logLevel: "warning",
    plugins: [trim, formats],
  });
  await copyFile(path.join(here, "src/index.html"), path.join(outDir, "index.html"));
  await writeFile(path.join(outDir, "board.css"), await stylesheet());
  await rm(path.join(outDir, "fonts"), { recursive: true, force: true });
  for (const family of FONT_FAMILIES) {
    await cp(path.join(excalidrawDist, "fonts", family), path.join(outDir, "fonts", family), { recursive: true });
  }
  for (const family of OWN_FONT_FAMILIES) {
    await cp(path.join(here, "fonts", family), path.join(outDir, "fonts", family), { recursive: true });
  }
  await writeFile(path.join(outDir, "THIRD_PARTY_LICENSES.txt"), await licenses(result.metafile));
  return result.metafile;
}

/** The reading page's drawer as one Node module at `file`, its licence notices at its head. */
async function buildSketch(file) {
  const result = await esbuild.build({
    absWorkingDir: here,
    entryPoints: ["page/serve.mjs"],
    bundle: true,
    write: false,
    platform: "node",
    format: "esm",
    target: ["node22"],
    minify: true,
    legalComments: "none",
    metafile: true,
    logLevel: "warning",
    plugins: [formats],
  });
  const notices = (await licenses(result.metafile, "page/serve.mjs, bundled into jobs/verify/sketch.mjs")).replaceAll("*/", "* /");
  const head = "// The reading page's drawer: mac/board/page/serve.mjs bundled by mac/board/build.mjs. Made, not written; do not edit.\n";
  await mkdir(path.dirname(file), { recursive: true });
  await writeFile(file, `${head}/*\n${notices}*/\n${result.outputFiles[0].text}`);
}

/** Excalidraw's stylesheet without its UI font's @font-face rules, then the app's. */
async function stylesheet() {
  const excalidraw = await readFile(path.join(excalidrawDist, "index.css"), "utf8");
  const withoutAssistant = excalidraw.replace(/@font-face\{font-family:Assistant;[^}]*\}/g, "");
  if (withoutAssistant.includes("fonts/Assistant")) throw new Error("index.css still references the Assistant font");
  const opengrind = await readFile(path.join(here, "src/opengrind.css"), "utf8");
  return `${withoutAssistant.trim()}\n${opengrind}`;
}

/** Licence notices for every npm package with at least one file in the bundle, then the fonts. */
async function licenses(metafile, what = "board.js") {
  const roots = new Set();
  for (const input of Object.keys(metafile.inputs)) {
    const match = input.match(/^(.*node_modules\/(?:@[^/]+\/)?[^/]+)\//);
    if (match) roots.add(match[1]);
  }
  const sections = [];
  for (const root of [...roots].sort()) {
    const dir = path.join(here, root);
    const pkg = JSON.parse(await readFile(path.join(dir, "package.json"), "utf8"));
    const licenseFile = (await readdir(dir)).find((name) => /^licen[cs]e/i.test(name));
    let text;
    if (licenseFile) {
      // Some packages ship theirs with Windows line ends; the repository keeps text with plain ones.
      text = (await readFile(path.join(dir, licenseFile), "utf8")).replace(/\r\n/g, "\n").trim();
    } else {
      const holder = Object.entries(COPYRIGHT_WITHOUT_LICENSE_FILE).find(([prefix]) => pkg.name.startsWith(prefix))?.[1];
      if (!holder || pkg.license !== "MIT") throw new Error(`${pkg.name} has no LICENSE file; add its notice by hand before shipping`);
      text = `MIT License\n\n${holder}\n\n${MIT}`;
    }
    sections.push(`${pkg.name}@${pkg.version} (${pkg.license})\n${"-".repeat(60)}\n${text}\n`);
  }
  return (
    `Third-party software bundled into ${what}, and the fonts${what === "board.js" ? " in fonts/" : ", whose outlines it draws"}.\n` +
    "Generated by board/build.mjs from the packages in the bundle; do not edit.\n\n" +
    sections.join("\n") +
    "\n" +
    FONT_NOTICES +
    (existsSync(pictureNotice) ? `\n${"=".repeat(60)}\nThe pictures (pictures/pictures.json)\n${"=".repeat(60)}\n${(await readFile(pictureNotice, "utf8")).trim()}\n` : "")
  );
}

async function files(dir, prefix = "") {
  const out = [];
  for (const entry of await readdir(dir, { withFileTypes: true })) {
    const name = path.join(prefix, entry.name);
    if (entry.isDirectory()) out.push(...(await files(path.join(dir, entry.name), name)));
    else out.push(name);
  }
  return out.sort();
}

function sizeReport(dir, names) {
  return Promise.all(
    names.map(async (name) => {
      const data = await readFile(path.join(dir, name));
      return `  ${name.padEnd(26)} ${(data.length / 1024).toFixed(1).padStart(7)} KB  (${(gzipSync(data).length / 1024).toFixed(1)} KB gzipped)`;
    }),
  );
}

/** Which package owns each engine module, and the minified bytes it may spend (plan for the board engine). */
const PACKAGES = [
  ["scaffold: formats, metrics, measure, frame, index", 45, /^(?:\.\.\/\.\.\/formats\/|src\/engine\/formats\.js$|src\/engine\/layout\/(?:metrics|style)\.json$|src\/engine\/layout\/(?:measure|frame|index)\.js$)/],
  ["P3 engine core", 70, /^src\/engine\/(?:state|resolve|builder|aliases|values|types|shapes|derive|address|marks|reveal|made|limits|report|board)\.js$/],
  ["P4 layout: check, marks, lanes, scene, row, grid, card, shown", 50, /^src\/engine\/layout\/(?:check|marks|lanes|scene|row|grid|card|shown)\.js$/],
  ["P5 layout: tree, chart, sequence, picture, sketch", 45, /^src\/engine\/layout\/(?:tree|chart|sequence|picture|sketch)\.js$/],
  ["P7 layout: network", 68, /^src\/engine\/layout\/(?:network|layered|states|classes|tables|ring|dial|question|free)\.js$/],
  ["P8 layout: the system look", 40, /^src\/engine\/layout\/system\.js$/],
  ["P6 page runtime and ink", 25, /^src\/engine\/(?:host|ink|protocol|animate)\.js$/],
  ["runs: replay, run view, run line, stepping", 25, /^src\/engine\/(?:run|runview|runline|stepping)\.js$/],
];

/**
 * The minified bytes of every engine module, bundled on its own: every module under src/engine
 * re-exported from one entry, so a module counts whether or not the page imports it yet. The
 * format files count as far as some module imports them.
 */
async function engineSizes() {
  const modules = (await files(path.join(here, "src/engine")))
    .filter((name) => name.endsWith(".js") && name !== "formats.js")
    .map((name) => `./src/engine/${name}`);
  const entry = modules.map((file, i) => `export * as m${i} from ${JSON.stringify(file)};`).join("\n");
  const result = await esbuild.build({
    absWorkingDir: here,
    stdin: { contents: entry, resolveDir: here, sourcefile: "engine-entry.js", loader: "js" },
    bundle: true,
    write: false,
    format: "esm",
    target: ["safari18"],
    minify: true,
    legalComments: "none",
    metafile: true,
    logLevel: "warning",
    plugins: [formats],
  });
  const inputs = Object.values(result.metafile.outputs)[0].inputs;
  const rows = Object.entries(inputs)
    .filter(([file]) => file !== "engine-entry.js")
    .map(([file, info]) => [file, info.bytesInOutput])
    .sort((a, b) => a[0].localeCompare(b[0]));
  return { rows, total: result.outputFiles[0].contents.length };
}

function printEngineSizes({ rows, total }, boardBytes) {
  console.log("Engine modules (minified bytes, bundled on their own):");
  const counted = new Set();
  for (const [name, budget, pattern] of PACKAGES) {
    const mine = rows.filter(([file]) => pattern.test(file));
    mine.forEach(([file]) => counted.add(file));
    const bytes = mine.reduce((sum, [, n]) => sum + n, 0);
    console.log(`  ${name.padEnd(52)} ${(bytes / 1024).toFixed(1).padStart(6)} KB of ${budget} KB${bytes > budget * 1024 ? "  OVER BUDGET" : ""}`);
    for (const [file, n] of mine) console.log(`      ${file.padEnd(48)} ${String(n).padStart(8)}`);
  }
  for (const [file, n] of rows.filter(([file]) => !counted.has(file))) console.log(`  (no package) ${file.padEnd(40)} ${String(n).padStart(8)}`);
  console.log(`  ${"all engine modules".padEnd(52)} ${(total / 1024).toFixed(1).padStart(6)} KB`);
  if (boardBytes !== undefined) {
    const sum = boardBytes + total;
    console.log(`board.js ${boardBytes} bytes; with every engine module about ${sum}; cap ${BOARD_CAP}${sum > BOARD_CAP ? "  OVER THE CAP" : ""}`);
  }
}

if (outDir) {
  const target = path.resolve(process.cwd(), outDir);
  if (target === committedDir || target.startsWith(`${committedDir}${path.sep}`)) throw new Error(`--out must not be the committed bundle's folder (${committedDir})`);
  await build(target);
  const boardBytes = (await readFile(path.join(target, "board.js"))).length;
  console.log(`Built ${target}${dev ? " (dev, unminified)" : ""}: board.js ${boardBytes} bytes (cap ${BOARD_CAP})`);
  if (sizes) printEngineSizes(await engineSizes(), boardBytes);
  if (!dev && boardBytes > BOARD_CAP) {
    console.error(`board.js is over the cap of ${BOARD_CAP} bytes`);
    process.exitCode = 1;
  }
} else if (sizes && !check && args.size === 1) {
  printEngineSizes(await engineSizes());
} else if (check) {
  const scratch = await mkdtemp(path.join(tmpdir(), "opengrind-board-"));
  try {
    await build(scratch);
    const built = (await files(scratch)).filter((name) => name !== "sketch.mjs");
    const committed = existsSync(committedDir) ? await files(committedDir) : [];
    const stale = [];
    for (const name of built) {
      const file = path.join(committedDir, name);
      if (!existsSync(file) || !(await readFile(file)).equals(await readFile(path.join(scratch, name)))) stale.push(name);
    }
    const extra = committed.filter((name) => !built.includes(name));
    const metrics = await metricsProblem();
    const glyphs = await glyphsProblem();
    await buildSketch(path.join(scratch, "sketch.mjs"));
    if (!existsSync(committedSketch) || !(await readFile(committedSketch)).equals(await readFile(path.join(scratch, "sketch.mjs")))) stale.push("jobs/verify/sketch.mjs");
    if (stale.length || extra.length || metrics || glyphs) {
      if (stale.length) console.error(`Out of date: ${stale.join(", ")}. Run board/build.sh and commit the result.`);
      if (extra.length) console.error(`Unexpected files in ${committedDir}: ${extra.join(", ")}`);
      if (metrics) console.error(metrics);
      if (glyphs) console.error(glyphs);
      process.exitCode = 1;
    } else {
      console.log("Board bundle, the page's drawer, metrics.json and glyphs.json are up to date.");
    }
    if (sizes) printEngineSizes(await engineSizes(), (await readFile(path.join(scratch, "board.js"))).length);
  } finally {
    await rm(scratch, { recursive: true, force: true });
  }
} else {
  const metafile = await build(committedDir);
  await buildSketch(committedSketch);
  console.log(`Built ${path.relative(process.cwd(), committedDir) || "."}${dev ? " (dev, unminified)" : ""}:`);
  console.log((await sizeReport(committedDir, ["index.html", "board.js", "board.css", "THIRD_PARTY_LICENSES.txt"])).join("\n"));
  const fontFiles = (await files(path.join(committedDir, "fonts"))).map((name) => path.join("fonts", name));
  let fontBytes = 0;
  for (const name of fontFiles) fontBytes += (await readFile(path.join(committedDir, name))).length;
  console.log(`  ${`fonts/ (${fontFiles.length} files)`.padEnd(26)} ${(fontBytes / 1024).toFixed(1).padStart(7)} KB`);
  const packages = new Map();
  for (const [file, info] of Object.entries(metafile.outputs[Object.keys(metafile.outputs)[0]].inputs)) {
    const name = file.match(/node_modules\/((?:@[^/]+\/)?[^/]+)\//)?.[1] ?? (file.startsWith("opengrind-stub") ? "(stubs)" : "(board/src)");
    packages.set(name, (packages.get(name) ?? 0) + info.bytesInOutput);
  }
  console.log("Largest contributors (minified bytes):");
  for (const [name, bytes] of [...packages].sort((a, b) => b[1] - a[1]).slice(0, 10)) {
    console.log(`  ${name.padEnd(32)} ${(bytes / 1024).toFixed(1).padStart(7)} KB`);
  }
  if (sizes) printEngineSizes(await engineSizes(), (await readFile(path.join(committedDir, "board.js"))).length);
}
