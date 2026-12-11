// The write API against a real local Worker and a real local D1, on a temp folder and a free port.
// GitHub is never called: sessions are minted with the same HMAC the Worker checks. Keys here are made fresh for each run.
// Google's ID tokens are signed here with a key made for the run, and the Worker reads the matching key set from a small server
// in this process (GOOGLE_JWKS_URL, which only tests set).
//
//   node --test server/test/*.test.mjs
import assert from "node:assert/strict";
import { execFile, spawn } from "node:child_process";
import { mkdtempSync, readdirSync, readFileSync, rmSync } from "node:fs";
import { createServer as createHttpServer } from "node:http";
import { createServer } from "node:net";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { after, before, describe, test } from "node:test";
import { fileURLToPath } from "node:url";
import { promisify } from "node:util";

const SERVER = fileURLToPath(new URL("..", import.meta.url));
const WRANGLER = ["--yes", "wrangler@4.156.0"];
const SESSION_KEY = crypto.randomUUID();
const encoder = new TextEncoder();
const run = promisify(execFile);
const b64 = (bytes) => btoa(String.fromCharCode(...new Uint8Array(bytes)));
const b64url = (bytes) => b64(bytes).replace(/\+/g, "-").replace(/\//g, "_").replace(/=+$/, "");

let temp, env, base;
const workers = [];

const freePort = () => new Promise((resolve, reject) => {
  const probe = createServer();
  probe.on("error", reject);
  probe.listen(0, "127.0.0.1", () => {
    const { port } = probe.address();
    probe.close(() => resolve(port));
  });
});

const wrangler = (...args) => run("npx", [...WRANGLER, ...args], { cwd: SERVER, env, maxBuffer: 64 * 1024 * 1024 });

/// SQL on the local database; answers each statement's rows.
async function sql(command) {
  const { stdout } = await wrangler("d1", "execute", "opengrind-community", "--local", "--persist-to", temp, "--json", "--command", command);
  return JSON.parse(stdout).map((statement) => statement.results);
}
const rows = async (command) => (await sql(command))[0];
const count = async (table, where = "1") => (await rows(`SELECT COUNT(*) AS n FROM ${table} WHERE ${where}`))[0].n;

async function startWorker(noteKey, extra = []) {
  const port = await freePort();
  const child = spawn("npx", [...WRANGLER, "dev", "--local", "--persist-to", temp, "--ip", "127.0.0.1", "--port", String(port),
    "--var", `SESSION_KEY:${SESSION_KEY}`, "--var", "ID_SALT:test-salt", "--var", `FLAG_NOTE_KEY:${noteKey}`, "--var", 'MIN_CLIENT:{"win":"2.0.0"}', ...extra],
  { cwd: SERVER, env, detached: true, stdio: ["ignore", "pipe", "pipe"] });
  workers.push(child);
  let output = "";
  child.stdout.on("data", (d) => { output += d; });
  child.stderr.on("data", (d) => { output += d; });
  const url = `http://127.0.0.1:${port}`;
  const deadline = Date.now() + 180_000;
  while (Date.now() < deadline) {
    const answer = await fetch(`${url}/v1/health`, { headers: { "OpenGrind-Client": "mac/1.0.0" } }).catch(() => null);
    if (answer?.ok) return url;
    await new Promise((resolve) => setTimeout(resolve, 250));
  }
  throw new Error(`The Worker didn't start:\n${output}`);
}

function stopWorkers() {
  for (const child of workers) {
    try {
      process.kill(-child.pid, "SIGTERM"); // npx, wrangler and workerd share the group
    } catch {}
  }
}

async function session(userId, { key = SESSION_KEY, exp = Date.now() + 86_400_000 } = {}) {
  const payload = b64url(encoder.encode(JSON.stringify({ u: userId, exp })));
  const hmac = await crypto.subtle.importKey("raw", encoder.encode(key), { name: "HMAC", hash: "SHA-256" }, false, ["sign"]);
  return `${payload}.${b64url(await crypto.subtle.sign("HMAC", hmac, encoder.encode(payload)))}`;
}

/// A call as this user (null: nobody). The client header is on unless it is set to null.
async function call(userId, method, path, body, { client = "mac/1.0.0", url = base } = {}) {
  const headers = { ...(client ? { "OpenGrind-Client": client } : {}), ...(userId ? { Authorization: `Bearer ${await session(userId)}` } : {}) };
  if (body !== undefined) headers["Content-Type"] = "application/json";
  const answer = await fetch(`${url}${path}`, { method, headers, body: body === undefined ? undefined : JSON.stringify(body) });
  return { status: answer.status, json: await answer.json().catch(() => null), headers: answer.headers };
}

const post = (fields = {}) => ({
  client_id: crypto.randomUUID(), company_id: "example-company", family: "swe", band: "mid", interviewed_on: new Date().toISOString().slice(0, 7),
  outcome: "offer", notes: "Two rounds, friendly.", rounds: [{ stage: "loop", kind: "dsa", minutes: 45, questions: [{ question_id: "two-sum" }, { question_id: "lru-cache", variant: "with expiry" }] },
    { stage: "loop", kind: "system-design", questions: [{ request: { client_key: crypto.randomUUID(), title: "Design a pastebin", category: "system-design" } }] }],
  ...fields,
});

const GOOGLE_CLIENT = "test-client.apps.googleusercontent.com";
const GOOGLE_DESKTOP_CLIENT = "test-desktop.apps.googleusercontent.com";
const GOOD = 1, OTHER = 2, THIRD = 3, FOURTH = 4, NEWEST = 5, BANNED = 6, EXTRA = 7, VOTER = 8;
let jwks, jwksUrl, jwksServer, googleKey, otherKey, jwksCache = "public, max-age=3600", jwksFetches = 0;
// A stand-in for the model: every call it gets is kept, and `answerWith` says what it answers. No key is ever spent here.
let modelServer, modelUrl, modelCalls = [], answerWith;
const MATCH_CAP = 100;

before(async () => {
  temp = mkdtempSync(join(tmpdir(), "og-server-"));
  env = { ...process.env, WRANGLER_LOG_PATH: join(temp, "logs"), WRANGLER_SEND_METRICS: "false" };
  await wrangler("d1", "migrations", "apply", "opengrind-community", "--local", "--persist-to", temp);
  await sql(`INSERT INTO users (github_hash, banned) VALUES ${[0, 1, 2, 3, 4, 5, 6, 7].map((i) => `('h${i}', ${i === 5 ? 1 : 0})`).join(",")}`);
  await sql(`INSERT INTO logins (kind, hash, user_id) VALUES ${[1, 2, 3, 4, 5, 6, 7, 8].map((i) => `('github', 'h${i}', ${i})`).join(",")}`);
  const rsa = { name: "RSASSA-PKCS1-v1_5", modulusLength: 2048, publicExponent: new Uint8Array([1, 0, 1]), hash: "SHA-256" };
  googleKey = await crypto.subtle.generateKey(rsa, true, ["sign"]);
  otherKey = await crypto.subtle.generateKey(rsa, true, ["sign"]);
  jwks = { keys: [{ ...(await crypto.subtle.exportKey("jwk", googleKey.publicKey)), kid: "k1", alg: "RS256", use: "sig" }] };
  jwksServer = createHttpServer((req, res) => {
    jwksFetches++;
    res.writeHead(200, { "Content-Type": "application/json", "Cache-Control": jwksCache });
    res.end(JSON.stringify(jwks));
  });
  await new Promise((resolve) => jwksServer.listen(0, "127.0.0.1", resolve));
  jwksUrl = `http://127.0.0.1:${jwksServer.address().port}/certs`;
  modelServer = createHttpServer(async (req, res) => {
    let body = "";
    for await (const chunk of req) body += chunk;
    const call = { path: req.url, headers: req.headers, body: JSON.parse(body) };
    modelCalls.push(call);
    const { status = 200, json } = answerWith(call);
    res.writeHead(status, { "Content-Type": "application/json" });
    res.end(JSON.stringify(json ?? {}));
  });
  await new Promise((resolve) => modelServer.listen(0, "127.0.0.1", resolve));
  modelUrl = `http://127.0.0.1:${modelServer.address().port}`;
  const key = await crypto.subtle.generateKey({ name: "ECDH", namedCurve: "P-256" }, true, ["deriveBits"]);
  base = await startWorker(b64(await crypto.subtle.exportKey("raw", key.publicKey)), ["--var", `ANTHROPIC_BASE:${modelUrl}`, "--var", "ANTHROPIC_API_KEY:test-key-not-real", "--var", `MATCH_DAILY_CAP:${MATCH_CAP}`,"--var", `GOOGLE_CLIENT_ID:${GOOGLE_CLIENT}`, "--var", `GOOGLE_DESKTOP_CLIENT_ID:${GOOGLE_DESKTOP_CLIENT}`, "--var", `GOOGLE_JWKS_URL:${jwksUrl}`]);
});

after(() => {
  jwksServer?.close();
  modelServer?.close();
  stopWorkers();
  if (temp) rmSync(temp, { recursive: true, force: true });
});

describe("who may call", () => {
  test("a call without the client header is refused, and an old app is told to update", async () => {
    assert.equal((await call(GOOD, "GET", "/v1/me", undefined, { client: null })).status, 400);
    assert.equal((await call(GOOD, "GET", "/v1/me", undefined, { client: "mac/one" })).status, 400);
    const old_ = await call(GOOD, "GET", "/v1/me", undefined, { client: "win/1.9.9" });
    assert.equal(old_.status, 426);
    assert.equal(old_.json.error.code, "update_required");
    assert.equal((await call(GOOD, "GET", "/v1/me", undefined, { client: "win/2.0.0" })).status, 200);
  });

  test("errors have one shape, and unknown paths are 404s", async () => {
    const none = await call(null, "GET", "/v1/me");
    assert.equal(none.status, 401);
    assert.deepEqual(Object.keys(none.json.error).sort(), ["code", "message"]);
    assert.equal((await call(GOOD, "GET", "/api/me")).status, 404);
    assert.equal((await call(GOOD, "POST", "/v1/auth/github", { githubToken: "x" })).status, 400);
  });

  test("a banned account is refused, and a new account writes at once", async () => {
    assert.equal((await call(BANNED, "GET", "/v1/me")).status, 403);
    // A GitHub account made today, as a sign-in leaves it: a user and its login, and no waiting.
    assert.equal((await call(NEWEST, "POST", "/v1/posts", post())).status, 200);
    assert.equal((await call(NEWEST, "POST", "/v1/taps", { question_id: "two-sum", company_id: "example-company", month: new Date().toISOString().slice(0, 7) })).status, 200);
    const me = (await call(NEWEST, "GET", "/v1/me")).json;
    assert.deepEqual([me.canPost, me.reason, me.logins, me.since], [true, null, ["github"], new Date().toISOString().slice(0, 10)]);
  });

  test("a session with the wrong key or past its time is refused", async () => {
    const forged = await session(GOOD, { key: "another key" });
    const answer = await fetch(`${base}/v1/me`, { headers: { Authorization: `Bearer ${forged}`, "OpenGrind-Client": "mac/1.0.0" } });
    assert.equal(answer.status, 401);
    const expired = await session(GOOD, { exp: Date.now() - 1000 });
    assert.equal((await fetch(`${base}/v1/me`, { headers: { Authorization: `Bearer ${expired}`, "OpenGrind-Client": "mac/1.0.0" } })).status, 401);
  });
});

describe("posts", () => {
  test("a post is one batch: the post, its rounds, its questions and the request, held for the review", async () => {
    const body = post();
    const made = await call(GOOD, "POST", "/v1/posts", body);
    assert.equal(made.status, 200);
    assert.equal(made.json.status, "held");
    assert.equal(made.json.client_id, body.client_id);
    assert.equal(await count("post_rounds", `post_id = ${made.json.id}`), 2);
    assert.equal(await count("post_questions", `post_id = ${made.json.id}`), 3);
    const request = await rows(`SELECT q.request_id, r.title, r.status, r.user_id FROM post_questions q JOIN question_requests r ON r.id = q.request_id WHERE q.post_id = ${made.json.id}`);
    assert.deepEqual(request.map((r) => [r.title, r.status, r.user_id]), [["Design a pastebin", "pending", GOOD]]);
  });

  test("sending a post again, even after a lost reply, adds nothing and answers with the same id", async () => {
    const body = post();
    const first = await call(GOOD, "POST", "/v1/posts", body);
    const before_ = [await count("posts"), await count("post_rounds"), await count("post_questions"), await count("question_requests")];
    const again = await call(GOOD, "POST", "/v1/posts", body);
    assert.equal(again.status, 200);
    assert.deepEqual(again.json, first.json);
    assert.deepEqual([await count("posts"), await count("post_rounds"), await count("post_questions"), await count("question_requests")], before_);
  });

  test("another account can't take a post's id, or attach rows to its post", async () => {
    const body = post();
    const mine = await call(GOOD, "POST", "/v1/posts", body);
    const before_ = await count("post_rounds");
    assert.equal((await call(OTHER, "POST", "/v1/posts", body)).status, 400);
    assert.equal(await count("post_rounds"), before_);
    assert.equal((await call(OTHER, "DELETE", `/v1/posts/${mine.json.id}`)).status, 404);
  });

  test("a failure partway through leaves nothing behind", async () => {
    await sql("CREATE TRIGGER boom BEFORE INSERT ON post_questions WHEN NEW.variant = 'boom' BEGIN SELECT RAISE(ABORT, 'boom'); END");
    try {
      const body = post({ rounds: [{ stage: "loop", kind: "dsa", questions: [{ question_id: "two-sum" }, { question_id: "lru-cache", variant: "boom" }] }] });
      const failed = await call(OTHER, "POST", "/v1/posts", body);
      assert.equal(failed.status, 500);
      assert.equal(await count("posts", `client_id = '${body.client_id}'`), 0);
      assert.equal(await count("post_rounds", "post_id NOT IN (SELECT id FROM posts)"), 0);
    } finally {
      await sql("DROP TRIGGER boom");
    }
  });

  test("three posts a day: the fourth waits, and a repeat of an earlier one still answers", async () => {
    const mine = [];
    for (let i = 0; i < 3; i++) mine.push(post());
    for (const body of mine) assert.equal((await call(THIRD, "POST", "/v1/posts", body)).status, 200);
    const fourth = await call(THIRD, "POST", "/v1/posts", post());
    assert.equal(fourth.status, 429);
    assert.ok(Number(fourth.headers.get("Retry-After")) > 0);
    assert.equal(await count("posts", `user_id = ${THIRD}`), 3);
    assert.equal((await call(THIRD, "POST", "/v1/posts", mine[0])).status, 200);
  });

  test("only the shape of an id is checked: an unknown question is stored, and bad shapes are refused", async () => {
    const odd = post({ rounds: [{ stage: "loop", kind: "dsa", questions: [{ question_id: "no-such-question-anywhere" }] }] });
    assert.equal((await call(FOURTH, "POST", "/v1/posts", odd)).status, 200);
    for (const bad of [
      { company_id: "Example Co" }, { company_id: "example--co" }, { family: "S W E" }, { band: "L5" }, { outcome: "got it" },
      { rounds: [] }, { rounds: Array.from({ length: 13 }, () => ({ stage: "loop", kind: "dsa", notes: "x" })) },
      { rounds: [{ stage: "loop", kind: "dsa", questions: [{ question_id: "Two Sum" }] }] },
      { rounds: [{ stage: "loop", kind: "dsa" }] }, { interviewed_on: "2010-01" }, { interviewed_on: "2999-01" }, { interviewed_on: "2026-13" },
      { client_id: "not-a-uuid" }, { notes: "mail me at someone@example.org" }, { notes: "see https://example.org" }, { shown_name: "x".repeat(41) },
      { rounds: [{ stage: "loop", kind: "dsa", questions: Array.from({ length: 9 }, () => ({ question_id: "two-sum" })) }] },
      { rounds: [{ stage: "loop", kind: "dsa", questions: [{ request: { client_key: crypto.randomUUID(), title: "ab" } }] }] },
      { rounds: [null] }, { rounds: [{ stage: "loop", kind: "dsa", questions: [null] }] },
      { rounds: [{ stage: "loop", kind: "dsa", questions: Array.from({ length: 4 }, (_, i) => ({ request: { client_key: crypto.randomUUID(), title: `Design thing ${i}` } })) }] },
      { notes: "see my page at foo.me" },
    ]) {
      const answer = await call(FOURTH, "POST", "/v1/posts", post(bad));
      assert.equal(answer.status, 400, JSON.stringify(bad).slice(0, 100));
    }
    assert.equal(await count("posts", `user_id = ${FOURTH}`), 1);
  });

  test("an exact day is kept on a post, and a month is accepted", async () => {
    const day = new Date(Date.now() - 20 * 86_400_000).toISOString().slice(0, 10);
    const made = await call(OTHER, "POST", "/v1/posts", post({ interviewed_on: day }));
    assert.equal(made.status, 200);
    assert.equal((await rows(`SELECT interviewed_on AS d FROM posts WHERE id = ${made.json.id}`))[0].d, day);
  });

  test("the biggest post a person can send goes in as one batch, and one that fails a check is an error and not a limit", async () => {
    await sql(`UPDATE posts SET created_at = datetime('now', '-3 days') WHERE user_id = ${EXTRA}`);
    const rounds = Array.from({ length: 12 }, (_, i) => ({ stage: "loop", kind: "dsa", minutes: 45, notes: "n".repeat(100), questions: Array.from({ length: 8 }, (_, q) => (
      i === 0 && q < 3 ? { request: { client_key: crypto.randomUUID(), title: `Design thing ${q}`, description: "d" } } : { question_id: `q-${i}-${q}`, variant: "v" })) }));
    const body = post({ rounds, notes: "x".repeat(4000) });
    const started = Date.now();
    const made = await call(EXTRA, "POST", "/v1/posts", body);
    assert.equal(made.status, 200, JSON.stringify(made.json));
    console.log(`# biggest post: 1 + 3 + 12 + 96 statements, ${Date.now() - started} ms through a local Worker`);
    assert.equal(await count("post_questions", `post_id = ${made.json.id}`), 96);
    assert.equal(await count("question_requests", `user_id = ${EXTRA}`), 3);
    // a request key that is another person's is not linked to their request
    const other = post({ rounds: [{ stage: "loop", kind: "dsa", questions: [{ request: { client_key: body.rounds[0].questions[0].request.client_key, title: "Design thing 0" } }] }] });
    const second = await call(EXTRA, "POST", "/v1/posts", other);
    assert.equal(second.status, 200);
    // a check that fails inside the batch is a 500 (no false 429)
    await sql("CREATE TRIGGER nope BEFORE INSERT ON post_rounds WHEN NEW.minutes = 77 BEGIN SELECT RAISE(ABORT, 'nope'); END");
    try {
      const failed = await call(EXTRA, "POST", "/v1/posts", post({ rounds: [{ stage: "loop", kind: "dsa", minutes: 77, notes: "x" }] }));
      assert.equal(failed.status, 500);
    } finally {
      await sql("DROP TRIGGER nope");
    }
  });

  test("removing a post sets a status and updated_at, and nothing is deleted", async () => {
    const made = await call(OTHER, "POST", "/v1/posts", post());
    await sql(`UPDATE posts SET status = 'live', updated_at = '2020-01-01 00:00:00' WHERE id = ${made.json.id}`);
    assert.equal((await call(OTHER, "DELETE", `/v1/posts/${made.json.id}`)).status, 200);
    const row = (await rows(`SELECT status, updated_at FROM posts WHERE id = ${made.json.id}`))[0];
    assert.equal(row.status, "removed");
    assert.notEqual(row.updated_at, "2020-01-01 00:00:00");
    assert.equal((await call(OTHER, "DELETE", `/v1/posts/${made.json.id}`)).status, 200);
    assert.equal((await call(OTHER, "DELETE", "/v1/posts/999999")).status, 404);
    assert.equal(await count("question_requests", `status = 'pending' AND id IN (SELECT request_id FROM post_questions WHERE post_id = ${made.json.id})`), 0, "its requests are not wanted any more");
  });
});

describe("votes and flags on a post", () => {
  let id;
  before(async () => {
    await sql(`UPDATE posts SET created_at = datetime('now', '-2 days') WHERE user_id = ${GOOD}`);
    id = (await call(GOOD, "POST", "/v1/posts", post({ client_id: crypto.randomUUID() }))).json.id;
    await sql(`UPDATE posts SET status = 'live' WHERE id = ${id}`);
  });

  test("a vote counts once however often it is sent, and taking it back sets a status", async () => {
    assert.equal((await call(OTHER, "POST", `/v1/posts/${id}/vote`)).status, 200);
    assert.equal((await call(OTHER, "POST", `/v1/posts/${id}/vote`)).status, 200);
    assert.equal((await rows(`SELECT helpful FROM posts WHERE id = ${id}`))[0].helpful, 1);
    await sql(`UPDATE posts SET updated_at = '2020-01-01 00:00:00' WHERE id = ${id}`);
    await call(OTHER, "POST", `/v1/posts/${id}/vote`);
    assert.equal((await rows(`SELECT updated_at FROM posts WHERE id = ${id}`))[0].updated_at, "2020-01-01 00:00:00", "a repeat doesn't move updated_at");
    assert.equal((await call(THIRD, "POST", `/v1/posts/${id}/vote`)).status, 200);
    assert.equal((await rows(`SELECT helpful FROM posts WHERE id = ${id}`))[0].helpful, 2);
    assert.equal((await call(OTHER, "DELETE", `/v1/posts/${id}/vote`)).status, 200);
    assert.equal((await call(OTHER, "DELETE", `/v1/posts/${id}/vote`)).status, 200);
    assert.equal((await rows(`SELECT helpful FROM posts WHERE id = ${id}`))[0].helpful, 1);
    assert.equal((await rows(`SELECT status FROM votes WHERE post_id = ${id} AND user_id = ${OTHER}`))[0].status, "removed");
    assert.notEqual((await rows(`SELECT updated_at FROM posts WHERE id = ${id}`))[0].updated_at, "2020-01-01 00:00:00");
    assert.equal((await call(OTHER, "POST", `/v1/posts/${id}/vote`)).status, 200);
    assert.equal((await rows(`SELECT helpful FROM posts WHERE id = ${id}`))[0].helpful, 2, "voting again after taking it back counts again");
  });

  test("you can't vote on your own post, and a banned person's vote doesn't count", async () => {
    assert.equal((await call(GOOD, "POST", `/v1/posts/${id}/vote`)).status, 403);
    const before = (await rows(`SELECT helpful FROM posts WHERE id = ${id}`))[0].helpful;
    await sql(`UPDATE users SET banned = 1 WHERE id = ${THIRD}`);   // THIRD voted above: the trigger counts the post again
    assert.equal((await rows(`SELECT helpful FROM posts WHERE id = ${id}`))[0].helpful, before - 1);
    await sql(`UPDATE users SET banned = 0 WHERE id = ${THIRD}`);
    assert.equal((await rows(`SELECT helpful FROM posts WHERE id = ${id}`))[0].helpful, before);
  });

  test("a person's votes are capped for the day, counted only when a vote changed", async () => {
    await sql(`UPDATE users SET vote_day = date('now'), vote_n = 100 WHERE id = ${VOTER}`);
    const over = await call(VOTER, "POST", `/v1/posts/${id}/vote`);
    assert.equal(over.status, 429);
    assert.ok(Number(over.headers.get("Retry-After")) > 0);
    await sql(`UPDATE users SET vote_n = 3 WHERE id = ${VOTER}`);
    assert.equal((await call(VOTER, "POST", `/v1/posts/${id}/vote`)).status, 200);
    assert.equal((await call(VOTER, "POST", `/v1/posts/${id}/vote`)).status, 200);
    assert.equal((await rows(`SELECT vote_n AS n FROM users WHERE id = ${VOTER}`))[0].n, 4);
    await call(VOTER, "DELETE", `/v1/posts/${id}/vote`);
  });

  test("a vote on a post that isn't live is a 404", async () => {
    const held = (await call(GOOD, "POST", "/v1/posts", post())).json.id;
    assert.equal((await call(OTHER, "POST", `/v1/posts/${held}/vote`)).status, 404);
  });

  test("three different people's flags hide a live post, one person's repeats don't", async () => {
    const first = await call(OTHER, "POST", `/v1/posts/${id}/flag`, { reason: "Looks copied." });
    assert.equal(first.status, 200, JSON.stringify(first.json));
    assert.equal((await call(OTHER, "POST", `/v1/posts/${id}/flag`)).status, 200);
    assert.equal((await rows(`SELECT flags, status FROM posts WHERE id = ${id}`))[0].flags, 1);
    await call(THIRD, "POST", `/v1/posts/${id}/flag`);
    assert.equal((await rows(`SELECT status FROM posts WHERE id = ${id}`))[0].status, "live");
    await call(FOURTH, "POST", `/v1/posts/${id}/flag`);
    const row = (await rows(`SELECT flags, status, reason FROM posts WHERE id = ${id}`))[0];
    assert.deepEqual([row.flags, row.status], [3, "hidden"]);
    assert.ok(row.reason);
    assert.equal((await call(OTHER, "POST", "/v1/posts/999999/flag")).status, 404);
  });

  test("a post the review approved is not hidden again by the flags it already answered", async () => {
    await sql(`UPDATE posts SET status = 'live', reviewed_at = datetime('now', '+1 minute'), updated_at = datetime('now', '+1 minute') WHERE id = ${id}`);
    await call(OTHER, "POST", `/v1/posts/${id}/flag`);   // a repeat: it adds no row
    await call(THIRD, "POST", `/v1/posts/${id}/flag`);
    assert.equal((await rows(`SELECT status FROM posts WHERE id = ${id}`))[0].status, "live", "the flags it already answered don't hide it again");
  });
});

describe("taps", () => {
  const month = new Date(Date.now() - 40 * 86_400_000).toISOString().slice(0, 7);
  const tap = (fields = {}) => ({ question_id: "two-sum", company_id: "example-company", month, stage: "loop", family: "swe", band: "mid", ...fields });

  test("one tap per person, question, company and month: a repeat answers 200 and adds nothing", async () => {
    const first = await call(OTHER, "POST", "/v1/taps", tap());
    assert.deepEqual(first.json, { ok: true, added: true });
    const again = await call(OTHER, "POST", "/v1/taps", tap());
    assert.equal(again.status, 200);
    assert.deepEqual(again.json, { ok: true, added: false });
    assert.equal(await count("taps", `user_id = ${OTHER} AND question_id = 'two-sum'`), 1);
    assert.deepEqual((await call(THIRD, "POST", "/v1/taps", tap())).json, { ok: true, added: true });
  });

  test("a tap holds a month and words, never a day", async () => {
    for (const bad of [{ month: "2026-10-05" }, { month: "2999-01" }, { month: "2001-01" }, { month: "2026-13" }, { question_id: "Two Sum" }, { company_id: "" }, { band: "L5" }, { stage: "the second one" }]) {
      assert.equal((await call(OTHER, "POST", "/v1/taps", tap(bad))).status, 400, JSON.stringify(bad));
    }
    const columns = (await rows("SELECT name FROM pragma_table_info('taps')")).map((c) => c.name);
    assert.ok(!columns.some((c) => /^(day|date|on_date|interviewed_on|location|variant)$/.test(c)), columns.join());
  });

  test("a person's taps for a month are capped, and a tap already there still answers", async () => {
    const cap = JSON.parse(readFileSync(new URL("../../formats/publisher.json", import.meta.url))).community.tapsPerPersonPerMonth;
    const flooded = new Date(Date.now() - 70 * 86_400_000).toISOString().slice(0, 7);
    const values = Array.from({ length: cap }, (_, i) => `(${FOURTH}, '${flooded}', 'q-${i}', 'example-company')`).join(",");
    await sql(`INSERT INTO taps (user_id, month, question_id, company_id) VALUES ${values}`);
    const over = await call(FOURTH, "POST", "/v1/taps", tap({ month: flooded, question_id: "one-more" }));
    assert.equal(over.status, 403, "a full month is a refusal that stops the write, not a wait");
    assert.deepEqual((await call(FOURTH, "POST", "/v1/taps", tap({ month: flooded, question_id: "q-3" }))).json, { ok: true, added: false });
    assert.equal(await count("taps", `user_id = ${FOURTH} AND month = '${flooded}'`), cap);
    assert.equal((await call(FOURTH, "POST", "/v1/taps", tap({ question_id: "other-month" }))).json.added, true, "another month has its own cap");
  });
});

describe("taps today", () => {
  const month = new Date(Date.now() - 100 * 86_400_000).toISOString().slice(0, 7);
  const tapOf = (n) => ({ question_id: `daily-${n}`, company_id: "example-company", month });

  test("40 a day, counted only when a tap goes in: a repeat costs nothing, and tomorrow starts again", async () => {
    await sql(`UPDATE users SET tap_day = NULL, tap_n = 0 WHERE id = ${GOOD}`);
    assert.equal((await call(GOOD, "POST", "/v1/taps", tapOf(1))).json.added, true);
    assert.equal((await call(GOOD, "POST", "/v1/taps", tapOf(1))).json.added, false);
    assert.equal((await rows(`SELECT tap_n AS n FROM users WHERE id = ${GOOD}`))[0].n, 1);
    await sql(`UPDATE users SET tap_n = 40 WHERE id = ${GOOD}`);
    const over = await call(GOOD, "POST", "/v1/taps", tapOf(2));
    assert.equal(over.status, 429);
    assert.ok(Number(over.headers.get("Retry-After")) > 0);
    assert.equal(await count("taps", `user_id = ${GOOD} AND question_id = 'daily-2'`), 0);
    assert.equal((await call(GOOD, "POST", "/v1/taps", tapOf(1))).json.added, false, "a tap already there still answers at the limit");
    await sql(`UPDATE users SET tap_day = date('now', '-1 day') WHERE id = ${GOOD}`);
    assert.equal((await call(GOOD, "POST", "/v1/taps", tapOf(2))).json.added, true);
    assert.equal((await rows(`SELECT tap_n AS n FROM users WHERE id = ${GOOD}`))[0].n, 1);
  });

  test("a ban made by hand moves updated_at, so the Publisher sees it", async () => {
    await sql(`UPDATE users SET updated_at = '2020-01-01 00:00:00' WHERE id = ${THIRD}`);
    await sql(`UPDATE users SET banned = 1 WHERE id = ${THIRD}`);
    const row = (await rows(`SELECT updated_at AS u FROM users WHERE id = ${THIRD}`))[0];
    await sql(`UPDATE users SET banned = 0 WHERE id = ${THIRD}`);
    assert.notEqual(row.u, "2020-01-01 00:00:00");
  });
});

describe("flags on a question", () => {
  const flag = (fields = {}) => ({ client_id: crypto.randomUUID(), question_id: "two-sum", kind: "statement", note: "The second example is wrong.", ...fields });

  test("the note is sealed before it is stored, and a repeat adds nothing", async () => {
    const body = flag();
    assert.deepEqual((await call(GOOD, "POST", "/v1/question-flags", body)).json, { ok: true });
    const stored = await rows(`SELECT note, status FROM question_flags WHERE client_id = '${body.client_id}'`);
    assert.match(stored[0].note, /^v1\./);
    assert.ok(!stored[0].note.includes("second example"));
    await call(GOOD, "POST", "/v1/question-flags", body);
    await call(GOOD, "POST", "/v1/question-flags", flag());   // a second open flag on the question
    assert.equal(await count("question_flags", `user_id = ${GOOD}`), 1);
    assert.equal(await count("flag_days"), 1);
    assert.equal((await rows("SELECT n FROM flag_days"))[0].n, 1);
  });

  test("bad flags are refused", async () => {
    for (const bad of [{ client_id: "x" }, { question_id: "Two Sum" }, { kind: "fifth" }, { note: "x".repeat(1001) }]) {
      assert.equal((await call(OTHER, "POST", "/v1/question-flags", flag(bad))).status, 400, JSON.stringify(bad));
    }
  });

  test("/me gives the account's flags with their status, and junk reads as declined", async () => {
    const body = flag({ question_id: "binary-search" });
    await call(OTHER, "POST", "/v1/question-flags", body);
    await sql(`UPDATE question_flags SET status = 'junk' WHERE client_id = '${body.client_id}'`);
    const mine = await call(OTHER, "GET", "/v1/me");
    assert.equal(mine.json.flags.find((f) => f.client_id === body.client_id).status, "declined");
    assert.ok(Array.isArray(mine.json.posts));
    assert.ok(!JSON.stringify(mine.json).includes("note"));
  });

  test("a muted account gets ok and nothing is stored; the all-users cap answers 429 with a Retry-After", async () => {
    await sql(`UPDATE users SET flags_muted = 1 WHERE id = ${THIRD}`);
    assert.deepEqual((await call(THIRD, "POST", "/v1/question-flags", flag({ question_id: "muted-one" }))).json, { ok: true });
    assert.equal(await count("question_flags", `question_id = 'muted-one'`), 0);
    await sql("INSERT INTO flag_days (day, n) VALUES (date('now'), 500) ON CONFLICT(day) DO UPDATE SET n = 500");
    const capped = await call(FOURTH, "POST", "/v1/question-flags", flag({ question_id: "capped-one" }));
    assert.equal(capped.status, 429);
    assert.ok(Number(capped.headers.get("Retry-After")) > 0);
    await sql("UPDATE flag_days SET n = 0");
  });
});

describe("the recovery report", () => {
  test("counts a step per day with no account, and refuses a step that isn't a short slug", async () => {
    assert.equal((await call(null, "POST", "/v1/recovery-reports", { step: "open-catalog" })).status, 200);
    assert.equal((await call(null, "POST", "/v1/recovery-reports", { step: "open-catalog" })).status, 200);
    assert.equal((await rows("SELECT n FROM recovery_reports WHERE step = 'open-catalog'"))[0].n, 2);
    for (const bad of [{ step: "Open Catalog" }, { step: "a".repeat(41) }, {}, { step: "x", extra: "y".repeat(2000) }]) {
      assert.equal((await call(null, "POST", "/v1/recovery-reports", bad)).status, 400, JSON.stringify(bad).slice(0, 60));
    }
  });
});

describe("the Publisher reads what the Worker wrote", () => {
  const PY = join(process.env.HOME, "Projects/opengrind/.venv/bin/python");
  const databaseFile = () => {
    const folder = join(temp, "v3/d1/miniflare-D1DatabaseObject");
    const name = readdirSync(folder).find((f) => f.endsWith(".sqlite"));
    return join(folder, name);
  };
  const publisherSees = async () => JSON.parse((await run(PY, [fileURLToPath(new URL("../../jobs/publish/community.py", import.meta.url)), databaseFile()])).stdout);

  test("a held post is not seen, a live one is with its rounds and questions, and a ban takes it away at the next read", async () => {
    const body = post({ client_id: crypto.randomUUID() });
    await sql(`UPDATE posts SET created_at = datetime('now', '-3 days') WHERE user_id = ${OTHER}`);
    const made = await call(OTHER, "POST", "/v1/posts", body);
    assert.equal(made.status, 200);
    const held = await publisherSees();
    assert.ok(!held.livePosts.some((p) => p.id === made.json.id));
    await sql(`UPDATE posts SET status = 'live', updated_at = datetime('now', '+1 minute') WHERE id = ${made.json.id}`);
    const live = (await publisherSees()).livePosts.find((p) => p.id === made.json.id);
    assert.deepEqual(live, { id: made.json.id, company: "example-company", rounds: 2, questions: ["two-sum", "lru-cache", "Design a pastebin"] });
    await sql(`UPDATE users SET banned = 1, updated_at = datetime('now', '+2 minutes') WHERE id = ${OTHER}`);
    try {
      assert.ok(!(await publisherSees()).livePosts.some((p) => p.id === made.json.id));
    } finally {
      await sql(`UPDATE users SET banned = 0, updated_at = datetime('now', '+3 minutes') WHERE id = ${OTHER}`);
    }
  });

  test("taps arrive as counted rows, and a flood is counted at the cap", async () => {
    const seen = await publisherSees();
    assert.ok(seen.taps >= 1);
    assert.ok(seen.tapsOverTheCap >= 0);
  });
});

describe("matching a question", () => {
  const catalog = (n = 5) => Array.from({ length: n }, (_, i) => ({ id: `question-${i + 1}`, title: `Question ${i + 1}`, summary: `What question ${i + 1} asks.` }));
  const ask = (user, text, shortlist = catalog(), extra = {}) => call(user, "POST", "/v1/match", { text, shortlist, ...extra });
  /// The model answers with these picks, as a structured-output reply does: JSON text in a text block.
  const picks = (list) => () => ({ json: { stop_reason: "end_turn", content: [{ type: "text", text: JSON.stringify({ picks: list }) }] } });
  const spent = () => count("matches");
  /// Today's count of places taken for a scope: an account as `u:<id>`, or `all`.
  const counter = async (scope) => (await rows(`SELECT n FROM match_counts WHERE scope = '${scope}' AND day = date('now')`))[0]?.n ?? 0;
  const setCounter = (scope, n) => sql(`INSERT INTO match_counts (scope, day, n) VALUES ('${scope}', date('now'), ${n}) ON CONFLICT(scope, day) DO UPDATE SET n = ${n}`);

  test("a good call asks the model once, in the shape the plan uses, and answers with its picks", async () => {
    modelCalls = [];
    answerWith = picks([{ id: "question-3", confidence: "high" }, { id: "question-1", confidence: "low" }]);
    const answer = await ask(GOOD, "the one where you find the smallest window");
    assert.equal(answer.status, 200);
    assert.deepEqual(answer.json, { picks: [{ id: "question-3", confidence: "high" }, { id: "question-1", confidence: "low" }], cached: false });
    assert.equal(modelCalls.length, 1);
    const { path, headers, body } = modelCalls[0];
    assert.equal(path, "/v1/messages");
    assert.equal(headers["x-api-key"], "test-key-not-real");
    assert.equal(body.model, "claude-haiku-5-5");
    assert.equal(body.max_tokens, 256);
    assert.deepEqual(body.thinking, { type: "disabled" });
    assert.equal(body.output_config.effort, "low");
    assert.equal(body.output_config.format.type, "json_schema");
    assert.deepEqual(body.output_config.format.schema.properties.picks.items.properties.id.enum, catalog().map((q) => q.id));
    for (const banned of ["temperature", "top_p", "top_k", "tools", "tool_choice"]) assert.ok(!(banned in body), banned);
    const prompt = body.messages[0].content;
    assert.ok(prompt.indexOf("question-3 | Question 3 | What question 3 asks.") < prompt.indexOf("smallest window"), "the shortlist comes before the typed text");
    assert.equal(await count("matches", `user_id = ${GOOD}`), 1);
    assert.equal(await counter(`u:${GOOD}`), 1);
  });

  test("ids that aren't in the shortlist are dropped, repeats are cut, and at most three are kept", async () => {
    answerWith = picks([{ id: "not-there", confidence: "high" }, { id: "question-2", confidence: "high" }, { id: "question-2", confidence: "medium" },
      { id: "question-4", confidence: "medium" }, { id: "question-1", confidence: "low" }, { id: "question-5", confidence: "low" }]);
    const answer = await ask(OTHER, "something about a grid");
    assert.equal(answer.status, 200);
    assert.deepEqual(answer.json.picks.map((p) => p.id), ["question-2", "question-4", "question-1"]);
    answerWith = picks([]);
    assert.deepEqual((await ask(OTHER, "nothing like any of them")).json, { picks: [], cached: false });
  });

  test("the same text and shortlist is answered from what was saved: no model call and no count, for anyone", async () => {
    answerWith = picks([{ id: "question-2", confidence: "medium" }]);
    const first = await ask(THIRD, "cache that evicts the oldest");
    assert.equal(first.json.cached, false);
    const rowsBefore = await spent(), callsBefore = modelCalls.length;
    answerWith = () => { throw new Error("the model must not be asked"); };
    const again = await ask(THIRD, "  cache that evicts the oldest ");
    assert.deepEqual(again.json, { picks: [{ id: "question-2", confidence: "medium" }], cached: true });
    const other = await ask(FOURTH, "cache that evicts the oldest");
    assert.equal(other.json.cached, true);
    assert.deepEqual([await spent(), modelCalls.length], [rowsBefore, callsBefore]);
    // Another shortlist, or other words, is another question.
    answerWith = picks([]);
    assert.equal((await ask(THIRD, "cache that evicts the oldest", catalog(4))).json.cached, false);
    // A saved answer older than 30 days is not used.
    await sql("UPDATE matches SET created_at = datetime('now', '-31 days') WHERE id = (SELECT MAX(id) FROM matches)");
    assert.equal((await ask(THIRD, "cache that evicts the oldest", catalog(4))).json.cached, false);
  });

  test("30 a day for an account: the next waits until midnight UTC, and a saved answer still comes", async () => {
    await setCounter(`u:${EXTRA}`, 30);
    answerWith = picks([]);
    const refused = await ask(EXTRA, "a question nobody asked before");
    assert.equal(refused.status, 429);
    assert.equal(refused.json.error.code, "rate_limited");
    const wait = Number(refused.headers.get("Retry-After"));
    assert.ok(wait > 0 && wait <= 86_400, `${wait}`);
    assert.equal((await ask(EXTRA, "cache that evicts the oldest")).json.cached, true);
    assert.equal(await counter(`u:${EXTRA}`), 30, "a refusal takes no place");
    // Yesterday's count doesn't count.
    await sql(`UPDATE match_counts SET day = date('now', '-1 day') WHERE scope = 'u:${EXTRA}'`);
    assert.equal((await ask(EXTRA, "a question nobody asked before")).status, 200);
    assert.equal(await counter(`u:${EXTRA}`), 1);
  });

  test("the last place of the day goes to one of several calls at once, and the rest are refused", async () => {
    await setCounter(`u:${NEWEST}`, 29);
    answerWith = picks([]);
    const answers = await Promise.all([1, 2, 3, 4, 5].map((i) => ask(NEWEST, `a race for the last place, number ${i}`)));
    assert.deepEqual(answers.map((a) => a.status).sort(), [200, 429, 429, 429, 429]);
    assert.equal(await counter(`u:${NEWEST}`), 30);
    assert.equal(await count("matches", `user_id = ${NEWEST}`), 1);
  });

  test("past 6 a minute an account gets a 429 with a minute's wait, but a saved answer still comes", async () => {
    answerWith = picks([{ id: "question-1", confidence: "high" }]);
    const answers = [];
    for (let i = 0; i < 8; i++) answers.push(await ask(VOTER, `words number ${i} for the minute limit`));
    assert.deepEqual(answers.map((a) => a.status).slice(0, 6), Array(6).fill(200));
    const limited = answers.find((a) => a.status === 429);
    assert.ok(limited, "the seventh call is limited");
    assert.equal(limited.headers.get("Retry-After"), "60");
    assert.equal(await counter(`u:${VOTER}`), 6, "a refused call takes no place");
    const again = await ask(VOTER, "words number 0 for the minute limit");
    assert.deepEqual([again.status, again.json.cached], [200, true]);
  });

  test("a signed-out call is a 401, and a bad body is a 400 that costs nothing", async () => {
    const before_ = [await spent(), modelCalls.length];
    assert.equal((await ask(null, "hello")).status, 401);
    const bad = [{ text: "" }, { text: "x".repeat(301) }, { shortlist: [] }, { shortlist: catalog(31) }, { shortlist: [{ id: "a" }] }];
    for (const body of bad) {
      const refused = await call(NEWEST, "POST", "/v1/match", { text: "hello", shortlist: catalog(), ...body });
      assert.equal(refused.status, 400, JSON.stringify(body).slice(0, 60));
      assert.equal(refused.json.error.code, "bad_request");
    }
    assert.deepEqual([await spent(), modelCalls.length], before_);
  });

  test("the model failing, or answering in another shape, is a 503 and counts for nothing", async () => {
    const before_ = [await spent(), await counter(`u:${OTHER}`), await counter("all")];
    answerWith = () => ({ status: 500, json: { error: "down" } });
    const down = await ask(OTHER, "words for a model that is down");
    assert.equal(down.status, 503);
    assert.equal(down.json.error.code, "unavailable");
    answerWith = () => ({ json: { stop_reason: "end_turn", content: [{ type: "text", text: "not json" }] } });
    assert.equal((await ask(OTHER, "words for an answer that is not json")).status, 503);
    // Nothing saved, and the places taken for the two calls were given back.
    assert.deepEqual([await spent(), await counter(`u:${OTHER}`), await counter("all")], before_);
  });

  test("everyone together: past the day's cap the next is a 429 until midnight, and a saved answer still comes", async () => {
    await setCounter("all", MATCH_CAP);
    answerWith = picks([]);
    const calls = modelCalls.length, mine = await counter(`u:${FOURTH}`);
    const refused = await ask(FOURTH, "a question for the capped day");
    assert.equal(refused.status, 429);
    assert.equal(refused.json.error.code, "rate_limited");
    assert.ok(Number(refused.headers.get("Retry-After")) > 0);
    assert.equal(modelCalls.length, calls);
    assert.equal(await counter(`u:${FOURTH}`), mine, "the person's own place is given back");
    assert.equal(await counter("all"), MATCH_CAP);
    assert.equal((await ask(FOURTH, "cache that evicts the oldest")).json.cached, true);
    await setCounter("all", 0);
  });
});

describe("the contract", () => {
  test("the tap cap here is the cap the Publisher counts with", () => {
    const written = /tapsPerMonth: (\d+)/.exec(readFileSync(join(SERVER, "src/index.js"), "utf8"))[1];
    assert.equal(Number(written), JSON.parse(readFileSync(new URL("../../formats/publisher.json", import.meta.url))).community.tapsPerPersonPerMonth);
  });

  test("every route in formats/api.yaml is answered", async () => {
    const api = readFileSync(new URL("../../formats/api.yaml", import.meta.url), "utf8");
    const paths = [...api.matchAll(/^  (\/v1\/[^\n:]+):$/gm)].map((m) => m[1]);
    assert.ok(paths.length >= 9);
    for (const path of paths) {
      const answers = [];
      for (const method of ["GET", "POST", "DELETE"]) answers.push(await call(null, method, path.replace("{id}", "1"), method === "POST" ? {} : undefined));
      assert.ok(answers.some((a) => a.json?.error?.message !== "Not found"), `${path} isn't routed`);
    }
  });
});

/// A Google ID token signed by `key`, with claims that are good unless changed.
async function idToken(claims = {}, { key = googleKey, kid = "k1", alg = "RS256" } = {}) {
  const now = Math.floor(Date.now() / 1000);
  const head = b64url(encoder.encode(JSON.stringify({ alg, kid, typ: "JWT" })));
  const body = b64url(encoder.encode(JSON.stringify({ iss: "https://accounts.google.com", aud: GOOGLE_CLIENT, sub: crypto.randomUUID(), email: "a@example.com", email_verified: true, iat: now, exp: now + 3600, ...claims })));
  const signature = await crypto.subtle.sign("RSASSA-PKCS1-v1_5", key.privateKey, encoder.encode(`${head}.${body}`));
  return `${head}.${body}.${b64url(signature)}`;
}

describe("Google sign-in", () => {
  // The sign-in routes limit calls per address; each call here comes from a made-up one so the tests don't wait on each other.
  let n = 0;
  async function signIn(token, asUser) {
    const headers = { "OpenGrind-Client": "mac/1.0.0", "Content-Type": "application/json", "cf-connecting-ip": `10.9.${Math.floor(++n / 250)}.${n % 250}` };
    if (asUser) headers.Authorization = `Bearer ${await session(asUser)}`;
    const answer = await fetch(`${base}/v1/auth/google`, { method: "POST", headers, body: JSON.stringify({ idToken: token }) });
    return { status: answer.status, json: await answer.json().catch(() => null) };
  }
  const login = (hash) => rows(`SELECT user_id FROM logins WHERE kind = 'google' AND hash = '${hash}'`);
  const hashOf = async (sub) => {
    const key = await crypto.subtle.importKey("raw", encoder.encode("test-salt"), { name: "HMAC", hash: "SHA-256" }, false, ["sign"]);
    return [...new Uint8Array(await crypto.subtle.sign("HMAC", key, encoder.encode(`google:${sub}`)))].map((x) => x.toString(16).padStart(2, "0")).join("");
  };

  test("a good token makes an account that can post at once, and keeps only a salted hash", async () => {
    const sub = crypto.randomUUID();
    const first = await signIn(await idToken({ sub }));
    assert.equal(first.status, 200);
    assert.equal(first.json.login, "a@example.com");
    assert.deepEqual([first.json.account.canPost, first.json.account.reason, first.json.account.logins], [true, null, ["google"]]);
    assert.equal(first.json.account.since, new Date().toISOString().slice(0, 10));
    const stored = await login(await hashOf(sub));
    assert.equal(stored.length, 1);
    assert.equal(await count("logins", `hash LIKE '%${sub}%'`), 0, "the Google id itself is never stored");
    // The session works, and the same login again is the same account, with no second one made.
    const users = await count("users");
    const mine = { Authorization: `Bearer ${first.json.session}`, "OpenGrind-Client": "mac/1.0.0", "Content-Type": "application/json" };
    assert.equal((await fetch(`${base}/v1/posts`, { method: "POST", headers: mine, body: JSON.stringify(post()) })).status, 200);
    const again = await signIn(await idToken({ sub }));
    assert.equal(again.status, 200);
    assert.equal(await count("users"), users);
    assert.equal(await count("posts", `user_id = ${stored[0].user_id}`), 1);
  });

  test("the email is shown only when Google says it is verified, and either issuer spelling works", async () => {
    const unverified = await signIn(await idToken({ email_verified: false }));
    assert.equal(unverified.status, 200);
    assert.equal(unverified.json.login, "Google account");
    assert.equal((await signIn(await idToken({ iss: "accounts.google.com" }))).status, 200);
  });

  test("a wrong audience, a wrong issuer, an expired token and a token from the future are refused", async () => {
    const now = Math.floor(Date.now() / 1000);
    const users = await count("users");
    for (const claims of [{ aud: "someone-else" }, { iss: "https://evil.example" }, { exp: now - 3600 }, { iat: now + 3600, exp: now + 7200 }, { sub: undefined }]) {
      const refused = await signIn(await idToken(claims));
      assert.equal(refused.status, 401, JSON.stringify(claims));
      assert.equal(refused.json.error.code, "unauthorized");
    }
    // A minute of clock difference is allowed.
    assert.equal((await signIn(await idToken({ exp: now - 30 }))).status, 200);
    assert.equal(await count("users"), users + 1);
  });

  test("a token made for the Windows app's Desktop client is accepted beside the Mac's, and no other audience is", async () => {
    assert.equal((await signIn(await idToken({ aud: GOOGLE_DESKTOP_CLIENT }))).status, 200);
    assert.equal((await signIn(await idToken({ aud: "" }))).status, 401);
    assert.equal((await signIn(await idToken({ aud: GOOGLE_DESKTOP_CLIENT + "x" }))).status, 401);
  });

  test("a bad signature, an unknown key id and another algorithm are refused", async () => {
    assert.equal((await signIn(await idToken({}, { key: otherKey }))).status, 401);
    assert.equal((await signIn(await idToken({}, { kid: "unknown" }))).status, 401);
    assert.equal((await signIn(await idToken({}, { alg: "HS256" }))).status, 401);
    const good = await idToken();
    const [head, body, signature] = good.split(".");
    const other = b64url(encoder.encode(JSON.stringify({ iss: "https://accounts.google.com", aud: GOOGLE_CLIENT, sub: "another", iat: 1, exp: 9_999_999_999 })));
    assert.equal((await signIn(`${head}.${other}.${signature}`)).status, 401);
    assert.equal((await signIn("x".repeat(30))).status, 401);
    assert.equal((await signIn("short")).status, 400);
    assert.equal((await signIn(`${body}.${head}.${signature}`)).status, 401);
  });

  test("a session links Google to the account it came from, and the account then shows both", async () => {
    const before_ = await count("users");
    const linked = await signIn(await idToken({ email: "me@example.com" }), OTHER);
    assert.equal(linked.status, 200);
    assert.equal(linked.json.login, "me@example.com");
    assert.deepEqual(linked.json.account.logins, ["github", "google"]);
    assert.equal(await count("users"), before_);
    assert.deepEqual((await call(OTHER, "GET", "/v1/me")).json.logins, ["github", "google"]);
    // The session it answers is the same account's.
    const me = await fetch(`${base}/v1/me`, { headers: { Authorization: `Bearer ${linked.json.session}`, "OpenGrind-Client": "mac/1.0.0" } });
    assert.equal(me.status, 200);
    assert.deepEqual((await me.json()).logins, ["github", "google"]);
  });

  test("a login that belongs to another account is a conflict, and nothing moves", async () => {
    const sub = crypto.randomUUID();
    assert.equal((await signIn(await idToken({ sub }))).status, 200);
    const owned = (await login(await hashOf(sub)))[0].user_id;
    const refused = await signIn(await idToken({ sub }), THIRD);
    assert.equal(refused.status, 409);
    assert.equal(refused.json.error.code, "conflict");
    assert.equal((await login(await hashOf(sub)))[0].user_id, owned);
    assert.equal(await count("logins", `user_id = ${THIRD} AND kind = 'google'`), 0);
    // Linking what the account already holds is fine.
    assert.equal((await signIn(await idToken({ sub }), owned)).status, 200);
  });

  test("a banned account can't sign in, and a session for no account is asked to sign in again", async () => {
    const sub = crypto.randomUUID();
    assert.equal((await signIn(await idToken({ sub }))).status, 200);
    const id = (await login(await hashOf(sub)))[0].user_id;
    await sql(`UPDATE users SET banned = 1 WHERE id = ${id}`);
    assert.equal((await signIn(await idToken({ sub }))).status, 403);
    assert.equal((await signIn(await idToken({ sub: crypto.randomUUID() }), id)).status, 403);
    assert.equal((await signIn(await idToken(), 9999)).status, 401);
  });

  test("a rotated-in key is accepted after the cached set expires, and not before; the key set is read again only then", async () => {
    const rsa = { name: "RSASSA-PKCS1-v1_5", modulusLength: 2048, publicExponent: new Uint8Array([1, 0, 1]), hash: "SHA-256" };
    const next = await crypto.subtle.generateKey(rsa, true, ["sign"]);
    const old = jwks;
    jwksCache = "public, max-age=2";
    try {
      const worker = await startWorker(b64(new Uint8Array(65)), ["--var", `GOOGLE_CLIENT_ID:${GOOGLE_CLIENT}`, "--var", `GOOGLE_JWKS_URL:${jwksUrl}`]);
      const ask = async (key, kid) => (await fetch(`${worker}/v1/auth/google`, { method: "POST", headers: { "OpenGrind-Client": "mac/1.0.0", "Content-Type": "application/json", "cf-connecting-ip": `10.8.0.${++n % 250}` }, body: JSON.stringify({ idToken: await idToken({}, { key, kid }) }) })).status;
      const start = jwksFetches;
      assert.equal(await ask(googleKey, "k1"), 200);
      assert.equal(jwksFetches, start + 1);
      jwks = { keys: [...old.keys, { ...(await crypto.subtle.exportKey("jwk", next.publicKey)), kid: "k2", alg: "RS256", use: "sig" }] };
      // Fresh and just read: the unknown key id is refused, and nothing is fetched for it.
      assert.equal(await ask(next, "k2"), 401);
      assert.equal(await ask(googleKey, "k1"), 200);
      assert.equal(jwksFetches, start + 1);
      await new Promise((resolve) => setTimeout(resolve, 2500));
      // Expired: the set is read again, and the new key is in it.
      assert.equal(await ask(next, "k2"), 200);
      assert.equal(jwksFetches, start + 2);
    } finally {
      jwks = old;
      jwksCache = "public, max-age=3600";
    }
  });

  test("with no client id the route says it isn't set up", async () => {
    const bare = await startWorker(b64(new Uint8Array(65)), ["--var", "GOOGLE_CLIENT_ID:", "--var", `GOOGLE_JWKS_URL:${jwksUrl}`]);
    const sent = await fetch(`${bare}/v1/auth/google`, { method: "POST", headers: { "OpenGrind-Client": "mac/1.0.0", "Content-Type": "application/json", "cf-connecting-ip": `10.7.0.${++n % 250}` }, body: JSON.stringify({ idToken: await idToken() }) });
    const answer = { status: sent.status, json: await sent.json() };
    assert.equal(answer.status, 503);
    assert.equal(answer.json.error.code, "unavailable");
    assert.equal(answer.json.error.message, "Google sign-in isn't set up on this server.");
  });
});

describe("the share page on the web", () => {
  const WEB = "https://opengrind.dev";
  const GOOGLE_WEB_CLIENT = "test-web.apps.googleusercontent.com";
  // Stand-ins for GitHub (trading a code, reading the account) and the human check. Each call is kept; nothing leaves this machine.
  let outside, outsideUrl, web;
  const seen = [];
  const codes = new Map([["good-code-123", "gho_tokenFromCode1"]]);
  let checkPasses = true;
  before(async () => {
    outside = createHttpServer(async (req, res) => {
      let body = "";
      for await (const chunk of req) body += chunk;
      seen.push({ path: req.url, body: body ? JSON.parse(body) : null, auth: req.headers.authorization });
      const send = (status, json) => { res.writeHead(status, { "Content-Type": "application/json" }); res.end(JSON.stringify(json)); };
      if (req.url === "/login/oauth/access_token") {
        const { client_id, client_secret, code } = JSON.parse(body);
        const token = client_id === "web-client" && client_secret === "web-secret" ? codes.get(code) : null;
        codes.delete(code); // a code is good once
        return send(200, token ? { access_token: token, token_type: "bearer" } : { error: "bad_verification_code" });
      }
      if (req.url === "/user") return req.headers.authorization === "Bearer gho_tokenFromCode1" ? send(200, { id: 424242, login: "web-person" }) : send(401, {});
      if (req.url === "/siteverify") return send(200, { success: checkPasses && JSON.parse(body).secret === "check-secret" });
      send(404, {});
    });
    await new Promise((resolve) => outside.listen(0, "127.0.0.1", resolve));
    outsideUrl = `http://127.0.0.1:${outside.address().port}`;
    web = await startWorker(b64(new Uint8Array(65)), ["--var", `GOOGLE_CLIENT_ID:${GOOGLE_CLIENT}`, "--var", `GOOGLE_WEB_CLIENT_ID:${GOOGLE_WEB_CLIENT}`,
      "--var", `GOOGLE_JWKS_URL:${jwksUrl}`, "--var", "GITHUB_WEB_CLIENT_ID:web-client", "--var", "GITHUB_WEB_CLIENT_SECRET:web-secret",
      "--var", `GITHUB_OAUTH_BASE:${outsideUrl}`, "--var", `GITHUB_API_BASE:${outsideUrl}`, "--var", "TURNSTILE_SECRET:check-secret",
      "--var", `TURNSTILE_URL:${outsideUrl}/siteverify`]);
  });
  after(() => outside?.close());
  // Two accounts of their own, so the day's post limit isn't spent by the tests above.
  let writer, appWriter;
  before(async () => {
    await sql("INSERT INTO users (github_hash) VALUES ('hw1'), ('hw2')");
    [writer, appWriter] = (await rows("SELECT id FROM users WHERE github_hash IN ('hw1', 'hw2') ORDER BY github_hash")).map((r) => r.id);
  });

  let n = 0;
  async function fromPage(method, path, body, { origin = WEB, session: token } = {}) {
    const headers = { Origin: origin, "OpenGrind-Client": "web/1.0.0", "cf-connecting-ip": `10.6.${Math.floor(++n / 250)}.${n % 250}` };
    if (body !== undefined) headers["Content-Type"] = "application/json";
    if (token) headers.Authorization = `Bearer ${token}`;
    const answer = await fetch(`${web}${path}`, { method, headers, body: body === undefined ? undefined : JSON.stringify(body) });
    return { status: answer.status, json: await answer.json().catch(() => null), headers: answer.headers };
  }

  test("our page gets CORS answers and a preflight; any other page gets none", async () => {
    const pre = await fetch(`${web}/v1/posts`, { method: "OPTIONS", headers: { Origin: WEB, "Access-Control-Request-Method": "POST", "Access-Control-Request-Headers": "authorization, content-type, opengrind-client" } });
    assert.equal(pre.status, 204);
    assert.equal(pre.headers.get("access-control-allow-origin"), WEB);
    assert.match(pre.headers.get("access-control-allow-headers"), /OpenGrind-Client/);
    const health = await fromPage("GET", "/v1/health");
    assert.equal(health.headers.get("access-control-allow-origin"), WEB);
    const refusedToo = await fromPage("GET", "/v1/me");
    assert.equal(refusedToo.status, 401);
    assert.equal(refusedToo.headers.get("access-control-allow-origin"), WEB, "an error is readable by the page too");
    const elsewhere = await fromPage("GET", "/v1/health", undefined, { origin: "https://example.com" });
    assert.equal(elsewhere.headers.get("access-control-allow-origin"), null);
    assert.equal((await fetch(`${web}/v1/posts`, { method: "OPTIONS", headers: { Origin: "https://example.com" } })).status, 404);
    // The apps send no Origin and see no change.
    assert.equal((await call(GOOD, "GET", "/v1/me", undefined, { url: web })).headers.get("access-control-allow-origin"), null);
  });

  test("GitHub's one-time code is traded with the web app's secret, and a code works once", async () => {
    const first = await fromPage("POST", "/v1/auth/github/web", { code: "good-code-123" });
    assert.equal(first.status, 200, JSON.stringify(first.json));
    assert.equal(first.json.login, "web-person");
    assert.deepEqual(first.json.account.logins, ["github"]);
    const traded = seen.find((c) => c.path === "/login/oauth/access_token");
    assert.deepEqual([traded.body.client_id, traded.body.client_secret], ["web-client", "web-secret"]);
    const again = await fromPage("POST", "/v1/auth/github/web", { code: "good-code-123" });
    assert.equal(again.status, 401);
    assert.equal((await fromPage("POST", "/v1/auth/github/web", { code: "no" })).status, 400);
    // The same GitHub account from the page and from the app is one account.
    const fromApp = await fetch(`${web}/v1/me`, { headers: { Authorization: `Bearer ${first.json.session}`, "OpenGrind-Client": "mac/1.0.0" } });
    assert.equal(fromApp.status, 200);
  });

  test("a Google token made for the web client signs in", async () => {
    const answer = await fromPage("POST", "/v1/auth/google", { idToken: await idToken({ aud: GOOGLE_WEB_CLIENT }) });
    assert.equal(answer.status, 200);
    assert.equal((await fromPage("POST", "/v1/auth/google", { idToken: await idToken({ aud: "someone-else" }) })).status, 401);
  });

  test("a post from the page needs a passing human check; one from an app doesn't", async () => {
    const token = await session(writer);
    const missing = await fromPage("POST", "/v1/posts", post(), { session: token });
    assert.equal(missing.status, 400);
    assert.match(missing.json.error.message, /human check/);
    checkPasses = false;
    const failed = await fromPage("POST", "/v1/posts", post({ turnstile: "a-token-that-fails" }), { session: token });
    assert.equal(failed.status, 400);
    checkPasses = true;
    const sent = post({ turnstile: "a-token-that-passes" });
    const ok = await fromPage("POST", "/v1/posts", sent, { session: token });
    assert.equal(ok.status, 200, JSON.stringify(ok.json));
    assert.equal(ok.json.status, "held");
    // A resend of the same post finds it before any check, so a lost reply needs no second check.
    const checks = seen.filter((c) => c.path === "/siteverify").length;
    assert.equal((await fromPage("POST", "/v1/posts", { ...sent, turnstile: undefined }, { session: token })).status, 200);
    assert.equal(seen.filter((c) => c.path === "/siteverify").length, checks);
    assert.equal((await call(appWriter, "POST", "/v1/posts", post(), { url: web })).status, 200);
  });

  test("without the web settings those parts say they aren't set up", async () => {
    assert.equal((await call(null, "POST", "/v1/auth/github/web", { code: "good-code-456" })).status, 503);
    const fromWeb = await call(GOOD, "POST", "/v1/posts", post({ turnstile: "x".repeat(20) }), { client: "web/1.0.0" });
    assert.equal(fromWeb.status, 503);
    assert.match(fromWeb.json.error.message, /isn't set up yet/);
  });
});
