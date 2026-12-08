// More products and categories, against the seed data in the README.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/depot');
const { manager, customer, putProduct, order } = require('./helpers');

test('an emptied desk category shows zero', async () => {
  const client = testClient();
  const token = await manager(client);
  assert.equal((await putProduct(client, token, 4, 'Desk lamp', 3, 3200, true)).statusCode, 200);
  assert.equal((await putProduct(client, token, 5, 'Dot-grid notebook', 3, 650, true)).statusCode, 200);
  assert.equal((await putProduct(client, token, 6, 'Fountain pen', 3, 1800, true)).statusCode, 200);
  const categories = (await client.get('/api/categories')).json();
  assert.equal(categories.length, 3);
  assert.equal(categories[0].name, 'Desk');
  assert.equal(categories[0].productCount, 0);
  assert.equal(categories[2].productCount, 5);
});

test('the categories count products on sale', async () => {
  const response = await testClient().get('/api/categories');
  assert.equal(response.statusCode, 200);
  assert.deepEqual(response.json().map((c) => [c.name, c.productCount]), [['Desk', 3], ['Kitchen', 3], ['Outdoor', 2]]);
});

test('putting a product back on sale lists it', async () => {
  const client = testClient();
  const response = await putProduct(client, await manager(client), 9, 'Camping lantern', 3, 2200, true);
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().active, true);
  assert.equal((await client.get('/api/products?q=lantern')).json().total, 1);
});

test('the category counts follow a product taken off sale', async () => {
  const client = testClient();
  assert.equal((await putProduct(client, await manager(client), 3, 'Oak cutting board', 1, 2450, false)).statusCode, 200);
  const kitchen = (await client.get('/api/categories')).json()[1];
  assert.equal(kitchen.name, 'Kitchen');
  assert.equal(kitchen.productCount, 2);
});

test('a product off sale cannot be ordered', async () => {
  const client = testClient();
  assert.equal((await putProduct(client, await manager(client), 6, 'Fountain pen', 2, 1800, false)).statusCode, 200);
  assert.equal((await order(client, await customer(client), 6, 1)).statusCode, 400);
});

test('a new product answers created with its category', async () => {
  const client = testClient();
  const response = await client.post('/api/products',
    { sku: 'DSK-RUL-04', name: 'Steel ruler', categoryId: 2, priceCents: 450 }, await manager(client));
  assert.equal(response.statusCode, 201);
  assert.equal(response.json().categoryName, 'Desk');
  assert.equal(response.json().active, true);
});

test('a product page shows its category and stock', async () => {
  const response = await testClient().get('/api/products/4');
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().categoryName, 'Desk');
  assert.equal(response.json().available, 1);
});

test('a product no longer sold still has a page', async () => {
  const response = await testClient().get('/api/products/9');
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().active, false);
  assert.equal(response.json().available, 1);
});

test('an unknown product page is not found', async () => {
  const response = await testClient().get('/api/products/99');
  assert.equal(response.statusCode, 404);
  assert.ok('error' in response.json());
});

test('a bad sku is refused', async () => {
  const client = testClient();
  const response = await client.post('/api/products',
    { sku: 'KIT-TEAPOT', name: 'Teapot', categoryId: 1, priceCents: 2800 }, await manager(client));
  assert.equal(response.statusCode, 400);
  assert.equal(response.json().error, 'sku: must look like KIT-MUG-01');
});

test('a new product can be read back', async () => {
  const client = testClient();
  const created = await client.post('/api/products',
    { sku: 'OUT-MAT-04', name: 'Sleeping mat', categoryId: 3, priceCents: 3400 }, await manager(client));
  const response = await client.get(`/api/products/${created.json().id}`);
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().name, 'Sleeping mat');
  assert.equal(response.json().categoryName, 'Outdoor');
});
