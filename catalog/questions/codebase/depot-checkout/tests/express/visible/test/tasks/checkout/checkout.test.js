// Placing orders over HTTP, against the seed data in the README. The clock is fixed at Monday 15 March 2027, 09:00
// UTC. Products: 1 mug, 3 cutting board, 4 desk lamp, 5 notebook, 8 tent.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/depot');
const { customer, checkout, stock } = require('./helpers');

test('a checkout holds the stock for thirty minutes', async () => {
  const client = testClient();
  const response = await checkout(client, await customer(client, 'june.park@mail.test'), [1, 2]);
  assert.equal(response.statusCode, 201);
  const order = response.json();
  assert.equal(order.status, 'RESERVED');
  assert.equal(order.reservedUntil, '2027-03-15T09:30:00Z');
  assert.equal(order.subtotalCents, 2400);
  assert.equal(order.shippingCents, 495);
  assert.equal(order.totalCents, 2895);
  const shelves = await stock(client, 1);
  assert.equal(shelves[0].locationCode, 'A-01');
  assert.equal(shelves[0].reserved, 6);
});

test('stock held for another order is not sold again', async () => {
  const client = testClient();
  const response = await checkout(client, await customer(client, 'marco.diaz@mail.test'), [4, 2]);
  assert.equal(response.statusCode, 409);
});

test('an order bigger than one shelf takes from the next', async () => {
  const client = testClient();
  const response = await checkout(client, await customer(client, 'marco.diaz@mail.test'), [3, 7]);
  assert.equal(response.statusCode, 201);
  const shelves = await stock(client, 3);
  assert.equal(shelves[0].locationCode, 'B-02');
  assert.equal(shelves[0].reserved, 4);
  assert.equal(shelves[1].locationCode, 'C-01');
  assert.equal(shelves[1].reserved, 3);
});

test('a line with no quantity is rejected', async () => {
  const client = testClient();
  const response = await checkout(client, await customer(client, 'june.park@mail.test'), [1, 0]);
  assert.equal(response.statusCode, 400);
});

test('an order for more than is left is refused', async () => {
  const client = testClient();
  const response = await checkout(client, await customer(client, 'june.park@mail.test'), [8, 3]);
  assert.equal(response.statusCode, 409);
});

test('shipping is free from fifty', async () => {
  const client = testClient();
  const response = await checkout(client, await customer(client, 'june.park@mail.test'), [5, 4], [1, 2]);
  assert.equal(response.statusCode, 201);
  assert.equal(response.json().subtotalCents, 5000);
  assert.equal(response.json().shippingCents, 0);
  assert.equal(response.json().totalCents, 5000);
});
