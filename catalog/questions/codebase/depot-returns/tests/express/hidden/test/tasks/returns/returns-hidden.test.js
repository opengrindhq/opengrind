// More return cases, against the seed data in the README. Return 1 is Tom's, for one of the two bottles on order
// D-1005 (line 8), not yet received; return 2 is Marco's, refunded. Aisha's order D-1003 has three mugs at 1000 on
// line 4; the mug costs 1200 now. The clock is fixed at Monday 15 March 2027, 09:00 UTC.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/depot');
const { manager, picker, customer, requestReturn, idOf } = require('./helpers');

test('the returns list shows requested returns', async () => {
  const client = testClient();
  const response = await client.get('/api/returns?status=REQUESTED', await manager(client));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().total, 1);
  assert.equal(response.json().items[0].id, 1);
});

test('a picker receiving changes nothing', async () => {
  const client = testClient();
  await client.post('/api/returns/1/receive', undefined, await picker(client));
  const response = await client.get('/api/returns/1', await manager(client));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().status, 'REQUESTED');
});

test('a customer cannot receive their own return', async () => {
  const client = testClient();
  const response = await client.post('/api/returns/1/receive', undefined, await customer(client, 'tom.weber@mail.test'));
  assert.equal(response.statusCode, 403);
});

test('a customer cannot read another customers return', async () => {
  const client = testClient();
  const response = await client.get('/api/returns/1', await customer(client, 'june.park@mail.test'));
  assert.equal(response.statusCode, 403);
});

test('damaged goods are refunded but not restocked', async () => {
  const client = testClient();
  const token = await manager(client);
  const response = await client.post('/api/returns/1/receive', { lines: [{ lineId: 8, resellable: false }] }, token);
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().refundCents, 1500);
  assert.equal(response.json().lines[0].resellable, false);
  assert.equal((await client.get('/api/stock?productId=7', token)).json()[0].onHand, 25);
});

test('returning the whole order refunds shipping', async () => {
  const client = testClient();
  const id = idOf(await requestReturn(client, await customer(client, 'june.park@mail.test'), 4, [6, 1], [7, 2]));
  const response = await client.post(`/api/returns/${id}/receive`, undefined, await manager(client));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().refundCents, 4995);
});

test('part of a line is refunded at the price paid', async () => {
  const client = testClient();
  const id = idOf(await requestReturn(client, await customer(client, 'aisha.bello@mail.test'), 3, [4, 1]));
  const response = await client.post(`/api/returns/${id}/receive`, undefined, await manager(client));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().refundCents, 1000);
});

test('a return after the window is refused', async () => {
  const client = testClient();
  const response = await requestReturn(client, await customer(client, 'june.park@mail.test'), 1, [1, 1]);
  assert.equal(response.statusCode, 409);
});

test('a line cannot be returned beyond what was bought', async () => {
  const client = testClient();
  const aisha = await customer(client, 'aisha.bello@mail.test');
  assert.equal((await requestReturn(client, aisha, 3, [4, 2])).statusCode, 201);
  assert.equal((await requestReturn(client, aisha, 3, [4, 2])).statusCode, 409);
});

test('a rejected item can be returned again', async () => {
  const client = testClient();
  const rejected = await client.post('/api/returns/1/reject', { note: 'Sent without the lid' }, await manager(client));
  assert.equal(rejected.statusCode, 200);
  const response = await requestReturn(client, await customer(client, 'tom.weber@mail.test'), 5, [8, 2]);
  assert.equal(response.statusCode, 201);
});

test('rejecting a refunded return is a conflict', async () => {
  const client = testClient();
  const response = await client.post('/api/returns/2/reject', { note: 'Too late' }, await manager(client));
  assert.equal(response.statusCode, 409);
});

test('rejecting an unknown return is not found', async () => {
  const client = testClient();
  const response = await client.post('/api/returns/99/reject', { note: 'No such parcel' }, await manager(client));
  assert.equal(response.statusCode, 404);
  assert.equal(typeof response.json().error, 'string');
});

test('a picker cannot reject a return', async () => {
  const client = testClient();
  const response = await client.post('/api/returns/1/reject', { note: 'No leak found' }, await picker(client));
  assert.equal(response.statusCode, 403);
});

test('a reject needs a note', async () => {
  const client = testClient();
  const response = await client.post('/api/returns/1/reject', { note: ' ' }, await manager(client));
  assert.equal(response.statusCode, 400);
});
