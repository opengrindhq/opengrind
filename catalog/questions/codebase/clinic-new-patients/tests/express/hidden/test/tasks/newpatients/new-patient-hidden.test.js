const { test } = require('node:test');
const assert = require('node:assert/strict');
const crypto = require('node:crypto');
const inject = require('light-my-request');
const { testClient } = require('../../support/clinic');

test('a sign up cannot choose the doctor role', async () => {
  const { client } = await setUp();
  const response = await client.post('/api/auth/register',
    { email: newEmail(), password: 'long-enough-1', fullName: 'Sam Lee', role: 'DOCTOR' });
  assert.equal(response.statusCode, 201);
  assert.equal(response.json().role, 'PATIENT');
});

test('a new accounts token expires eight hours later', async () => {
  const { client, newPatient } = await setUp();
  const response = await client.post('/api/auth/login', { email: newPatient, password: 'long-enough-1' });
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().expiresAt, '2027-03-15T21:00:00Z');
});

test('a cut off login body is a bad request', async () => {
  const { client } = await setUp();
  const response = await postRaw(client, '/api/auth/login', '{"email": "ana');
  assert.equal(response.statusCode, 400);
});

test('a rejected sign up leaves no account', async () => {
  const { client } = await setUp();
  const email = newEmail();
  const refused = await client.post('/api/auth/register',
    { email, password: 'long-enough-1', fullName: 'Sam Lee', dateOfBirth: '2999-06-01' });
  assert.equal(refused.statusCode, 400);
  const response = await client.post('/api/auth/login', { email, password: 'long-enough-1' });
  assert.equal(response.statusCode, 401);
});

test('a future birth date is rejected', async () => {
  const { client } = await setUp();
  const response = await client.post('/api/auth/register',
    { email: newEmail(), password: 'long-enough-1', fullName: 'Sam Lee', dateOfBirth: '2999-02-01' });
  assert.equal(response.statusCode, 400);
  assert.equal(response.json().error, 'dateOfBirth: must be a past date');
});

test('an unknown specialty lists no one', async () => {
  const { client } = await setUp();
  const response = await client.get('/api/doctors?specialty=Cardiology');
  assert.equal(response.statusCode, 200);
  assert.deepEqual(response.json(), []);
});

test('a blank specialty lists everyone', async () => {
  const { client } = await setUp();
  const response = await client.get('/api/doctors?specialty=');
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().length, 4);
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
