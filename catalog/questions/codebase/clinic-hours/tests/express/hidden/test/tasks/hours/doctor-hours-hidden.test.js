// More checks on doctors' hours and free slots. The clinic's clock is fixed at Monday 15 March 2027, 09:00 clinic time.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const crypto = require('node:crypto');
const { testClient } = require('../../support/clinic');

const OKAFOR = 1;
const VALE = 4;

test('blocks on several days in any order are accepted', async () => {
  const client = testClient();
  const okafor = await signIn(client, 'maya.okafor@clinic.test', 'doctor-pass-1');
  const response = await setHours(client, okafor, OKAFOR, [
    { dayOfWeek: 'TUESDAY', start: '09:00', end: '12:00' },
    { dayOfWeek: 'MONDAY', start: '14:00', end: '17:00' },
    { dayOfWeek: 'MONDAY', start: '09:00', end: '12:00' },
  ]);
  assert.equal(response.statusCode, 200);
  assert.deepEqual(response.json().workingHours, [
    { dayOfWeek: 'MONDAY', start: '09:00', end: '12:00' },
    { dayOfWeek: 'MONDAY', start: '14:00', end: '17:00' },
    { dayOfWeek: 'TUESDAY', start: '09:00', end: '12:00' },
  ]);
});

test('the last slot can be booked', async () => {
  const client = testClient();
  const response = await client.post('/api/appointments',
    { doctorId: OKAFOR, startsAt: '2027-03-16T11:30:00', reason: 'Check-up' }, await newPatient(client));
  assert.equal(response.statusCode, 201);
  assert.equal(response.json().endsAt, '2027-03-16T12:00:00');
});

test('dr vale lists thursday in his hours', async () => {
  const client = testClient();
  const response = await client.get(`/api/doctors/${VALE}`);
  assert.equal(response.statusCode, 200);
  const thursday = response.json().workingHours.filter((h) => h.dayOfWeek === 'THURSDAY');
  assert.deepEqual(thursday, [{ dayOfWeek: 'THURSDAY', start: '14:00', end: '17:00' }]);
});

test('new hours change the free slots', async () => {
  const client = testClient();
  const okafor = await signIn(client, 'maya.okafor@clinic.test', 'doctor-pass-1');
  const hours = await setHours(client, okafor, OKAFOR, [{ dayOfWeek: 'TUESDAY', start: '09:00', end: '10:15' }]);
  assert.equal(hours.statusCode, 200);
  const response = await client.get(`/api/doctors/${OKAFOR}/slots?date=2027-03-16`);
  assert.deepEqual(response.json().slots.map((s) => s.startsAt), ['2027-03-16T09:00:00', '2027-03-16T09:30:00']);
});

test('a booked slot is not offered', async () => {
  const client = testClient();
  const booked = await client.post('/api/appointments',
    { doctorId: OKAFOR, startsAt: '2027-03-16T10:00:00', reason: 'Check-up' }, await newPatient(client));
  assert.equal(booked.statusCode, 201);
  const starts = (await client.get(`/api/doctors/${OKAFOR}/slots?date=2027-03-16`)).json().slots.map((s) => s.startsAt);
  assert.ok(!starts.includes('2027-03-16T10:00:00'));
  assert.ok(starts.includes('2027-03-16T09:30:00'));
  assert.ok(starts.includes('2027-03-16T10:30:00'));
});

test('a patient cannot change the hours', async () => {
  const client = testClient();
  const ana = await signIn(client, 'ana.silva@clinic.test', 'patient-pass-1');
  const response = await setHours(client, ana, OKAFOR, [{ dayOfWeek: 'MONDAY', start: '09:00', end: '12:00' }]);
  assert.equal(response.statusCode, 403);
});

function setHours(client, token, doctorId, blocks) {
  return client.put(`/api/doctors/${doctorId}/hours`, { blocks }, token);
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
