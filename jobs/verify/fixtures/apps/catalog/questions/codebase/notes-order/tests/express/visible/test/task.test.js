const test = require('node:test');
const assert = require('node:assert');
const { makeApp } = require('../src/app');
const { inject } = require('./inject');

test('creates a note', async () => {
  const res = await inject(makeApp(), 'POST', '/api/notes', { title: 'Plan' });
  assert.strictEqual(res.status, 201);
  assert.strictEqual(res.body.title, 'Plan');
});

test('lists notes newest first', async () => {
  const app = makeApp();
  await inject(app, 'POST', '/api/notes', { title: 'first' });
  await inject(app, 'POST', '/api/notes', { title: 'second' });
  const res = await inject(app, 'GET', '/api/notes');
  assert.strictEqual(res.body[0].title, 'second');
});

test('rejects an empty title', async () => {
  const res = await inject(makeApp(), 'POST', '/api/notes', { title: '' });
  assert.strictEqual(res.status, 400);
});

test('archives a note', async () => {
  const app = makeApp();
  await inject(app, 'POST', '/api/notes', { title: 'old' });
  const res = await inject(app, 'POST', '/api/notes/1/archive');
  assert.strictEqual(res.status, 200);
  assert.strictEqual(res.body.archived, true);
});
