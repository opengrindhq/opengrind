const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('./support/clinic');

test('doctors are listed without signing in', async () => {
  const client = testClient();
  const response = await client.get('/api/doctors');
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().length, 4);
  assert.equal(response.json()[0].fullName, 'Dr Henrik Vale');
});

test('signed in user sees their profile', async () => {
  const client = testClient();
  const login = await client.post('/api/auth/login', { email: 'ana.silva@clinic.test', password: 'patient-pass-1' });
  assert.equal(login.statusCode, 200);
  const response = await client.get('/api/me', login.json().token);
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().role, 'PATIENT');
  assert.equal(response.json().patientId, 1);
});

test('wrong password is rejected', async () => {
  const client = testClient();
  const response = await client.post('/api/auth/login', { email: 'ana.silva@clinic.test', password: 'not-her-password' });
  assert.equal(response.statusCode, 401);
  assert.equal(response.json().error, 'invalid email or password');
});

test('protected endpoints need a token', async () => {
  const client = testClient();
  const response = await client.get('/api/appointments/mine');
  assert.equal(response.statusCode, 401);
  assert.equal(response.json().error, 'authentication required');
});
