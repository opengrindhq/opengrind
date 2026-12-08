// The reminder job, run by the front desk over HTTP. The clinic's clock is fixed at Monday 15 March 2027, 09:00
// clinic time (see test/support/clinic.js), and the job's timer is off in tests. The visits it starts from are in the
// README's seed table; tests that count only their own bookings first have Ana cancel her visit on Tuesday.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const crypto = require('node:crypto');
const { testClient } = require('../../support/clinic');

const OKAFOR = 1;
const ANAS_TUESDAY_VISIT = 18;

test('the desk runs the reminders', async () => {
  const client = testClient();
  const response = await runReminders(client, await signIn(client, 'admin@clinic.test', 'admin-pass-1'));
  assert.equal(response.statusCode, 200);
  assert.deepEqual(response.json(), { sent: 2 });
});

test('a second run sends nothing new', async () => {
  const client = testClient();
  const desk = await signIn(client, 'admin@clinic.test', 'admin-pass-1');
  assert.equal((await runReminders(client, desk)).statusCode, 200);
  const second = await runReminders(client, desk);
  assert.equal(second.statusCode, 200);
  assert.equal(second.json().sent, 0);
});

test('a visit later today is reminded', async () => {
  const client = testClient();
  await cancelAnasTuesdayVisit(client);
  assert.equal((await book(client, await newPatient(client), OKAFOR, '2027-03-15T11:00:00')).statusCode, 201);
  const response = await runReminders(client, await signIn(client, 'admin@clinic.test', 'admin-pass-1'));
  assert.equal(response.json().sent, 2);
});

test('a patient cannot run the reminders', async () => {
  const client = testClient();
  const response = await runReminders(client, await signIn(client, 'ana.silva@clinic.test', 'patient-pass-1'));
  assert.equal(response.statusCode, 403);
});

test('a cancelled visit is not reminded', async () => {
  const client = testClient();
  await cancelAnasTuesdayVisit(client);
  const me = await newPatient(client);
  const booked = await book(client, me, OKAFOR, '2027-03-15T11:00:00');
  assert.equal(booked.statusCode, 201);
  assert.equal((await client.post(`/api/appointments/${booked.json().id}/cancel`, undefined, me)).statusCode, 200);
  const response = await runReminders(client, await signIn(client, 'admin@clinic.test', 'admin-pass-1'));
  assert.equal(response.json().sent, 1);
});

test('a visit two days ahead is not reminded yet', async () => {
  const client = testClient();
  await cancelAnasTuesdayVisit(client);
  assert.equal((await book(client, await newPatient(client), OKAFOR, '2027-03-17T10:00:00')).statusCode, 201);
  const response = await runReminders(client, await signIn(client, 'admin@clinic.test', 'admin-pass-1'));
  assert.equal(response.json().sent, 1);
});

function runReminders(client, token) {
  return client.post('/api/admin/reminders/run', undefined, token);
}

async function cancelAnasTuesdayVisit(client) {
  const ana = await signIn(client, 'ana.silva@clinic.test', 'patient-pass-1');
  assert.equal((await client.post(`/api/appointments/${ANAS_TUESDAY_VISIT}/cancel`, undefined, ana)).statusCode, 200);
}

function book(client, token, doctorId, startsAt) {
  return client.post('/api/appointments', { doctorId, startsAt, reason: 'Check-up' }, token);
}

async function signIn(client, email, password) {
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
