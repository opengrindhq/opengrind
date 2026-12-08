// A patient's own list of visits, a page at a time, over HTTP. The clinic's clock is fixed at Monday 15 March 2027,
// 09:00 clinic time (see test/support/clinic.js). Ana Silva has four visits in the README's seed table.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const crypto = require('node:crypto');
const { testClient } = require('../../support/clinic');

const OKAFOR = 1;

test('visits booked out of order are listed by time', async () => {
  const client = testClient();
  const me = await newPatient(client);
  assert.equal((await book(client, me, OKAFOR, '2027-03-26T10:00:00')).statusCode, 201);
  assert.equal((await book(client, me, OKAFOR, '2027-03-17T10:00:00')).statusCode, 201);
  const response = await client.get('/api/appointments/mine', me);
  assert.equal(response.statusCode, 200);
  assert.deepEqual(response.json().items.map((a) => a.startsAt), ['2027-03-17T10:00:00', '2027-03-26T10:00:00']);
});

test('the total counts every visit', async () => {
  const client = testClient();
  const response = await client.get('/api/appointments/mine?page=2&size=2', await signIn(client, 'ana.silva@clinic.test'));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().total, 4);
});

test('a page holds the size asked for', async () => {
  const client = testClient();
  const response = await client.get('/api/appointments/mine?size=2', await signIn(client, 'ana.silva@clinic.test'));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().items.length, 2);
});

test('a patient with no visits gets an empty page', async () => {
  const client = testClient();
  const response = await client.get('/api/appointments/mine', await newPatient(client));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().page, 1);
  assert.equal(response.json().total, 0);
  assert.deepEqual(response.json().items, []);
});

test('doctors have no list of their own', async () => {
  const client = testClient();
  const okafor = await signIn(client, 'maya.okafor@clinic.test', 'doctor-pass-1');
  assert.equal((await client.get('/api/appointments/mine', okafor)).statusCode, 403);
});

test('page zero is rejected', async () => {
  const client = testClient();
  const response = await client.get('/api/appointments/mine?page=0', await signIn(client, 'ana.silva@clinic.test'));
  assert.equal(response.statusCode, 400);
});

function book(client, token, doctorId, startsAt) {
  return client.post('/api/appointments', { doctorId, startsAt, reason: 'Check-up' }, token);
}

async function signIn(client, email, password = 'patient-pass-1') {
  const login = await client.post('/api/auth/login', { email, password });
  assert.equal(login.statusCode, 200);
  return login.json().token;
}

/** Signs up a new patient and returns their token. */
async function newPatient(client) {
  const email = `p-${crypto.randomUUID()}@example.test`;
  const account = { email, password: 'long-enough-1', fullName: 'Test Patient' };
  assert.equal((await client.post('/api/auth/register', account)).statusCode, 201);
  return signIn(client, email, 'long-enough-1');
}
