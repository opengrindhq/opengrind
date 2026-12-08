// Holds, payment and cancelling over HTTP, against the seed data in the README. D-1009 (id 9) is June's paid order of
// four mugs held on A-01; D-1013 (id 13) is June's, reserved until 09:20; D-1014 (id 14) is Marco's, reserved until
// 08:30; D-1007 (id 7) is Aisha's, picked. The clock is fixed at Monday 15 March 2027, 09:00 UTC.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/depot');
const { admin, customer, pay, cancel, statusOf, todaysSales, shelves } = require('./helpers');

test('release now expires holds that ran out', async () => {
  const client = testClient();
  const response = await client.post('/api/admin/reservations/release', undefined, await admin(client));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().released, 1);
  assert.equal(await statusOf(client, 14), 'EXPIRED');
});

test('a hold that ran out cannot be paid', async () => {
  const client = testClient();
  const response = await pay(client, await customer(client, 'marco.diaz@mail.test'), 14);
  assert.equal(response.statusCode, 409);
  assert.equal(await statusOf(client, 14), 'RESERVED');
});

test('cancelling a paid order refunds it', async () => {
  const client = testClient();
  const response = await cancel(client, await customer(client, 'june.park@mail.test'), 9);
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().status, 'CANCELLED');
  assert.equal((await todaysSales(client)).refundsCents, 5295);
});

test('cancelling frees the held stock', async () => {
  const client = testClient();
  assert.equal((await cancel(client, await customer(client, 'june.park@mail.test'), 9)).statusCode, 200);
  const mugs = await shelves(client, 1);
  assert.equal(mugs[0].locationCode, 'A-01');
  assert.equal(mugs[0].onHand, 30);
  assert.equal(mugs[0].reserved, 0);
});

test('a hold still running can be paid', async () => {
  const client = testClient();
  const response = await pay(client, await customer(client, 'june.park@mail.test'), 13);
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().status, 'PAID');
});

test('a picked order cannot be cancelled', async () => {
  const client = testClient();
  const response = await cancel(client, await customer(client, 'aisha.bello@mail.test'), 7);
  assert.equal(response.statusCode, 409);
});
