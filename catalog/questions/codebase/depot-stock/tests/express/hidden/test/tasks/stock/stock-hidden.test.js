// More stock corrections and stock lists, against the seed data in the README. The clock is fixed at Monday
// 15 March 2027, 09:00 UTC.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/depot');
const { manager, correct, wholeList } = require('./helpers');

test('a write off is taken off the shelf', async () => {
  const client = testClient();
  const response = await correct(client, await manager(client), 1, 1, -3);
  assert.equal(response.statusCode, 201);
  assert.equal(response.json().onHand, 27);
  assert.equal(response.json().available, 23);
});

test('writing off down to what is held is allowed', async () => {
  const client = testClient();
  const response = await correct(client, await manager(client), 4, 2, -1);
  assert.equal(response.statusCode, 201);
  assert.equal(response.json().onHand, 2);
  assert.equal(response.json().reserved, 2);
  assert.equal(response.json().available, 0);
});

test('the kettle held for a paid order cannot be written off', async () => {
  const client = testClient();
  const response = await correct(client, await manager(client), 2, 1, -8);
  assert.equal(response.statusCode, 409);
  const kettle = (await wholeList(client)).find((s) => s.sku === 'KIT-KTL-02');
  assert.equal(kettle.onHand, 8);
});

test('each shelf row names its product', async () => {
  const client = testClient();
  const response = await client.get('/api/stock?productId=1', await manager(client));
  assert.equal(response.statusCode, 200);
  assert.deepEqual(response.json().map((s) => [s.productId, s.sku, s.locationCode]),
    [[1, 'KIT-MUG-01', 'A-01'], [1, 'KIT-MUG-01', 'B-02']]);
});

test('a correction on an empty shelf cannot go below zero', async () => {
  const client = testClient();
  const response = await correct(client, await manager(client), 6, 3, -1);
  assert.equal(response.statusCode, 409);
});

test('an unknown product is a bad request', async () => {
  const client = testClient();
  const response = await correct(client, await manager(client), 99, 3, 5);
  assert.equal(response.statusCode, 400);
  assert.equal(response.json().error, 'productId: no product 99');
});

test('a zero correction is refused', async () => {
  const client = testClient();
  const response = await correct(client, await manager(client), 5, 3, 0);
  assert.equal(response.statusCode, 400);
  assert.equal(response.json().error, 'delta: must not be 0');
});
