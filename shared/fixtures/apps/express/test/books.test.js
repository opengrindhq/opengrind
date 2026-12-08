const { describe, it } = require('node:test');
const assert = require('node:assert/strict');
const inject = require('light-my-request');
const app = require('../src/app');

describe('books', () => {
  it('lists the seeded books', async () => {
    const res = await inject(app, { method: 'GET', url: '/books' });
    assert.equal(res.statusCode, 200);
    assert.equal(res.json().length, 2);
  });

  it('returns 404 for a missing book', async () => {
    const res = await inject(app, { method: 'GET', url: '/books/99' });
    assert.equal(res.statusCode, 404);
  });

  it('adds a book', async () => {
    const res = await inject(app, { method: 'POST', url: '/books', payload: { title: 'Small Hours', year: 2020 } });
    assert.equal(res.statusCode, 201);
    assert.equal(res.json().title, 'Small Hours');
  });

  // Fails on purpose: the runner's tests check that a failure is reported with its message, file and line.
  it('rejects a book with no title', async () => {
    const res = await inject(app, { method: 'POST', url: '/books', payload: { year: 2020 } });
    assert.equal(res.statusCode, 422);
  });
});
