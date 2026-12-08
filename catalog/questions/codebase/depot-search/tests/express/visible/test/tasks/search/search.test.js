// The shop window's product list over HTTP, against the seed data in the README. Anyone may read it, so these tests
// send no token. Eight products are on sale: three in Kitchen (1), three in Desk (2) and two in Outdoor (3); the
// camping lantern is no longer sold. The clock is fixed at Monday 15 March 2027, 09:00 UTC.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/depot');
const { read, names } = require('./helpers');

test('a partial sku finds its products', async () => {
  const page = await read(testClient(), '/api/products?q=KIT-');
  assert.deepEqual(names(page), ['Kettle, 1.5 litres', 'Oak cutting board', 'Stoneware mug']);
});

test('a sku search ignores case', async () => {
  const page = await read(testClient(), '/api/products?q=dsk-lmp');
  assert.equal(page.items.length, 1);
  assert.equal(page.items[0].sku, 'DSK-LMP-01');
});

test('a category page counts only that category', async () => {
  const page = await read(testClient(), '/api/products?category=2&size=2');
  assert.equal(page.total, 3);
  assert.deepEqual(names(page), ['Desk lamp', 'Dot-grid notebook']);
});

test('each product shows how many are left', async () => {
  const { items } = await read(testClient(), '/api/products');
  assert.equal(items[0].name, 'Desk lamp');
  assert.equal(items[0].available, 1);
  assert.equal(items[1].available, 47);
  assert.equal(items[2].available, 12);
});

test('the products are listed by name', async () => {
  const page = await read(testClient(), '/api/products');
  assert.equal(page.total, 8);
  assert.deepEqual(names(page).slice(0, 3), ['Desk lamp', 'Dot-grid notebook', 'Fountain pen']);
});

test('a product no longer sold is not listed', async () => {
  const page = await read(testClient(), '/api/products?q=lantern');
  assert.equal(page.total, 0);
  assert.deepEqual(page.items, []);
});
