// The privacy policy is a static page the Worker's assets serve at /privacy (public/privacy.html). No wrangler: the page and the
// config that serves it are read as files.
//   node --test server/test/*.test.mjs
import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { test } from "node:test";

const here = (path) => new URL(path, import.meta.url);
const page = readFileSync(here("../public/privacy.html"), "utf8");

test("the page is served from the Worker's assets, so no route changes", () => {
  const config = readFileSync(here("../wrangler.jsonc"), "utf8");
  assert.match(config, /"assets":\s*\{\s*"directory":\s*"\.\/public"/);
  assert.match(readFileSync(here("../public/_headers"), "utf8"), /^\/privacy\n/);
});

test("the page links to no other site and loads nothing from outside", () => {
  assert.doesNotMatch(page, /https?:\/\//i);
  assert.doesNotMatch(page, /<script|<img|<link|<iframe|src=|href=/i);
});

test("the page has a title, a date, light and dark colours, and a phone-width viewport", () => {
  assert.match(page, /<title>OpenGrind privacy policy<\/title>/);
  assert.match(page, /Effective 11 December 2026/);
  assert.match(page, /prefers-color-scheme: dark/);
  assert.match(page, /name="viewport"/);
});

test("the page says what the app and the server really keep", () => {
  for (const said of ["not uploaded", "salted hash", "Cloudflare", "Anthropic", "Dodo Payments", "Google", "GitHub", "under 13", "Delete your account", "human check", "opengrind.dev"]) {
    assert.ok(page.includes(said), said);
  }
});
