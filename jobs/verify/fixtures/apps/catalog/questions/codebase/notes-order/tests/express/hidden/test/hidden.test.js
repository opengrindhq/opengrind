const test = require('node:test');
const assert = require('node:assert');
const { makeApp } = require('../src/app');
const { inject } = require('./inject');

test('rejects a blank title', async () => {
  const res = await inject(makeApp(), 'POST', '/api/notes', { title: '   ' });
  assert.strictEqual(res.status, 400);
});

test('keeps the title trimmed', async () => {
  const res = await inject(makeApp(), 'POST', '/api/notes', { title: '  Plan ' });
  assert.strictEqual(res.body.title, 'Plan');
});

test('archiving an unknown note is not found', async () => {
  const res = await inject(makeApp(), 'POST', '/api/notes/99/archive');
  assert.strictEqual(res.status, 404);
});
