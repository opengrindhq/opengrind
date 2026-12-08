// More accounts and tokens, against the seed data in the README.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/depot');
const { admin, account, loginAs, register, tokenFor } = require('./helpers');

test('a staff login lasts eight hours too', async () => {
  const response = await loginAs(testClient(), 'lena.brandt@depot.test', 'picker-pass-1');
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().expiresAt, '2027-03-15T17:00:00Z');
});

test('a token that ran out must sign in again', async () => {
  const client = testClient();
  const response = await client.get('/api/me', tokenFor(client, 5, 'CUSTOMER', '2027-03-15T08:00:00Z'));
  assert.equal(response.statusCode, 401);
  assert.equal(response.json().error, 'authentication required');
});

test('a forged token must sign in again', async () => {
  const client = testClient();
  const token = tokenFor(client, 5, 'CUSTOMER', '2027-03-15T12:00:00Z');
  const forged = token.slice(0, -1) + (token.endsWith('A') ? 'B' : 'A');
  assert.equal((await client.get('/api/me', forged)).statusCode, 401);
});

test('a token for later today still works', async () => {
  const client = testClient();
  const response = await client.get('/api/me', tokenFor(client, 5, 'CUSTOMER', '2027-03-15T10:00:00Z'));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().email, 'june.park@mail.test');
});

test('a picker cannot open the admin pages', async () => {
  const client = testClient();
  const token = await client.login('lena.brandt@depot.test', 'picker-pass-1');
  assert.equal((await client.post('/api/admin/reservations/release', undefined, token)).statusCode, 403);
});

test('an email taken in other capitals is refused', async () => {
  const response = await register(testClient(), account('JUNE.PARK@mail.test', 'another-pass', 'June Park'));
  assert.equal(response.statusCode, 409);
});

test('the sign up profile shows the email in lower case', async () => {
  const response = await register(testClient(), account('Kim.Lowe@Mail.test', 'kettle-and-tea', 'Kim Lowe'));
  assert.equal(response.statusCode, 201);
  assert.equal(response.json().email, 'kim.lowe@mail.test');
});

test('the new staff profile matches me', async () => {
  const client = testClient();
  const created = await client.post('/api/admin/users',
    account('ravi.shah@depot.test', 'manager-pass-2', 'Ravi Shah', 'MANAGER'), await admin(client));
  const me = await client.get('/api/me', await client.login('ravi.shah@depot.test', 'manager-pass-2'));
  assert.equal(me.statusCode, 200);
  assert.deepEqual(created.json(), me.json());
});

test('an admin can add another admin', async () => {
  const client = testClient();
  const response = await client.post('/api/admin/users',
    account('noor.haddad@depot.test', 'admin-pass-2', 'Noor Haddad', 'ADMIN'), await admin(client));
  assert.equal(response.statusCode, 201);
  assert.equal(response.json().role, 'ADMIN');
  const token = await client.login('noor.haddad@depot.test', 'admin-pass-2');
  assert.equal((await client.post('/api/admin/reservations/release', undefined, token)).statusCode, 200);
});
