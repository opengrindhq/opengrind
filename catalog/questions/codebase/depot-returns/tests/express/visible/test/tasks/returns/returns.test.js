// Returns over HTTP, against the seed data in the README. Return 1 is Tom's, for one of the two bottles on order
// D-1005 (line 8), not yet received; return 2 is Marco's, refunded. Aisha's order D-1003 has three mugs at 1000 on
// line 4; the mug costs 1200 now. The clock is fixed at Monday 15 March 2027, 09:00 UTC.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/depot');
const { manager, picker, customer, requestReturn, idOf } = require('./helpers');

test('a picker cannot receive a return', async () => {
  const client = testClient();
  const response = await client.post('/api/returns/1/receive', undefined, await picker(client));
  assert.equal(response.statusCode, 403);
});

test('the returns list filters by status', async () => {
  const client = testClient();
  const response = await client.get('/api/returns?status=REFUNDED', await manager(client));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().total, 1);
  assert.equal(response.json().items[0].id, 2);
});

test('a refund pays back the price paid', async () => {
  const client = testClient();
  const id = idOf(await requestReturn(client, await customer(client, 'aisha.bello@mail.test'), 3, [4, 2]));
  const response = await client.post(`/api/returns/${id}/receive`, undefined, await manager(client));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().status, 'REFUNDED');
  assert.equal(response.json().refundCents, 2000);
});

test('an item cannot be returned twice', async () => {
  const client = testClient();
  const response = await requestReturn(client, await customer(client, 'tom.weber@mail.test'), 5, [8, 2]);
  assert.equal(response.statusCode, 409);
});

test('a customer reads their own return', async () => {
  const client = testClient();
  const response = await client.get('/api/returns/1', await customer(client, 'tom.weber@mail.test'));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().orderNumber, 'D-1005');
  assert.equal(response.json().status, 'REQUESTED');
});

test('a manager receives a return and restocks it', async () => {
  const client = testClient();
  const token = await manager(client);
  const response = await client.post('/api/returns/1/receive', undefined, token);
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().status, 'REFUNDED');
  assert.equal(response.json().refundCents, 1500);
  assert.equal(response.json().lines[0].resellable, true);
  const shelves = (await client.get('/api/stock?productId=7', token)).json();
  assert.equal(shelves[0].locationCode, 'C-01');
  assert.equal(shelves[0].onHand, 26);
});

test('a manager rejects a return', async () => {
  const client = testClient();
  const response = await client.post('/api/returns/1/reject', { note: 'No leak found' }, await manager(client));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().id, 1);
  assert.equal(response.json().status, 'REJECTED');
  assert.equal(response.json().note, 'No leak found');
});

test('a rejected return cannot be received', async () => {
  const client = testClient();
  const token = await manager(client);
  assert.equal((await client.post('/api/returns/1/reject', { note: 'No leak found' }, token)).statusCode, 200);
  assert.equal((await client.post('/api/returns/1/receive', undefined, token)).statusCode, 409);
});
