const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient, PASSWORDS } = require('./support/depot');

test('products are listed without signing in', async () => {
  const client = testClient();
  const response = await client.get('/api/products');
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().total, 8);
  assert.equal(response.json().items[0].name, 'Desk lamp');
  assert.equal(response.json().items[0].available, 1);
});

test('signed in user sees their profile', async () => {
  const client = testClient();
  const token = await client.login('june.park@mail.test', PASSWORDS.CUSTOMER);
  const response = await client.get('/api/me', token);
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().role, 'CUSTOMER');
  assert.equal(response.json().userId, 5);
});

test('wrong password is rejected', async () => {
  const client = testClient();
  const response = await client.post('/api/auth/login', { email: 'june.park@mail.test', password: 'not-her-password' });
  assert.equal(response.statusCode, 401);
  assert.equal(response.json().error, 'invalid email or password');
});

test('protected endpoints need a token', async () => {
  const client = testClient();
  const response = await client.get('/api/orders/mine');
  assert.equal(response.statusCode, 401);
  assert.equal(response.json().error, 'authentication required');
});

test('the query counter sees each query', async () => {
  const client = testClient();
  const token = await client.login('owen.price@depot.test', PASSWORDS.MANAGER);
  client.resetQueries();
  const response = await client.get('/api/orders?size=12', token);
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().items.length, 12);
  const queries = client.queries();
  assert.ok(queries >= 1 && queries <= 4, `the orders list took ${queries} queries`);
});
