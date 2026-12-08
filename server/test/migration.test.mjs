// Migration 0006 on a database that already has people and what they did. Every row must survive: dropping or rebuilding `users`
// would fire question_flags' ON DELETE CASCADE and delete the flags without a word.
//   node --test server/test/*.test.mjs
import assert from "node:assert/strict";
import { readdirSync, readFileSync } from "node:fs";
import { DatabaseSync } from "node:sqlite";
import { test } from "node:test";
import { fileURLToPath } from "node:url";

const DIR = fileURLToPath(new URL("../migrations/", import.meta.url));
const migrations = readdirSync(DIR).filter((f) => f.endsWith(".sql")).sort();
const apply = (db, files) => files.forEach((f) => db.exec(readFileSync(DIR + f, "utf8")));

test("0006 keeps every row, and an existing GitHub account is found by its login", () => {
  const db = new DatabaseSync(":memory:");
  db.exec("PRAGMA foreign_keys = ON");
  apply(db, migrations.filter((f) => f < "0006"));
  db.exec(`
    INSERT INTO users (github_hash, github_since, created_at) VALUES ('hash-a', '2015-01-01', '2026-03-04 10:00:00'), ('hash-b', '2024-05-05', '2026-04-04 10:00:00');
    UPDATE users SET banned = 1 WHERE id = 2;
    INSERT INTO posts (client_id, user_id, company_id, interviewed_on) VALUES ('c1', 1, 'acme', '2026-10'), ('c2', 2, 'acme', '2026-10');
    INSERT INTO post_rounds VALUES (1, 1, 'loop', 'dsa', 45, NULL);
    INSERT INTO question_requests (client_key, user_id, title) VALUES ('k1', 1, 'Design a pastebin');
    INSERT INTO post_questions VALUES (1, 1, 0, 'two-sum', NULL, NULL), (1, 1, 1, NULL, 1, NULL);
    INSERT INTO taps (user_id, month, question_id, company_id) VALUES (1, '2026-10', 'two-sum', 'acme');
    INSERT INTO votes (post_id, user_id) VALUES (2, 1);
    INSERT INTO post_flags (post_id, user_id, reason) VALUES (1, 2, 'spam');
    INSERT INTO question_flags (client_id, user_id, question_id, kind, note) VALUES ('f1', 1, 'two-sum', 'statement', 'v1.a.b.c');
    INSERT INTO flag_days VALUES ('2026-11-01', 3);
  `);
  const tables = ["users", "posts", "post_rounds", "post_questions", "question_requests", "taps", "votes", "post_flags", "question_flags", "flag_days"];
  const snapshot = () => Object.fromEntries(tables.map((t) => [t, db.prepare(`SELECT * FROM ${t} ORDER BY 1, 2`).all().map((r) => { const { github_hash, github_since, ...rest } = r; return rest; })]));
  const before = snapshot();
  assert.ok(Object.values(before).every((rows) => rows.length > 0));

  apply(db, ["0006_logins.sql"]);

  assert.deepEqual(snapshot(), before, "no row of any table changed or went");
  assert.deepEqual(db.prepare("PRAGMA foreign_key_check").all(), []);
  // The sign-in finds the account by the same hash it kept, so a returning GitHub person lands on the same account.
  const find = db.prepare("SELECT user_id FROM logins WHERE kind = ? AND hash = ?");
  assert.equal(find.get("github", "hash-a").user_id, 1);
  assert.equal(find.get("github", "hash-b").user_id, 2);
  assert.equal(db.prepare("SELECT created_at FROM logins WHERE hash = 'hash-a'").get().created_at, "2026-03-04 10:00:00");
  // New accounts are made as the Worker makes them: a Google-only one needs no GitHub hash, and a second one doesn't clash.
  const make = "INSERT INTO users (github_hash) VALUES ('none-' || hex(randomblob(16)))";
  db.exec(make);
  db.exec(make);
  assert.equal(db.prepare("SELECT COUNT(*) AS n FROM users").get().n, 4);
  // The triggers from 0004 and 0005 still fire on the same table: a ban bumps updated_at and recounts what the person voted on and
  // flagged, and an unban puts it back. Old timestamps first, so a bump can't be mistaken for the setup.
  db.exec("UPDATE users SET updated_at = '2020-01-01 00:00:00'; UPDATE posts SET updated_at = '2020-01-01 00:00:00'");
  db.exec("UPDATE posts SET status = 'live', helpful = 1 WHERE id = 2; UPDATE posts SET status = 'live', flags = 1 WHERE id = 1");
  db.exec("UPDATE posts SET updated_at = '2020-01-01 00:00:00'");
  const post = (id) => db.prepare("SELECT helpful, flags, updated_at FROM posts WHERE id = ?").get(id);
  const touched = (id) => db.prepare("SELECT updated_at > '2025-01-01' AS moved FROM users WHERE id = ?").get(id).moved;
  db.exec("UPDATE users SET banned = 1 WHERE id = 1");   // user 1 voted on post 2
  assert.equal(touched(1), 1);
  assert.equal(post(2).helpful, 0, "a banned person's vote no longer counts");
  assert.ok(post(2).updated_at > "2025-01-01");
  db.exec("UPDATE users SET updated_at = '2020-01-01 00:00:00' WHERE id = 1");
  db.exec("UPDATE users SET banned = 0 WHERE id = 1");
  assert.equal(touched(1), 1);
  assert.equal(post(2).helpful, 1, "unbanned, the vote counts again");
  // User 2 is banned from the start; unbanning them brings back their flag on post 1.
  db.exec("UPDATE users SET updated_at = '2020-01-01 00:00:00' WHERE id = 2");
  db.exec("UPDATE users SET banned = 0 WHERE id = 2");
  assert.equal(touched(2), 1);
  assert.equal(post(1).flags, 1, "the flag of an unbanned person counts");
  db.exec("UPDATE users SET banned = 1 WHERE id = 2");
  assert.equal(post(1).flags, 0);
  // A change that isn't to `banned` doesn't fire it.
  db.exec("UPDATE users SET updated_at = '2020-01-01 00:00:00' WHERE id = 2");
  db.exec("UPDATE users SET banned = 1 WHERE id = 2");
  assert.equal(touched(2), 0);
});
