// The warehouse's orders list over HTTP, against the seed data in the README. The seed has sixteen orders, D-1001 to
// D-1016; newest first they start D-1013, D-1014, D-1016.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/depot');
const { manager, read, queriesFor } = require('./helpers');

test('a page of twelve orders takes a handful of queries', async () => {
  const client = testClient();
  const token = await manager(client);
  const queries = await queriesFor(client, token, '/api/orders?size=12');
  assert.ok(queries <= 6, `a page of 12 orders took ${queries} queries`);
});

test('an orders item count adds up its units', async () => {
  const client = testClient();
  const { items } = await read(client, await manager(client), '/api/orders?status=PAID');
  assert.equal(items[2].number, 'D-1009');
  assert.equal(items[2].itemCount, 4);
});

test('the orders list is newest first', async () => {
  const client = testClient();
  const page = await read(client, await manager(client), '/api/orders?size=3');
  assert.equal(page.total, 16);
  assert.deepEqual(page.items.map((o) => o.number), ['D-1013', 'D-1014', 'D-1016']);
});

test('each order in the list shows its lines', async () => {
  const client = testClient();
  const [first] = (await read(client, await manager(client), '/api/orders?page=4&size=4')).items;
  assert.equal(first.number, 'D-1003');
  assert.equal(first.customerName, 'Aisha Bello');
  assert.equal(first.totalCents, 6900);
  assert.deepEqual(first.lines, [{ sku: 'KIT-MUG-01', quantity: 3 }, { sku: 'KIT-KTL-02', quantity: 1 }]);
});

test('filtering by status lists only those orders', async () => {
  const client = testClient();
  const page = await read(client, await manager(client), '/api/orders?status=PAID');
  assert.equal(page.total, 4);
  assert.equal(page.items[0].number, 'D-1016');
  assert.equal(page.items[3].number, 'D-1008');
});

test('customers cannot read the orders list', async () => {
  const client = testClient();
  const response = await client.get('/api/orders', await client.login('june.park@mail.test', 'customer-pass-1'));
  assert.equal(response.statusCode, 403);
});
