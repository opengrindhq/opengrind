// More searches, categories and pages, against the seed data in the README.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/depot');
const { read, names, queriesFor } = require('./helpers');

test('a sku search total matches its items', async () => {
  const page = await read(testClient(), '/api/products?q=KIT-&size=2');
  assert.equal(page.total, 3);
  assert.deepEqual(names(page), ['Kettle, 1.5 litres', 'Oak cutting board']);
});

test('the second page of a category carries on', async () => {
  const page = await read(testClient(), '/api/products?category=1&size=1&page=2');
  assert.equal(page.total, 3);
  assert.deepEqual(names(page), ['Oak cutting board']);
});

test('a category search counts only that category', async () => {
  const page = await read(testClient(), '/api/products?category=3&q=te&size=1');
  assert.equal(page.total, 2);
  assert.deepEqual(names(page), ['Steel water bottle']);
});

test('a searched product shows how many are left', async () => {
  const { items } = await read(testClient(), '/api/products?q=tent');
  assert.equal(items.length, 1);
  assert.equal(items[0].available, 1);
});

test('a kitchen page shows each products own stock', async () => {
  const { items } = await read(testClient(), '/api/products?category=1');
  assert.deepEqual(items.map((item) => item.available), [7, 10, 36]);
});

test('a name search ignores case', async () => {
  assert.deepEqual(names(await read(testClient(), '/api/products?q=MUG')), ['Stoneware mug']);
});

test('a page past the end is empty', async () => {
  const page = await read(testClient(), '/api/products?page=3&size=4');
  assert.equal(page.total, 8);
  assert.deepEqual(page.items, []);
});

test('a page of products takes a handful of queries', async () => {
  assert.ok(await queriesFor(testClient(), '/api/products?size=20') <= 5);
});
