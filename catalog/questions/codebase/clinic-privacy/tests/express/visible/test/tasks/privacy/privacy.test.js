// Who may read what, over HTTP, against the seed data in the README. Ana Silva has patient id 1 (user 6), Ben Carter
// patient 2; Dr Okafor is doctor 1 and saw Ana and Ben on Monday 1 March. A token is a URL-safe Base64 payload,
// userId:role:expiresAtEpochSecond, a dot and a signature. The clock is fixed at Monday 15 March 2027, 09:00 clinic
// time.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/clinic');

test('a token with a changed role is refused', async () => {
  const client = testClient();
  const forged = tampered(await login(client, 'ana.silva@clinic.test', 'patient-pass-1'),
    (p) => p.replace(':PATIENT:', ':ADMIN:'));
  const response = await client.get('/api/reports/daily?date=2027-03-08', forged);
  assert.equal(response.statusCode, 401);
});

test('a patient cannot read another patients record', async () => {
  const client = testClient();
  const response = await client.get('/api/patients/1', await login(client, 'ben.carter@clinic.test', 'patient-pass-1'));
  assert.equal(response.statusCode, 403);
});

test('a doctors day list holds only their visits', async () => {
  const client = testClient();
  const response = await client.get('/api/doctors/1/appointments?date=2027-03-01',
    await login(client, 'maya.okafor@clinic.test', 'doctor-pass-1'));
  assert.equal(response.statusCode, 200);
  const visits = response.json();
  assert.equal(visits.length, 2);
  assert.equal(visits[0].doctorId, 1);
  assert.equal(visits[1].doctorId, 1);
});

test('a patient reads their own record', async () => {
  const client = testClient();
  const response = await client.get('/api/patients/1', await login(client, 'ana.silva@clinic.test', 'patient-pass-1'));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().fullName, 'Ana Silva');
});

test('a doctor reads any patients record', async () => {
  const client = testClient();
  const response = await client.get('/api/patients/2', await login(client, 'henrik.vale@clinic.test', 'doctor-pass-1'));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().fullName, 'Ben Carter');
});

test('the desk sets a patients insurance', async () => {
  const client = testClient();
  const response = await client.put('/api/admin/patients/2/insurance', { insurer: 'Harbor Mutual', coverPercent: 50 },
    await login(client, 'admin@clinic.test', 'admin-pass-1'));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().id, 2);
  assert.equal(response.json().insurer, 'Harbor Mutual');
  assert.equal(response.json().insuranceCoverPercent, 50);
});

test('clearing the insurer sets the cover to zero', async () => {
  const client = testClient();
  const desk = await login(client, 'admin@clinic.test', 'admin-pass-1');
  const response = await client.put('/api/admin/patients/1/insurance', { insurer: null, coverPercent: 80 }, desk);
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().insuranceCoverPercent, 0);
  const record = (await client.get('/api/patients/1', desk)).json();
  assert.equal(record.insurer, null);
  assert.equal(record.insuranceCoverPercent, 0);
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
