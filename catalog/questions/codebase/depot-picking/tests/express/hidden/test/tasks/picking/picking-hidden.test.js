// More picking cases, against the seed data in the README. The clock is fixed at Monday 15 March 2027, 09:00 UTC.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/depot');
const { picker, manager, customer, placeAndPay, pick, ship, shelves, statusOf } = require('./helpers');

test('a customer cannot ship an order', async () => {
  const client = testClient();
  const response = await ship(client, await customer(client, 'aisha.bello@mail.test'), 7, 'standard', 'TRK-1007');
  assert.equal(response.statusCode, 403);
});

test('a shipment without a tracking code is refused', async () => {
  const client = testClient();
  const response = await client.post('/api/orders/7/ship', { carrier: 'standard' }, await picker(client));
  assert.equal(response.statusCode, 400);
});

test('a blank tracking code leaves the order picked', async () => {
  const client = testClient();
  const response = await ship(client, await picker(client), 7, 'standard', '   ');
  assert.equal(response.statusCode, 400);
  assert.equal(await statusOf(client, 7), 'PICKED');
});

test('a split order is taken off both shelves', async () => {
  const client = testClient();
  const id = await placeAndPay(client, await customer(client, 'aisha.bello@mail.test'), [3, 7]);
  assert.equal((await pick(client, await picker(client), id)).statusCode, 200);
  const boards = await shelves(client, 3);
  assert.deepEqual(boards.map((s) => [s.locationCode, s.onHand, s.reserved]), [['B-02', 0, 0], ['C-01', 3, 0]]);
});

test('a shipped order reads back its tracking code', async () => {
  const client = testClient();
  assert.equal((await ship(client, await picker(client), 7, 'express', 'TRK-7007')).statusCode, 200);
  const response = await client.get('/api/orders/7', await customer(client, 'aisha.bello@mail.test'));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().carrier, 'express');
  assert.equal(response.json().trackingCode, 'TRK-7007');
});

test('the queue shows who ordered and when they paid', async () => {
  const client = testClient();
  const response = await client.get('/api/picking/queue', await picker(client));
  assert.equal(response.statusCode, 200);
  const [first] = response.json();
  assert.equal(first.number, 'D-1008');
  assert.equal(first.customerName, 'Tom Weber');
  assert.equal(first.paidAt, '2027-03-12T14:05:00Z');
});

test('a manager reads the queue too', async () => {
  const client = testClient();
  const response = await client.get('/api/picking/queue', await manager(client));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().length, 4);
});
