// Stock corrections and the stock list over HTTP, against the seed data in the README. Products: 1 mug, 2 kettle,
// 3 cutting board, 4 desk lamp, 5 notebook, 6 pen. Locations: 1 A-01, 2 A-02, 3 B-01, 4 B-02, 5 C-01. The clock is
// fixed at Monday 15 March 2027, 09:00 UTC.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/depot');
const { manager, picker, correct, wholeList } = require('./helpers');

test('found stock is added to the shelf', async () => {
  const client = testClient();
  const response = await correct(client, await manager(client), 5, 3, 5);
  assert.equal(response.statusCode, 201);
  assert.equal(response.json().onHand, 55);
  assert.equal(response.json().reserved, 3);
  assert.equal(response.json().available, 52);
});

test('a correction cannot leave less than is held', async () => {
  const client = testClient();
  const response = await correct(client, await manager(client), 4, 2, -2);
  assert.equal(response.statusCode, 409);
  assert.equal(response.json().error, 'only 1 of DSK-LMP-01 on A-02 are not held for orders');
});

test('one products stock lists only its shelves', async () => {
  const client = testClient();
  const response = await client.get('/api/stock?productId=3', await manager(client));
  assert.equal(response.statusCode, 200);
  assert.deepEqual(response.json().map((s) => [s.sku, s.locationCode]), [['KIT-BRD-03', 'B-02'], ['KIT-BRD-03', 'C-01']]);
});

test('a new shelf is created for found stock', async () => {
  const client = testClient();
  const response = await correct(client, await manager(client), 6, 3, 4);
  assert.equal(response.statusCode, 201);
  assert.equal(response.json().locationCode, 'B-01');
  assert.equal(response.json().onHand, 4);
  assert.equal(response.json().reserved, 0);
});

test('a picker cannot correct stock', async () => {
  const client = testClient();
  const response = await correct(client, await picker(client), 5, 3, 5);
  assert.equal(response.statusCode, 403);
});

test('the whole stock list is by sku then shelf', async () => {
  const client = testClient();
  const shelves = await wholeList(client);
  assert.equal(shelves.length, 11);
  assert.equal(shelves[0].sku, 'DSK-LMP-01');
  assert.equal(shelves[0].locationCode, 'A-02');
});
