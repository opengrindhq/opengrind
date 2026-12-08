// Missed visits, over HTTP, against the seed data in the README. Appointment 13 is Ana Silva's visit with Dr Okafor on
// Friday 12 March, still booked: nobody has closed it. 15 was cancelled. The clock is fixed at Monday 15 March 2027,
// 09:00 clinic time.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const crypto = require('node:crypto');
const { testClient } = require('../../support/clinic');

test('a patient cannot mark their own visit as missed', async () => {
  const { client } = await setUp();
  const response = await noShow(client, await login(client, 'ana.silva@clinic.test', 'patient-pass-1'), 13);
  assert.equal(response.statusCode, 403);
});

test('the doctor marks a no show and charges the fee', async () => {
  const { client } = await setUp();
  const response = await noShow(client, await login(client, 'maya.okafor@clinic.test', 'doctor-pass-1'), 13,
    { note: 'No answer on two calls', chargeFee: true });
  assert.equal(response.statusCode, 200);
  const body = response.json();
  assert.equal(body.status, 'NO_SHOW');
  assert.equal(body.note, 'No answer on two calls');
  assert.notEqual(body.invoiceId, null);
  const invoice = await client.get(`/api/invoices/${body.invoiceId}`,
    await login(client, 'admin@clinic.test', 'admin-pass-1'));
  assert.equal(invoice.statusCode, 200);
  assert.equal(invoice.json().status, 'ISSUED');
  assert.equal(invoice.json().lines[0].description, 'Missed appointment fee');
  assert.equal(invoice.json().insuranceShare, '0.00');
  assert.equal(invoice.json().patientDue, '40.00');
});

test('a cancelled visit cannot be marked as missed', async () => {
  const { client } = await setUp();
  const response = await noShow(client, await login(client, 'maya.okafor@clinic.test', 'doctor-pass-1'), 15);
  assert.equal(response.statusCode, 409);
});

test('the missed report counts only the chosen week', async () => {
  const { client } = await setUp();
  const response = await client.get('/api/reports/missed?from=2027-03-08&to=2027-03-14',
    await login(client, 'admin@clinic.test', 'admin-pass-1'));
  assert.equal(response.statusCode, 200);
  const { doctors } = response.json();
  assert.equal(doctors.length, 2);
  assert.equal(doctors[0].doctorId, 1);
  assert.equal(doctors[0].noShows, 1);
  assert.equal(doctors[0].lateCancellations, 1);
  assert.equal(doctors[0].missed, 2);
  assert.equal(doctors[1].doctorId, 4);
  assert.equal(doctors[1].missed, 1);
});

test('patients can still cancel their own visits', async () => {
  const { client, newPatient, newBooking } = await setUp();
  const response = await client.post(`/api/appointments/${newBooking}/cancel`, undefined, newPatient);
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().status, 'CANCELLED');
  assert.equal(response.json().lateCancellation, false);
});

test('the desk marks a no show without a body', async () => {
  const { client } = await setUp();
  const response = await noShow(client, await login(client, 'admin@clinic.test', 'admin-pass-1'), 14);
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().status, 'NO_SHOW');
  assert.equal(response.json().note, null);
  assert.equal(response.json().invoiceId, null);
});

test('a patient sees their own attendance', async () => {
  const { client } = await setUp();
  const response = await client.get('/api/patients/1/attendance',
    await login(client, 'ana.silva@clinic.test', 'patient-pass-1'));
  assert.equal(response.statusCode, 200);
  const body = response.json();
  assert.equal(body.patientId, 1);
  assert.equal(body.completed, 2);
  assert.equal(body.noShows, 0);
  assert.equal(body.lateCancellations, 0);
  assert.equal(body.upcoming, 1);
});

test('a new patients attendance shows their booking', async () => {
  const { client, newPatient } = await setUp();
  const { patientId } = (await client.get('/api/me', newPatient)).json();
  const response = await client.get(`/api/patients/${patientId}/attendance`, newPatient);
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().completed, 0);
  assert.equal(response.json().upcoming, 1);
});

test('a patient cannot see another patients attendance', async () => {
  const { client, newPatient } = await setUp();
  const response = await client.get('/api/patients/1/attendance', newPatient);
  assert.equal(response.statusCode, 403);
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

/** Marks a no-show; with no body, the request has none. */
function noShow(client, token, appointmentId, body) {
  return client.post(`/api/appointments/${appointmentId}/no-show`, body, token);
}

async function login(client, email, password) {
  const response = await client.post('/api/auth/login', { email, password });
  assert.equal(response.statusCode, 200);
  return response.json().token;
}
