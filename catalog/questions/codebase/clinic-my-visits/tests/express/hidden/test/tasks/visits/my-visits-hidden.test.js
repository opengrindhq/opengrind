// More checks on a patient's own list of visits. The clinic's clock is fixed at Monday 15 March 2027, 09:00 clinic
// time. Ana Silva has four visits in the README's seed table.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const crypto = require('node:crypto');
const { testClient } = require('../../support/clinic');

const OKAFOR = 1;

test('a cancelled visit keeps its place in time', async () => {
  const client = testClient();
  const me = await newPatient(client);
  assert.equal((await book(client, me, OKAFOR, '2027-03-26T10:00:00')).statusCode, 201);
  assert.equal((await book(client, me, OKAFOR, '2027-03-17T10:00:00')).statusCode, 201);
  const monday = await book(client, me, OKAFOR, '2027-03-22T10:00:00');
  assert.equal(monday.statusCode, 201);
  assert.equal((await client.post(`/api/appointments/${monday.json().id}/cancel`, undefined, me)).statusCode, 200);
  const items = (await client.get('/api/appointments/mine', me)).json().items;
  assert.deepEqual(items.map((a) => [a.startsAt, a.status]), [
    ['2027-03-17T10:00:00', 'BOOKED'],
    ['2027-03-22T10:00:00', 'CANCELLED'],
    ['2027-03-26T10:00:00', 'BOOKED'],
  ]);
});

test('the total is the same on every page', async () => {
  const client = testClient();
  const response = await client.get('/api/appointments/mine?page=2&size=3', await signIn(client, 'ana.silva@clinic.test'));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().total, 4);
});

test('a size over fifty is rejected', async () => {
  const client = testClient();
  const response = await client.get('/api/appointments/mine?size=51', await signIn(client, 'ana.silva@clinic.test'));
  assert.equal(response.statusCode, 400);
});

test('the last page holds what is left', async () => {
  const client = testClient();
  const response = await client.get('/api/appointments/mine?page=2&size=3', await signIn(client, 'ana.silva@clinic.test'));
  assert.equal(response.statusCode, 200);
  assert.deepEqual(response.json().items.map((a) => a.id), [18]);
});

test('the size defaults to ten', async () => {
  const client = testClient();
  const me = await newPatient(client);
  const times = ['09:00', '09:30', '10:00', '10:30', '11:00', '11:30'];
  for (const day of ['2027-03-16', '2027-03-18']) {
    for (const time of times) {
      if (day === '2027-03-18' && time === '11:30') continue;
      assert.equal((await book(client, me, OKAFOR, `${day}T${time}:00`)).statusCode, 201);
    }
  }
  const response = await client.get('/api/appointments/mine', me);
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().size, 10);
  assert.equal(response.json().items.length, 10);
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
