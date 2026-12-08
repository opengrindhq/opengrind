// The board page as the app hosts it, in a headless browser: the bundle on disk (Resources/Board, never rebuilt here), the
// app's starting config, and the one entry the app's web view calls, window.opengrind.board.call. Used by the board replay
// (board-replay.mjs) and, with --serve, by `opengrind simulate`, which sends the page every call the app would.
//
//   node test/tools/board-page.mjs --serve [--bundle DIR] [--size 900x640] [--browser PATH]
//
// --serve reads one request a line on stdin (formats/board.schema.json request) and writes the page's response as one line on
// stdout, in order. Nothing else is written to stdout. It ends when stdin closes.
//
// The browser is Chrome (or Chrome for Testing) driven over its DevTools protocol with Node's own WebSocket, so nothing is
// installed. --browser, or OPENGRIND_BROWSER, names the binary; else the usual places are tried. The bundle is served from a
// local port, since its page allows scripts and fonts from its own origin only.

import { spawn } from "node:child_process";
import { existsSync, mkdtempSync, readFileSync, readdirSync, rmSync, writeFileSync } from "node:fs";
import { createServer } from "node:http";
import { homedir, tmpdir } from "node:os";
import path from "node:path";
import { createInterface } from "node:readline";
import { fileURLToPath } from "node:url";

const here = path.dirname(fileURLToPath(import.meta.url));
/** The bundle the app ships: what the replay plays on unless told otherwise. */
export const DEFAULT_BUNDLE = path.resolve(here, "../../../../shared/web/board");
/** The board's size in the app: the pane the engine's views were measured at (docs/mac/modules/board.md). */
export const DEFAULT_SIZE = { width: 900, height: 640 };
/** Room the app keeps for its floating dock over the board's bottom edge (PanelArrangement.dockInset). */
const DOCK_INSET = 84;

/** "900x640" as {width, height}. */
export function parseSize(text) {
  const m = /^(\d+)x(\d+)$/.exec(String(text ?? ""));
  if (!m) throw new Error(`a size is WIDTHxHEIGHT, e.g. 900x640, not ${text}`);
  return { width: Number(m[1]), height: Number(m[2]) };
}

/** A browser binary: the one named, else Google Chrome, else Chrome for Testing from a local cache. */
export function findBrowser(named = process.env.OPENGRIND_BROWSER) {
  if (named) {
    if (!existsSync(named)) throw new Error(`no browser at ${named}`);
    return named;
  }
  const candidates = ["/Applications/Google Chrome.app/Contents/MacOS/Google Chrome", "/usr/bin/google-chrome", "/usr/bin/chromium"];
  const cache = path.join(homedir(), "Library/Caches/ms-playwright");
  if (existsSync(cache)) {
    for (const dir of readdirSync(cache).filter((d) => d.startsWith("chromium-")).sort().reverse()) {
      for (const arch of ["chrome-mac-arm64", "chrome-mac", "chrome-mac-x64"]) {
        candidates.push(path.join(cache, dir, arch, "Google Chrome for Testing.app/Contents/MacOS/Google Chrome for Testing"));
        candidates.push(path.join(cache, dir, arch, "Chromium.app/Contents/MacOS/Chromium"));
      }
    }
  }
  const found = candidates.find((c) => existsSync(c));
  if (!found) throw new Error("no Chrome found; pass --browser PATH or set OPENGRIND_BROWSER");
  return found;
}

const TYPES = { ".html": "text/html", ".js": "text/javascript", ".css": "text/css", ".woff2": "font/woff2", ".ttf": "font/ttf", ".json": "application/json", ".txt": "text/plain" };

/** Serves `dir` on a free local port; resolves to {url, close}. */
function serve(dir) {
  const server = createServer((req, res) => {
    const name = decodeURIComponent(new URL(req.url, "http://x").pathname).replace(/^\/+/, "") || "index.html";
    const file = path.resolve(dir, name);
    if (!file.startsWith(path.resolve(dir)) || !existsSync(file)) {
      res.writeHead(404).end();
      return;
    }
    res.writeHead(200, { "content-type": TYPES[path.extname(file)] ?? "application/octet-stream" });
    res.end(readFileSync(file));
  });
  return new Promise((resolve) => {
    server.listen(0, "127.0.0.1", () => resolve({ url: `http://127.0.0.1:${server.address().port}/`, close: () => server.close() }));
  });
}

/** A DevTools protocol connection: send(method, params) resolves to the result. */
async function connect(wsURL) {
  const ws = new WebSocket(wsURL);
  await new Promise((resolve, reject) => {
    ws.onopen = resolve;
    ws.onerror = () => reject(new Error(`could not reach the browser at ${wsURL}`));
  });
  let next = 0;
  const waiting = new Map();
  ws.onmessage = (event) => {
    const message = JSON.parse(event.data);
    const pending = message.id !== undefined && waiting.get(message.id);
    if (!pending) return;
    waiting.delete(message.id);
    if (message.error) pending.reject(new Error(`${message.error.message}`));
    else pending.resolve(message.result);
  };
  return {
    send(method, params = {}) {
      next += 1;
      const id = next;
      ws.send(JSON.stringify({ id, method, params }));
      return new Promise((resolve, reject) => waiting.set(id, { resolve, reject }));
    },
    close: () => ws.close(),
  };
}

const sleep = (ms) => new Promise((resolve) => setTimeout(resolve, ms));

/** Resolves in the page after two frames have been painted. */
const FRAMES = "new Promise((resolve) => requestAnimationFrame(() => requestAnimationFrame(() => resolve(true))))";
/** How far into the laser its picture is taken, in ms: past its travel, mid-loop (src/laser.js). */
const LASER_AT = 450;

/**
 * Opens the board page. Returns {call(request), evaluate(expression), settle(), laser(), shot(file), close()}: call is
 * window.opengrind.board.call; settle waits until no drawing animates, the laser is gone and the view has stopped moving;
 * laser waits until the laser is part way round its target; shot writes a PNG of the board as it is now; input(method, params)
 * sends the browser a real mouse or key event.
 */
export async function openBoardPage({ bundle = DEFAULT_BUNDLE, size = DEFAULT_SIZE, scale = 1, theme = "light", browser } = {}) {
  if (!existsSync(path.join(bundle, "board.js"))) throw new Error(`no board.js in ${bundle}`);
  const binary = findBrowser(browser);
  const site = await serve(bundle);
  const profile = mkdtempSync(path.join(tmpdir(), "opengrind-board-page-"));
  const child = spawn(binary, [
    "--headless=new", "--remote-debugging-port=0", `--user-data-dir=${profile}`, "--no-first-run", "--no-default-browser-check",
    "--disable-extensions", "--disable-background-networking", "--disable-sync", "--hide-scrollbars", "--mute-audio",
    `--window-size=${size.width},${size.height}`, "about:blank",
  ], { stdio: ["ignore", "ignore", "pipe"] });
  const port = await new Promise((resolve, reject) => {
    let text = "";
    const timer = setTimeout(() => reject(new Error("the browser did not start")), 20000);
    child.stderr.on("data", (chunk) => {
      text += chunk;
      const m = /DevTools listening on ws:\/\/[^:]+:(\d+)\//.exec(text);
      if (m) {
        clearTimeout(timer);
        resolve(Number(m[1]));
      }
    });
    child.on("exit", () => reject(new Error(`the browser exited: ${text.slice(-400)}`)));
  });
  const targets = await (await fetch(`http://127.0.0.1:${port}/json/list`)).json();
  const target = targets.find((t) => t.type === "page");
  const cdp = await connect(target.webSocketDebuggerUrl);
  const closeAll = async () => {
    cdp.close();
    child.kill();
    site.close();
    await sleep(100);
    rmSync(profile, { recursive: true, force: true });
  };
  try {
    await cdp.send("Page.enable");
    await cdp.send("Runtime.enable");
    await cdp.send("Emulation.setDeviceMetricsOverride", { width: size.width, height: size.height, deviceScaleFactor: scale, mobile: false });
    // As the app's WKUserScript does at document start (BoardConfiguration).
    const config = { theme, bottomInset: DOCK_INSET, hint: { title: "Whiteboard", detail: "" } };
    await cdp.send("Page.addScriptToEvaluateOnNewDocument", { source: `window.opengrindConfig = ${JSON.stringify(config)};` });
    await cdp.send("Page.navigate", { url: site.url + "index.html" });
    const evaluate = async (expression) => {
      const r = await cdp.send("Runtime.evaluate", { expression, awaitPromise: true, returnByValue: true });
      if (r.exceptionDetails) throw new Error(r.exceptionDetails.exception?.description ?? r.exceptionDetails.text);
      return r.result.value;
    };
    const started = Date.now();
    while (!(await evaluate("Boolean(window.opengrind && window.opengrind.board)").catch(() => false))) {
      if (Date.now() - started > 30000) throw new Error("the board page never became ready");
      await sleep(50);
    }
    return {
      call: (request) => evaluate(`window.opengrind.board.call(${JSON.stringify(request)})`),
      evaluate,
      // Settled: no drawing coming in, no laser or pen dot, the view not gliding (its zoom and scroll the same twice in a
      // row), and two frames painted since.
      async settle(timeout = 6000) {
        const from = Date.now();
        let last = null;
        while (Date.now() - from < timeout) {
          const state = await evaluate("window.opengrindTest ? window.opengrindTest.state() : {}");
          const view = JSON.stringify(state.view ?? null);
          if (state.animating === false && state.overlayBusy === false && state.viewMoving !== true && view === last) {
            await evaluate(FRAMES);
            return true;
          }
          last = view;
          await sleep(50);
        }
        return false;
      },
      // Mid-laser: once the drawing is in and the view has stopped, part way through the laser's loop. A bundle that
      // doesn't say when its laser started gets a fixed wait.
      async laser(timeout = 6000) {
        const from = Date.now();
        while (Date.now() - from < timeout) {
          const state = await evaluate("window.opengrindTest ? window.opengrindTest.state() : {}");
          if (!("laserFor" in state)) {
            await sleep(900);
            return false;
          }
          if (state.animating === false && state.viewMoving !== true && state.laserFor !== null && state.laserFor >= LASER_AT && state.laserFor < LASER_AT + 600) {
            await evaluate(FRAMES);
            return true;
          }
          await sleep(25);
        }
        return false;
      },
      // A real mouse or key event, as the browser itself sends one: `Input.dispatchMouseEvent` and the like.
      input: (method, params) => cdp.send(method, params),
      async shot(file) {
        const { data } = await cdp.send("Page.captureScreenshot", { format: "png" });
        writeFileSync(file, Buffer.from(data, "base64"));
      },
      close: closeAll,
    };
  } catch (error) {
    await closeAll();
    throw error;
  }
}

/** --serve: one request a line in, one response a line out. */
async function main(argv) {
  const take = (flag) => {
    const i = argv.indexOf(flag);
    return i >= 0 ? argv[i + 1] : undefined;
  };
  if (!argv.includes("--serve")) {
    process.stderr.write("usage: node board-page.mjs --serve [--bundle DIR] [--size 900x640] [--browser PATH]\n");
    process.exit(2);
  }
  const page = await openBoardPage({
    bundle: take("--bundle") ? path.resolve(take("--bundle")) : DEFAULT_BUNDLE,
    size: take("--size") ? parseSize(take("--size")) : DEFAULT_SIZE,
    browser: take("--browser"),
  });
  process.stdout.write(JSON.stringify({ ready: true }) + "\n");
  const lines = createInterface({ input: process.stdin });
  for await (const line of lines) {
    if (!line.trim()) continue;
    let response;
    try {
      response = await page.call(JSON.parse(line));
    } catch (error) {
      response = { v: 1, id: "", ok: false, error: { code: "bad-request", hint: `the page failed: ${error.message}` } };
    }
    process.stdout.write(JSON.stringify(response) + "\n");
  }
  await page.close();
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  main(process.argv.slice(2)).catch((error) => {
    process.stderr.write(`board-page: ${error.message}\n`);
    process.exit(1);
  });
}
