// Signing up, signing in and staff accounts over HTTP, against the seed data in the README. Every password there is
// the role's: customer-pass-1, picker-pass-1, manager-pass-1, admin-pass-1. June Park (user 5) is a customer. The
// clock is fixed at Monday 15 March 2027, 09:00 UTC. The last tests here cover POST /api/admin/users.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/depot');
const { admin, account, loginAs, register } = require('./helpers');

test('a login lasts eight hours', async () => {
  const response = await loginAs(testClient(), 'june.park@mail.test', 'customer-pass-1');
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().expiresAt, '2027-03-15T17:00:00Z');
});

test('a request without a token must sign in', async () => {
  const response = await testClient().get('/api/me');
  assert.equal(response.statusCode, 401);
  assert.equal(response.json().error, 'authentication required');
});

test('a customer who signs up with capitals can sign in', async () => {
  const client = testClient();
  assert.equal((await register(client, account('Kim.Lowe@Mail.test', 'kettle-and-tea', 'Kim Lowe'))).statusCode, 201);
  assert.equal((await loginAs(client, 'Kim.Lowe@Mail.test', 'kettle-and-tea')).statusCode, 200);
});

test('a signed in customer reads their profile', async () => {
  const client = testClient();
  const response = await client.get('/api/me', await client.login('june.park@mail.test', 'customer-pass-1'));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().userId, 5);
  assert.equal(response.json().fullName, 'June Park');
  assert.equal(response.json().role, 'CUSTOMER');
});

test('a wrong password is refused', async () => {
  const response = await loginAs(testClient(), 'june.park@mail.test', 'not-her-password');
  assert.equal(response.statusCode, 401);
  assert.equal(response.json().error, 'invalid email or password');
});

test('a customer cannot open the reports', async () => {
  const client = testClient();
  const token = await client.login('june.park@mail.test', 'customer-pass-1');
  assert.equal((await client.get('/api/reports/low-stock', token)).statusCode, 403);
});

test('an admin adds a picker', async () => {
  const client = testClient();
  const response = await client.post('/api/admin/users',
    account('ravi.shah@depot.test', 'picker-pass-2', 'Ravi Shah', 'PICKER'), await admin(client));
  assert.equal(response.statusCode, 201);
  assert.equal(response.json().email, 'ravi.shah@depot.test');
  assert.equal(response.json().fullName, 'Ravi Shah');
  assert.equal(response.json().role, 'PICKER');
});

test('a new picker can sign in', async () => {
  const client = testClient();
  const created = await client.post('/api/admin/users',
    account('ravi.shah@depot.test', 'picker-pass-2', 'Ravi Shah', 'PICKER'), await admin(client));
  assert.equal(created.statusCode, 201);
  const response = await loginAs(client, 'ravi.shah@depot.test', 'picker-pass-2');
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().role, 'PICKER');
});

test('a customer account cannot be made here', async () => {
  const client = testClient();
  const response = await client.post('/api/admin/users',
    account('ravi.shah@mail.test', 'customer-pass-2', 'Ravi Shah', 'CUSTOMER'), await admin(client));
  assert.equal(response.statusCode, 400);
});

test('a staff email already taken is a conflict', async () => {
  const client = testClient();
  const response = await client.post('/api/admin/users',
    account('june.park@mail.test', 'picker-pass-2', 'June Park', 'PICKER'), await admin(client));
  assert.equal(response.statusCode, 409);
});

test('a manager cannot add staff', async () => {
  const client = testClient();
  const response = await client.post('/api/admin/users',
    account('ravi.shah@depot.test', 'picker-pass-2', 'Ravi Shah', 'PICKER'),
    await client.login('owen.price@depot.test', 'manager-pass-1'));
  assert.equal(response.statusCode, 403);
});

test('a staff password needs eight characters', async () => {
  const client = testClient();
  const response = await client.post('/api/admin/users',
    account('ravi.shah@depot.test', 'short', 'Ravi Shah', 'PICKER'), await admin(client));
  assert.equal(response.statusCode, 400);
});
