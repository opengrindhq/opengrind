// More checks on the reminder job. The clinic's clock is fixed at Monday 15 March 2027, 09:00 clinic time.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const crypto = require('node:crypto');
const { testClient } = require('../../support/clinic');

const OKAFOR = 1;
const ANAS_TUESDAY_VISIT = 18;

test('a moved visit is reminded again', async () => {
  const client = testClient();
  assert.equal((await book(client, await newPatient(client), OKAFOR, '2027-03-15T11:00:00')).statusCode, 201);
  const desk = await signIn(client, 'admin@clinic.test', 'admin-pass-1');
  assert.equal((await runReminders(client, desk)).statusCode, 200);
  const david = await signIn(client, 'david.mensah@clinic.test', 'patient-pass-1');
  const moved = await client.post('/api/appointments/16/reschedule', { startsAt: '2027-03-15T15:30:00' }, david);
  assert.equal(moved.statusCode, 200);
  assert.equal((await runReminders(client, desk)).json().sent, 1);
});

test('a visit exactly a day ahead is reminded', async () => {
  const client = testClient();
  assert.equal((await book(client, await newPatient(client), OKAFOR, '2027-03-16T09:00:00')).statusCode, 201);
  const response = await runReminders(client, await signIn(client, 'admin@clinic.test', 'admin-pass-1'));
  assert.equal(response.json().sent, 3);
});

test('a visit just over a day ahead waits', async () => {
  const client = testClient();
  await cancelAnasTuesdayVisit(client);
  assert.equal((await book(client, await newPatient(client), OKAFOR, '2027-03-16T09:30:00')).statusCode, 201);
  const response = await runReminders(client, await signIn(client, 'admin@clinic.test', 'admin-pass-1'));
  assert.equal(response.json().sent, 1);
});

test('a doctor cannot run the reminders', async () => {
  const client = testClient();
  const response = await runReminders(client, await signIn(client, 'maya.okafor@clinic.test', 'doctor-pass-1'));
  assert.equal(response.statusCode, 403);
});

test('a doctor cannot change a patients insurance', async () => {
  const client = testClient();
  const okafor = await signIn(client, 'maya.okafor@clinic.test', 'doctor-pass-1');
  const response = await client.put('/api/admin/patients/2/insurance', { insurer: 'Harbor Mutual', coverPercent: 50 }, okafor);
  assert.equal(response.statusCode, 403);
});

test('the desk still sets insurance', async () => {
  const client = testClient();
  const desk = await signIn(client, 'admin@clinic.test', 'admin-pass-1');
  const response = await client.put('/api/admin/patients/2/insurance', { insurer: 'Harbor Mutual', coverPercent: 50 }, desk);
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().insurer, 'Harbor Mutual');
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
