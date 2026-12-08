// More hold, payment and cancelling cases, against the seed data in the README. The clock is fixed at Monday
// 15 March 2027, 09:00 UTC.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/depot');
const { admin, manager, customer, placeOrder, pay, cancel, statusOf, todaysSales, shelves } = require('./helpers');

test('the release count is the orders it expired', async () => {
  const client = testClient();
  const fresh = await placeOrder(client, await customer(client, 'tom.weber@mail.test'), [6, 1]);
  const response = await client.post('/api/admin/reservations/release', undefined, await admin(client));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().released, 1);
  assert.equal(await statusOf(client, fresh), 'RESERVED');
  assert.equal(await statusOf(client, 13), 'RESERVED');
});

test('a refused payment is not in the days sales', async () => {
  const client = testClient();
  await pay(client, await customer(client, 'marco.diaz@mail.test'), 14);
  const sales = await todaysSales(client);
  assert.equal(sales.orders, 0);
  assert.equal(sales.revenueCents, 0);
});

test('a manager cancels a paid order and it is refunded', async () => {
  const client = testClient();
  const response = await cancel(client, await manager(client), 10);
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().status, 'CANCELLED');
  assert.equal((await todaysSales(client)).refundsCents, 3495);
});

test('cancelling an unpaid order refunds nothing', async () => {
  const client = testClient();
  assert.equal((await cancel(client, await customer(client, 'june.park@mail.test'), 13)).statusCode, 200);
  assert.equal((await todaysSales(client)).refundsCents, 0);
  assert.equal((await client.get('/api/products/4')).json().available, 3);
});

test('a split hold is freed from both shelves', async () => {
  const client = testClient();
  const token = await customer(client, 'aisha.bello@mail.test');
  const id = await placeOrder(client, token, [3, 7]);
  assert.equal((await cancel(client, token, id)).statusCode, 200);
  const boards = await shelves(client, 3);
  assert.deepEqual(boards.map((s) => [s.locationCode, s.onHand, s.reserved]), [['B-02', 4, 0], ['C-01', 6, 0]]);
});

test('release now leaves running holds alone', async () => {
  const client = testClient();
  await client.post('/api/admin/reservations/release', undefined, await admin(client));
  const response = await client.get('/api/orders/13', await manager(client));
  assert.equal(response.json().status, 'RESERVED');
  assert.equal(response.json().reservedUntil, '2027-03-15T09:20:00Z');
});

test('a new orders hold can be paid at once', async () => {
  const client = testClient();
  const token = await customer(client, 'tom.weber@mail.test');
  const id = await placeOrder(client, token, [5, 2]);
  const response = await pay(client, token, id);
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().status, 'PAID');
});

test('a customer cannot cancel another customers order', async () => {
  const client = testClient();
  const response = await cancel(client, await customer(client, 'marco.diaz@mail.test'), 9);
  assert.equal(response.statusCode, 403);
  assert.equal(await statusOf(client, 9), 'PAID');
});
