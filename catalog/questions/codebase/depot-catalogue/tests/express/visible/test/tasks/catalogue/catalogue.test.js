// The catalogue over HTTP, against the seed data in the README. Managers add and change products; anyone reads the
// categories and the products. Kitchen (1) has the mug, the kettle and the oak cutting board (3); Desk (2) the lamp,
// the notebook and the pen; Outdoor (3) the bottle (7), the tent (8) and the lantern (9), which is no longer sold.
// The clock is fixed at Monday 15 March 2027, 09:00 UTC.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/depot');
const { manager, customer, putProduct, order } = require('./helpers');

test('a category with nothing on sale stays in the menu', async () => {
  const client = testClient();
  const token = await manager(client);
  assert.equal((await putProduct(client, token, 7, 'Steel water bottle', 1, 1500, true)).statusCode, 200);
  assert.equal((await putProduct(client, token, 8, 'Two-person tent', 1, 12900, true)).statusCode, 200);
  const response = await client.get('/api/categories');
  assert.equal(response.statusCode, 200);
  const categories = response.json();
  assert.equal(categories.length, 3);
  assert.equal(categories[1].name, 'Kitchen');
  assert.equal(categories[1].productCount, 5);
  assert.equal(categories[2].name, 'Outdoor');
  assert.equal(categories[2].productCount, 0);
});

test('taking a product off sale hides it from the shop', async () => {
  const client = testClient();
  const response = await putProduct(client, await manager(client), 3, 'Oak cutting board', 1, 2450, false);
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().active, false);
  assert.equal((await client.get('/api/products?category=1')).json().total, 2);
});

test('adding a product answers created', async () => {
  const client = testClient();
  const response = await client.post('/api/products',
    { sku: 'KIT-TPT-04', name: 'Teapot', categoryId: 1, priceCents: 2800 }, await manager(client));
  assert.equal(response.statusCode, 201);
  assert.equal(response.json().sku, 'KIT-TPT-04');
  assert.equal(response.json().available, 0);
});

test('a new price applies to new orders only', async () => {
  const client = testClient();
  const token = await manager(client);
  assert.equal((await putProduct(client, token, 1, 'Stoneware mug', 1, 1300, true)).statusCode, 200);
  assert.equal((await client.get('/api/orders/9', token)).json().lines[0].unitPriceCents, 1200);
  const response = await order(client, await customer(client), 1, 1);
  assert.equal(response.statusCode, 201);
  assert.equal(response.json().lines[0].unitPriceCents, 1300);
});

test('a taken sku is a conflict', async () => {
  const client = testClient();
  const response = await client.post('/api/products',
    { sku: 'KIT-MUG-01', name: 'Another mug', categoryId: 1, priceCents: 900 }, await manager(client));
  assert.equal(response.statusCode, 409);
});

test('customers cannot edit products', async () => {
  const client = testClient();
  const response = await putProduct(client, await customer(client), 1, 'Stoneware mug', 1, 100, true);
  assert.equal(response.statusCode, 403);
});
