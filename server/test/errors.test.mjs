// How the Worker answers when D1 itself fails. No wrangler: the database is a stand-in that throws what Cloudflare's says.
//   node --test server/test/*.test.mjs
import assert from "node:assert/strict";
import { test } from "node:test";
import worker, { keyFreshness, makeKeyCache } from "../src/index.js";

const failing = (message) => ({ DB: { prepare: () => ({ bind: () => ({ run: () => { throw new Error(message); } }) }) } });
const call = (env) => worker.fetch(new Request("https://x.invalid/v1/recovery-reports", { method: "POST", headers: { "OpenGrind-Client": "mac/1.0.0" }, body: JSON.stringify({ step: "open" }) }), env);

test("the daily row limit is a 503 that waits until midnight UTC", async () => {
  const answer = await call(failing("D1_ERROR: Your account has exceeded D1's free tier daily row write limit. Retry after midnight UTC."));
  assert.equal(answer.status, 503);
  assert.equal((await answer.json()).error.code, "unavailable");
  const wait = Number(answer.headers.get("Retry-After"));
  assert.ok(wait > 30 && wait <= 86_400, `${wait}`);
  assert.equal((await call(failing("exceeded D1's free tier daily row read limit"))).status, 503);
});

test("trouble that passes by itself is a 503 with a short wait", async () => {
  for (const said of ["D1_ERROR: Exceeded CPU time limit", "D1 DB reset because its code was updated", "D1 DB is overloaded", "D1_ERROR: response size exceeded", "Network connection lost"]) {
    const answer = await call(failing(said));
    assert.equal(answer.status, 503, said);
    assert.equal(answer.headers.get("Retry-After"), "30", said);
  }
});

test("a failed check or any other bug is a 500 with a text that says nothing", async () => {
  for (const said of ["D1_ERROR: CHECK constraint failed: stage", "D1_ERROR: no such column: x", "boom"]) {
    const answer = await call(failing(said));
    assert.equal(answer.status, 500, said);
    const body = await answer.json();
    assert.equal(body.error.message, "Something went wrong on our side.");
    assert.equal(answer.headers.get("Retry-After"), null);
  }
});

test("a missing secret says nothing about which", async () => {
  const answer = await worker.fetch(new Request("https://x.invalid/v1/me", { headers: { "OpenGrind-Client": "mac/1.0.0", Authorization: "Bearer a.b" } }), { DB: {} });
  assert.equal(answer.status, 500);
  assert.equal((await answer.json()).error.message, "Something went wrong on our side.");
});

test("a key set is kept for its max-age less the Age it already had, and not at all when told not to", () => {
  assert.equal(keyFreshness("public, max-age=3600", null), 3600);
  assert.equal(keyFreshness("public, max-age=3600", "600"), 3000);
  assert.equal(keyFreshness("max-age=100", "500"), 0);
  assert.equal(keyFreshness("public, max-age=0", null), 0);
  assert.equal(keyFreshness("no-store, max-age=3600", null), 0);
  assert.equal(keyFreshness("no-cache", null), 0);
  assert.equal(keyFreshness("public", null), 0);
  assert.equal(keyFreshness(null, null), 0);
  assert.equal(keyFreshness("s-max-age=3600", null), 0);
});

test("the key cache: one fetch for a flood of unknown ids, and the cooldown holds after a failure", async () => {
  let time = 1_000_000, fetches = 0, failing = false, served = new Map([["k1", { kid: "k1" }]]);
  const wait = () => new Promise((resolve) => setTimeout(resolve, 5));
  const load = async () => {
    fetches++;
    await wait();
    if (failing) throw new Error("upstream down");
    return { byKid: served, seconds: 100 };
  };
  const cache = makeKeyCache({ now: () => time, cooldown: 30_000 });
  assert.deepEqual(await cache.get("k1", load), { kid: "k1" });
  assert.equal(fetches, 1);
  // 20 forged ids at once, after the cooldown: one fetch between them.
  time += 31_000;
  assert.deepEqual(await Promise.all(Array.from({ length: 20 }, (_, i) => cache.get(`forged-${i}`, load))), Array(20).fill(undefined));
  assert.equal(fetches, 2);
  // Another within the cooldown: none.
  time += 1000;
  assert.equal(await cache.get("forged-x", load), undefined);
  assert.equal(fetches, 2);
  // A new key is picked up by an unknown id once the cooldown has passed, and by expiry after that.
  served = new Map([["k1", { kid: "k1" }], ["k2", { kid: "k2" }]]);
  time += 31_000;
  assert.deepEqual(await cache.get("k2", load), { kid: "k2" });
  assert.equal(fetches, 3);
  // Expiry with the upstream down: one failed attempt, and no more within the cooldown, however many ask.
  time += 101_000;
  failing = true;
  const results = await Promise.allSettled(Array.from({ length: 10 }, () => cache.get("k1", load)));
  assert.equal(fetches, 4, "the ten shared one attempt");
  assert.ok(results.every((r) => r.status === "rejected"));
  time += 1000;
  assert.equal(await cache.get("k1", load), undefined, "no key is trusted past its lifetime");
  assert.equal(fetches, 4, "no attempt inside the cooldown");
  time += 31_000;
  failing = false;
  assert.deepEqual(await cache.get("k1", load), { kid: "k1" });
  assert.equal(fetches, 5);
});

test("matching with no model key is a 503 that says to wait, and nothing is stored or counted", async () => {
  const encode = new TextEncoder();
  const b64url = (bytes) => btoa(String.fromCharCode(...new Uint8Array(bytes))).replace(/\+/g, "-").replace(/\//g, "_").replace(/=+$/, "");
  const payload = b64url(encode.encode(JSON.stringify({ u: 1, exp: Date.now() + 60_000 })));
  const hmac = await crypto.subtle.importKey("raw", encode.encode("key"), { name: "HMAC", hash: "SHA-256" }, false, ["sign"]);
  const token = `${payload}.${b64url(await crypto.subtle.sign("HMAC", hmac, encode.encode(payload)))}`;
  const writes = [];
  const statement = (sql) => {
    const read = async () => (/FROM users/.test(sql) ? { id: 1, banned: 0 } : /COUNT/.test(sql) ? { n: 0 } : null);
    return { bind: () => ({ first: read, run: async () => writes.push(sql) }), first: read };
  };
  const env = { SESSION_KEY: "key", DB: { prepare: statement } };
  const answer = await worker.fetch(new Request("https://x.invalid/v1/match", { method: "POST", headers: { "OpenGrind-Client": "mac/1.0.0", Authorization: `Bearer ${token}` },
    body: JSON.stringify({ text: "the cache one", shortlist: [{ id: "lru-cache", title: "LRU Cache" }] }) }), env);
  assert.equal(answer.status, 503);
  assert.equal((await answer.json()).error.code, "unavailable");
  assert.equal(answer.headers.get("Retry-After"), "30");
  assert.deepEqual(writes, []);
});
