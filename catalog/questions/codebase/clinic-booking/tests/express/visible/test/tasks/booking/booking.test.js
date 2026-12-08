// Booking appointments, over HTTP. The clinic's clock is fixed at Monday 15 March 2027, 09:00 clinic time (see
// test/support/clinic.js). Dr Okafor (doctor 1) sees patients Monday to Friday, 09:00-12:00, in 30-minute slots.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const crypto = require('node:crypto');
const { testClient } = require('../../support/clinic');

const OKAFOR = 1;

test('booking the slot right after another succeeds', async () => {
  const client = testClient();
  assert.equal((await book(client, await newPatient(client), OKAFOR, '2027-03-16T10:00:00')).statusCode, 201);
  const response = await book(client, await newPatient(client), OKAFOR, '2027-03-16T10:30:00');
  assert.equal(response.statusCode, 201);
  assert.equal(response.json().startsAt, '2027-03-16T10:30:00');
  assert.equal(response.json().endsAt, '2027-03-16T11:00:00');
});

test('the same slot cannot be booked twice', async () => {
  const client = testClient();
  assert.equal((await book(client, await newPatient(client), OKAFOR, '2027-03-16T10:00:00')).statusCode, 201);
  const response = await book(client, await newPatient(client), OKAFOR, '2027-03-16T10:00:00');
  assert.equal(response.statusCode, 409);
  assert.equal(response.json().error, 'that time is already taken');
});

test('booking later today succeeds', async () => {
  const client = testClient();
  const response = await book(client, await newPatient(client), OKAFOR, '2027-03-15T11:00:00');
  assert.equal(response.statusCode, 201);
  assert.equal(response.json().status, 'BOOKED');
  assert.equal(response.json().doctorName, 'Dr Maya Okafor');
});

test('booking in the past is rejected', async () => {
  const client = testClient();
  const response = await book(client, await newPatient(client), OKAFOR, '2027-03-12T10:00:00');
  assert.equal(response.statusCode, 400);
  assert.match(response.json().error, /past/);
});

test('my appointments come earliest first one page at a time', async () => {
  const client = testClient();
  const me = await newPatient(client);
  assert.equal((await book(client, me, OKAFOR, '2027-03-18T09:00:00')).statusCode, 201);
  assert.equal((await book(client, me, OKAFOR, '2027-03-16T11:00:00')).statusCode, 201);
  assert.equal((await book(client, me, OKAFOR, '2027-03-17T10:00:00')).statusCode, 201);

  const response = await client.get('/api/appointments/mine?page=1&size=2', me);
  assert.equal(response.statusCode, 200);
  const body = response.json();
  assert.equal(body.page, 1);
  assert.equal(body.total, 3);
  assert.equal(body.items.length, 2);
  assert.equal(body.items[0].startsAt, '2027-03-16T11:00:00');
  assert.equal(body.items[1].startsAt, '2027-03-17T10:00:00');
});

function book(client, token, doctorId, startsAt) {
  return client.post('/api/appointments', { doctorId, startsAt, reason: 'Check-up' }, token);
}

/** Signs up a new patient and returns their token. */
async function newPatient(client) {
  const email = `p-${crypto.randomUUID()}@example.test`;
  const account = { email, password: 'long-enough-1', fullName: 'Test Patient' };
  assert.equal((await client.post('/api/auth/register', account)).statusCode, 201);
  const login = await client.post('/api/auth/login', { email, password: 'long-enough-1' });
  assert.equal(login.statusCode, 200);
  return login.json().token;
}
