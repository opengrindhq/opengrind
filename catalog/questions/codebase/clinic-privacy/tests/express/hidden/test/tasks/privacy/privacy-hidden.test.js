const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/clinic');

test('a changed role cannot run the reminders', async () => {
  const client = testClient();
  const forged = tampered(await login(client, 'ana.silva@clinic.test', 'patient-pass-1'),
    (p) => p.replace(':PATIENT:', ':ADMIN:'));
  const response = await client.post('/api/admin/reminders/run', undefined, forged);
  assert.equal(response.statusCode, 401);
});

test('a token for another user is refused', async () => {
  const client = testClient();
  const forged = tampered(await login(client, 'ana.silva@clinic.test', 'patient-pass-1'),
    (p) => '7' + p.slice(p.indexOf(':')));
  const response = await client.get('/api/me', forged);
  assert.equal(response.statusCode, 401);
});

test('a patient cannot read another patients attendance', async () => {
  const client = testClient();
  const response = await client.get('/api/patients/1/attendance',
    await login(client, 'ben.carter@clinic.test', 'patient-pass-1'));
  assert.equal(response.statusCode, 403);
});

test('the desk sees each doctors own day', async () => {
  const client = testClient();
  const response = await client.get('/api/doctors/2/appointments?date=2027-03-01',
    await login(client, 'admin@clinic.test', 'admin-pass-1'));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().length, 1);
  assert.equal(response.json()[0].id, 3);
});

test('another doctor cannot read the day list', async () => {
  const client = testClient();
  const response = await client.get('/api/doctors/1/appointments?date=2027-03-01',
    await login(client, 'tomas.lindqvist@clinic.test', 'doctor-pass-1'));
  assert.equal(response.statusCode, 403);
});

test('free slots still leave out booked ones', async () => {
  const client = testClient();
  const response = await client.get('/api/doctors/1/slots?date=2027-03-17');
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().slots[0].startsAt, '2027-03-17T09:30:00');
});

test('a cover over a hundred is rejected', async () => {
  const client = testClient();
  const response = await client.put('/api/admin/patients/2/insurance', { insurer: 'Harbor Mutual', coverPercent: 120 },
    await login(client, 'admin@clinic.test', 'admin-pass-1'));
  assert.equal(response.statusCode, 400);
});

test('old invoices keep their amounts', async () => {
  const client = testClient();
  const desk = await login(client, 'admin@clinic.test', 'admin-pass-1');
  const changed = await client.put('/api/admin/patients/1/insurance', { insurer: 'Harbor Mutual', coverPercent: 10 }, desk);
  assert.equal(changed.statusCode, 200);
  const invoice = await client.get('/api/invoices/1', desk);
  assert.equal(invoice.statusCode, 200);
  assert.equal(invoice.json().insuranceShare, '64.00');
});

test('a new invoice uses the new cover', async () => {
  const client = testClient();
  const changed = await client.put('/api/admin/patients/2/insurance', { insurer: 'Harbor Mutual', coverPercent: 50 },
    await login(client, 'admin@clinic.test', 'admin-pass-1'));
  assert.equal(changed.statusCode, 200);
  const billed = await client.post('/api/invoices',
    { appointmentId: 2, lines: [{ description: 'Consultation', quantity: 1, unitPrice: '80.00' }] },
    await login(client, 'maya.okafor@clinic.test', 'doctor-pass-1'));
  assert.equal(billed.statusCode, 201);
  assert.equal(billed.json().insuranceShare, '40.00');
  assert.equal(billed.json().patientDue, '40.00');
});

test('insurance for an unknown patient is not found', async () => {
  const client = testClient();
  const response = await client.put('/api/admin/patients/99/insurance', { insurer: 'Harbor Mutual', coverPercent: 50 },
    await login(client, 'admin@clinic.test', 'admin-pass-1'));
  assert.equal(response.statusCode, 404);
});

/** The token with its payload changed by `change`, the signature kept as it was. */
function tampered(token, change) {
  const dot = token.indexOf('.');
  const payload = Buffer.from(token.slice(0, dot), 'base64url').toString('utf8');
  return Buffer.from(change(payload), 'utf8').toString('base64url') + token.slice(dot);
}

async function login(client, email, password) {
  const response = await client.post('/api/auth/login', { email, password });
  assert.equal(response.statusCode, 200);
  return response.json().token;
}
