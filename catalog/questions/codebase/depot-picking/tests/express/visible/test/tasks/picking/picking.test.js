// The picking floor over HTTP, against the seed data in the README. D-1007 (id 7) is Aisha's, picked; D-1008 (id 8)
// is Tom's, paid, one kettle held on A-01; D-1009 (id 9) is June's, paid; D-1013 (id 13) is June's, reserved. Lena
// Brandt is a picker. Products: 2 kettle, 3 cutting board. The clock is fixed at Monday 15 March 2027, 09:00 UTC.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/depot');
const { picker, customer, placeAndPay, pick, ship, shelves, statusOf } = require('./helpers');

test('a customer cannot pick an order', async () => {
  const client = testClient();
  const response = await pick(client, await customer(client, 'june.park@mail.test'), 9);
  assert.equal(response.statusCode, 403);
});

test('a shipment needs a tracking code', async () => {
  const client = testClient();
  const response = await ship(client, await picker(client), 7, 'standard', '');
  assert.equal(response.statusCode, 400);
  assert.equal(await statusOf(client, 7), 'PICKED');
});

test('picking takes the units off the shelf', async () => {
  const client = testClient();
  assert.equal((await pick(client, await picker(client), 8)).statusCode, 200);
  const [kettles] = await shelves(client, 2);
  assert.equal(kettles.locationCode, 'A-01');
  assert.equal(kettles.onHand, 7);
  assert.equal(kettles.reserved, 0);
});

test('shipping records the carrier and tracking code', async () => {
  const client = testClient();
  const response = await ship(client, await picker(client), 7, 'standard', 'TRK-1007');
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().status, 'SHIPPED');
  assert.equal(response.json().carrier, 'standard');
  assert.equal(response.json().trackingCode, 'TRK-1007');
});

test('a picker picks a paid order', async () => {
  const client = testClient();
  const response = await pick(client, await picker(client), 9);
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().status, 'PICKED');
  assert.equal(response.json().pickedAt, '2027-03-15T09:00:00Z');
});

test('an unpaid order cannot be picked', async () => {
  const client = testClient();
  const response = await pick(client, await picker(client), 13);
  assert.equal(response.statusCode, 409);
});

test('a customers paid order goes all the way to shipped', async () => {
  const client = testClient();
  const id = await placeAndPay(client, await customer(client, 'tom.weber@mail.test'), [5, 2]);
  const token = await picker(client);
  assert.equal((await pick(client, token, id)).json().status, 'PICKED');
  assert.equal((await ship(client, token, id, 'standard', 'TRK-2001')).json().status, 'SHIPPED');
  assert.equal(await statusOf(client, id), 'SHIPPED');
});

test('the queue lists paid orders longest paid first', async () => {
  const client = testClient();
  const response = await client.get('/api/picking/queue', await picker(client));
  assert.equal(response.statusCode, 200);
  assert.deepEqual(response.json().map((t) => t.number), ['D-1008', 'D-1009', 'D-1010', 'D-1016']);
});

test('each ticket shows the shelf to pick from', async () => {
  const client = testClient();
  const response = await client.get('/api/picking/queue', await picker(client));
  assert.equal(response.statusCode, 200);
  const ticket = response.json().find((t) => t.number === 'D-1008');
  assert.equal(ticket.orderId, 8);
  assert.deepEqual(ticket.picks, [
    { lineId: 12, sku: 'KIT-KTL-02', name: 'Kettle, 1.5 litres', locationCode: 'A-01', quantity: 1 },
  ]);
});

test('a line held on two shelves has two picks', async () => {
  const client = testClient();
  const id = await placeAndPay(client, await customer(client, 'aisha.bello@mail.test'), [3, 7]);
  const response = await client.get('/api/picking/queue', await picker(client));
  assert.equal(response.statusCode, 200);
  const ticket = response.json().find((t) => t.orderId === id);
  assert.deepEqual(ticket.picks.map((p) => [p.locationCode, p.quantity]), [['B-02', 4], ['C-01', 3]]);
});

test('a picked order leaves the queue', async () => {
  const client = testClient();
  const token = await picker(client);
  assert.equal((await pick(client, token, 8)).statusCode, 200);
  const response = await client.get('/api/picking/queue', token);
  assert.equal(response.statusCode, 200);
  assert.deepEqual(response.json().map((t) => t.number), ['D-1009', 'D-1010', 'D-1016']);
});

test('an unpaid order is not in the queue', async () => {
  const client = testClient();
  const response = await client.get('/api/picking/queue', await picker(client));
  assert.equal(response.statusCode, 200);
  assert.ok(!response.json().some((t) => t.orderId === 13 || t.orderId === 14));
});

test('customers cannot read the picking queue', async () => {
  const client = testClient();
  const response = await client.get('/api/picking/queue', await customer(client, 'june.park@mail.test'));
  assert.equal(response.statusCode, 403);
});
