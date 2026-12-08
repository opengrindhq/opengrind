const { test } = require('node:test');
const assert = require('node:assert/strict');
const crypto = require('node:crypto');
const { testClient } = require('../../support/clinic');

test('a patient cannot mark someone elses visit as missed', async () => {
  const { client } = await setUp();
  const response = await noShow(client, await login(client, 'ana.silva@clinic.test', 'patient-pass-1'), 14);
  assert.equal(response.statusCode, 403);
});

test('the note is kept when no fee is charged', async () => {
  const { client } = await setUp();
  const response = await noShow(client, await login(client, 'maya.okafor@clinic.test', 'doctor-pass-1'), 13,
    { note: 'Left a voicemail', chargeFee: false });
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().note, 'Left a voicemail');
  assert.equal(response.json().invoiceId, null);
});

test('a visit is marked missed only once', async () => {
  const { client } = await setUp();
  const okafor = await login(client, 'maya.okafor@clinic.test', 'doctor-pass-1');
  assert.equal((await noShow(client, okafor, 13)).statusCode, 200);
  assert.equal((await noShow(client, okafor, 13)).statusCode, 409);
});

test('a completed visit cannot be marked as missed', async () => {
  const { client } = await setUp();
  const response = await noShow(client, await login(client, 'maya.okafor@clinic.test', 'doctor-pass-1'), 2);
  assert.equal(response.statusCode, 409);
});

test('a visit that has not started cannot be marked', async () => {
  const { client, newBooking } = await setUp();
  const response = await noShow(client, await login(client, 'maya.okafor@clinic.test', 'doctor-pass-1'), newBooking);
  assert.equal(response.statusCode, 409);
});

test('another doctor cannot mark the visit', async () => {
  const { client } = await setUp();
  const response = await noShow(client, await login(client, 'tomas.lindqvist@clinic.test', 'doctor-pass-1'), 13);
  assert.equal(response.statusCode, 403);
});

test('the missed report for one day', async () => {
  const { client } = await setUp();
  const response = await client.get('/api/reports/missed?from=2027-03-09&to=2027-03-09',
    await login(client, 'admin@clinic.test', 'admin-pass-1'));
  assert.equal(response.statusCode, 200);
  const { doctors } = response.json();
  assert.equal(doctors.length, 1);
  assert.equal(doctors[0].doctorId, 4);
  assert.equal(doctors[0].noShows, 1);
  assert.equal(doctors[0].lateCancellations, 0);
});

test('doctors cannot read the missed report', async () => {
  const { client } = await setUp();
  const response = await client.get('/api/reports/missed?from=2027-03-08&to=2027-03-14',
    await login(client, 'maya.okafor@clinic.test', 'doctor-pass-1'));
  assert.equal(response.statusCode, 403);
});

test('a doctor sees a patients attendance', async () => {
  const { client } = await setUp();
  const response = await client.get('/api/patients/4/attendance',
    await login(client, 'maya.okafor@clinic.test', 'doctor-pass-1'));
  assert.equal(response.statusCode, 200);
  const body = response.json();
  assert.equal(body.completed, 0);
  assert.equal(body.noShows, 1);
  assert.equal(body.lateCancellations, 1);
  assert.equal(body.upcoming, 1);
});

test('the desk sees attendance with only late cancellations counted', async () => {
  const { client } = await setUp();
  const response = await client.get('/api/patients/6/attendance',
    await login(client, 'admin@clinic.test', 'admin-pass-1'));
  assert.equal(response.statusCode, 200);
  const body = response.json();
  assert.equal(body.completed, 1);
  assert.equal(body.noShows, 0);
  assert.equal(body.lateCancellations, 1);
  assert.equal(body.upcoming, 1);
});

test('the attendance of an unknown patient is not found', async () => {
  const { client } = await setUp();
  const response = await client.get('/api/patients/999/attendance',
    await login(client, 'admin@clinic.test', 'admin-pass-1'));
  assert.equal(response.statusCode, 404);
  assert.equal(response.json().error, 'patient 999 not found');
});

/** A new app and a new patient, signed in, with a visit booked with Dr Okafor tomorrow at 10:00. */
async function setUp() {
  const client = testClient();
  const email = `p-${crypto.randomUUID()}@example.test`;
  const account = { email, password: 'long-enough-1', fullName: 'New Patient' };
  assert.equal((await client.post('/api/auth/register', account)).statusCode, 201);
  const newPatient = await login(client, email, 'long-enough-1');
  const booked = await client.post('/api/appointments', { doctorId: 1, startsAt: '2027-03-16T10:00:00' }, newPatient);
  assert.equal(booked.statusCode, 201);
  return { client, newPatient, newBooking: booked.json().id };
}

function noShow(client, token, appointmentId, body) {
  return client.post(`/api/appointments/${appointmentId}/no-show`, body, token);
}

async function login(client, email, password) {
  const response = await client.post('/api/auth/login', { email, password });
  assert.equal(response.statusCode, 200);
  return response.json().token;
}
