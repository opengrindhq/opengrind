// More checkout cases, against the seed data in the README. The clock is fixed at Monday 15 March 2027, 09:00 UTC.
// Products: 1 mug, 3 cutting board, 4 desk lamp, 5 notebook, 6 pen.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/depot');
const { customer, checkout, stock } = require('./helpers');

test('a big order uses every shelf it needs', async () => {
  const client = testClient();
  const response = await checkout(client, await customer(client, 'june.park@mail.test'), [1, 30]);
  assert.equal(response.statusCode, 201);
  const shelves = await stock(client, 1);
  assert.equal(shelves[0].reserved, 30);
  assert.equal(shelves[1].locationCode, 'B-02');
  assert.equal(shelves[1].reserved, 4);
});

test('a products availability leaves out held stock', async () => {
  const client = testClient();
  const response = await client.get('/api/products/4');
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().available, 1);
});

test('two lines of one product count together', async () => {
  const client = testClient();
  const response = await checkout(client, await customer(client, 'marco.diaz@mail.test'), [4, 1], [4, 1]);
  assert.equal(response.statusCode, 409);
});

test('a zero quantity among good lines is rejected', async () => {
  const client = testClient();
  const response = await checkout(client, await customer(client, 'june.park@mail.test'), [5, 2], [6, 0]);
  assert.equal(response.statusCode, 400);
});

test('a negative quantity is rejected', async () => {
  const client = testClient();
  const response = await checkout(client, await customer(client, 'june.park@mail.test'), [1, -1]);
  assert.equal(response.statusCode, 400);
});

test('a cancelled order gives its stock back', async () => {
  const client = testClient();
  const cancelled = await client.post('/api/orders/13/cancel', undefined, await customer(client, 'june.park@mail.test'));
  assert.equal(cancelled.statusCode, 200);
  const response = await checkout(client, await customer(client, 'marco.diaz@mail.test'), [4, 3]);
  assert.equal(response.statusCode, 201);
});

test('an unknown product is refused', async () => {
  const client = testClient();
  const response = await checkout(client, await customer(client, 'june.park@mail.test'), [99, 1]);
  assert.equal(response.statusCode, 400);
});

test('a split order is picked from both shelves', async () => {
  const client = testClient();
  const marco = await customer(client, 'marco.diaz@mail.test');
  const response = await checkout(client, marco, [3, 7]);
  assert.equal(response.statusCode, 201);
  const id = response.json().id;
  assert.equal((await client.post(`/api/orders/${id}/pay`, { paymentReference: 'PAY-77' }, marco)).statusCode, 200);
  const picker = await client.login('lena.brandt@depot.test', 'picker-pass-1');
  assert.equal((await client.post(`/api/orders/${id}/pick`, undefined, picker)).statusCode, 200);
  const shelves = await stock(client, 3);
  assert.deepEqual([shelves[0].onHand, shelves[0].reserved], [0, 0]);
  assert.deepEqual([shelves[1].onHand, shelves[1].reserved], [3, 0]);
});
