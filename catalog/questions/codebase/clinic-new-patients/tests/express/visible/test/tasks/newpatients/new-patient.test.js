// Signing up and finding a doctor, over HTTP, against the seed data in the README. Each test starts with a new
// patient who signed up the way the old version of the mobile app does, with "role": "PATIENT" in the body. The clock
// is fixed at Monday 15 March 2027, 09:00 clinic time (13:00 UTC), and a token lasts eight hours.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const crypto = require('node:crypto');
const inject = require('light-my-request');
const { testClient } = require('../../support/clinic');

test('signing up as an admin makes a patient', async () => {
  const { client } = await setUp();
  const response = await client.post('/api/auth/register',
    { email: newEmail(), password: 'long-enough-1', fullName: 'Sam Lee', role: 'ADMIN' });
  assert.equal(response.statusCode, 201);
  assert.equal(response.json().role, 'PATIENT');
  assert.notEqual(response.json().patientId, null);
});

test('login says when the token expires', async () => {
  const { client } = await setUp();
  const response = await client.post('/api/auth/login', { email: 'ana.silva@clinic.test', password: 'patient-pass-1' });
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().expiresAt, '2027-03-15T21:00:00Z');
});

test('a sign up that is not json is a bad request', async () => {
  const { client } = await setUp();
  const response = await postRaw(client, '/api/auth/register', '{"email": ');
  assert.equal(response.statusCode, 400);
  assert.equal(typeof response.json().error, 'string');
  assert.notEqual(response.json().error, '');
});

test('a rejected sign up can be tried again', async () => {
  const { client } = await setUp();
  const email = newEmail();
  const refused = await client.post('/api/auth/register',
    { email, password: 'long-enough-1', fullName: 'Sam Lee', dateOfBirth: '2999-02-01' });
  assert.equal(refused.statusCode, 400);
  const retried = await client.post('/api/auth/register',
    { email, password: 'long-enough-1', fullName: 'Sam Lee', dateOfBirth: '1990-02-01' });
  assert.equal(retried.statusCode, 201);
});

test('a new patient signs in', async () => {
  const { client, newPatient } = await setUp();
  const response = await client.get('/api/me', await login(client, newPatient, 'long-enough-1'));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().role, 'PATIENT');
  assert.notEqual(response.json().patientId, null);
});

test('a taken email is a conflict', async () => {
  const { client } = await setUp();
  const response = await client.post('/api/auth/register',
    { email: 'ana.silva@clinic.test', password: 'long-enough-1', fullName: 'Ana Again' });
  assert.equal(response.statusCode, 409);
});

test('doctors of one specialty', async () => {
  const { client } = await setUp();
  const response = await client.get('/api/doctors?specialty=Dermatology');
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().length, 1);
  assert.equal(response.json()[0].fullName, 'Dr Tomas Lindqvist');
});

test('the specialty filter ignores case', async () => {
  const { client } = await setUp();
  const response = await client.get('/api/doctors?specialty=dermatology');
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().length, 1);
  assert.equal(response.json()[0].id, 2);
});

/** A new app, where a new patient has signed up the way the old version of the mobile app does, with its role. */
async function setUp() {
  const client = testClient();
  const newPatient = newEmail();
  const response = await client.post('/api/auth/register', { email: newPatient, password: 'long-enough-1',
    fullName: 'New Patient', dateOfBirth: '1990-02-01', role: 'PATIENT' });
  assert.equal(response.statusCode, 201);
  return { client, newPatient };
}

function newEmail() {
  return `p-${crypto.randomUUID()}@example.test`;
}

/** Sends the body exactly as written, as JSON. */
function postRaw(client, url, text) {
  return inject(client.app, { method: 'POST', url, headers: { 'content-type': 'application/json' }, payload: text });
}

async function login(client, email, password) {
  const response = await client.post('/api/auth/login', { email, password });
  assert.equal(response.statusCode, 200);
  return response.json().token;
}
