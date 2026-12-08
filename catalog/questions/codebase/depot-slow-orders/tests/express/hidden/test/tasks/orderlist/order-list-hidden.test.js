// More cases of the orders lists, against the seed data in the README. The seed has sixteen orders, D-1001 to
// D-1016; newest first they start D-1013, D-1014, D-1016.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/depot');
const { manager, read, queriesFor } = require('./helpers');

test('a small page and a large page take the same queries', async () => {
  const client = testClient();
  const token = await manager(client);
  const large = await queriesFor(client, token, '/api/orders?size=12');
  const small = await queriesFor(client, token, '/api/orders?page=8&size=2');
  assert.equal(large, small, 'queries for 12 orders, against 2');
});

test('a customers own list takes a handful of queries', async () => {
  const client = testClient();
  const token = await client.login('june.park@mail.test', 'customer-pass-1');
  const queries = await queriesFor(client, token, '/api/orders/mine');
  assert.ok(queries <= 6, `the list took ${queries} queries`);
});

test('every orders item count matches its lines', async () => {
  const client = testClient();
  for (const order of (await read(client, await manager(client), '/api/orders?size=20')).items) {
    assert.equal(order.itemCount, order.lines.reduce((n, l) => n + l.quantity, 0), order.number);
  }
});

test('a customers own orders count their units', async () => {
  const client = testClient();
  const token = await client.login('june.park@mail.test', 'customer-pass-1');
  const [first] = (await read(client, token, '/api/orders/mine')).items;
  assert.equal(first.number, 'D-1013');
  assert.equal(first.itemCount, 2);
});

test('the second page carries on from the first', async () => {
  const client = testClient();
  const page = await read(client, await manager(client), '/api/orders?page=2&size=5');
  assert.equal(page.page, 2);
  assert.equal(page.items.length, 5);
  assert.equal(page.items[0].number, 'D-1008');
});

test('a page past the end is empty', async () => {
  const client = testClient();
  const page = await read(client, await manager(client), '/api/orders?page=5&size=5');
  assert.equal(page.total, 16);
  assert.deepEqual(page.items, []);
});

test('pickers can read the list', async () => {
  const client = testClient();
  const token = await client.login('lena.brandt@depot.test', 'picker-pass-1');
  const page = await read(client, token, '/api/orders?status=PICKED');
  assert.equal(page.total, 1);
  assert.equal(page.items[0].number, 'D-1007');
});
