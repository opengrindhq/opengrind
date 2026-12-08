// Doctors' weekly hours and the free slots worked out from them, over HTTP. The clinic's clock is fixed at Monday
// 15 March 2027, 09:00 clinic time (see test/support/clinic.js).
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/clinic');

const OKAFOR = 1;
const VALE = 4;

test('blocks given out of order are accepted', async () => {
  const client = testClient();
  const okafor = await signIn(client, 'maya.okafor@clinic.test', 'doctor-pass-1');
  const response = await setHours(client, okafor, OKAFOR, [
    { dayOfWeek: 'MONDAY', start: '13:00', end: '15:00' },
    { dayOfWeek: 'MONDAY', start: '09:00', end: '12:00' },
  ]);
  assert.equal(response.statusCode, 200);
  assert.deepEqual(response.json().workingHours, [
    { dayOfWeek: 'MONDAY', start: '09:00', end: '12:00' },
    { dayOfWeek: 'MONDAY', start: '13:00', end: '15:00' },
  ]);
});

test('the last slot of the morning is offered', async () => {
  const client = testClient();
  const response = await client.get(`/api/doctors/${OKAFOR}/slots?date=2027-03-16`);
  assert.equal(response.statusCode, 200);
  const slots = response.json().slots;
  assert.equal(slots.length, 6);
  assert.equal(slots[5].startsAt, '2027-03-16T11:30:00');
  assert.equal(slots[5].endsAt, '2027-03-16T12:00:00');
});

test('dr vale has thursday slots', async () => {
  const client = testClient();
  const response = await client.get(`/api/doctors/${VALE}/slots?date=2027-03-18`);
  assert.equal(response.statusCode, 200);
  assert.ok(response.json().slots.length > 0, 'no slots on Thursday');
  assert.equal(response.json().slots[0].startsAt, '2027-03-18T14:00:00');
});

test('overlapping blocks are rejected', async () => {
  const client = testClient();
  const okafor = await signIn(client, 'maya.okafor@clinic.test', 'doctor-pass-1');
  const response = await setHours(client, okafor, OKAFOR, [
    { dayOfWeek: 'MONDAY', start: '09:00', end: '12:00' },
    { dayOfWeek: 'MONDAY', start: '11:00', end: '13:00' },
  ]);
  assert.equal(response.statusCode, 400);
  assert.match(response.json().error, /overlap/);
});

test('another doctor cannot change the hours', async () => {
  const client = testClient();
  const lindqvist = await signIn(client, 'tomas.lindqvist@clinic.test', 'doctor-pass-1');
  const response = await setHours(client, lindqvist, OKAFOR, [{ dayOfWeek: 'MONDAY', start: '09:00', end: '12:00' }]);
  assert.equal(response.statusCode, 403);
});

test('a block that ends before it starts is rejected', async () => {
  const client = testClient();
  const okafor = await signIn(client, 'maya.okafor@clinic.test', 'doctor-pass-1');
  const response = await setHours(client, okafor, OKAFOR, [{ dayOfWeek: 'FRIDAY', start: '12:00', end: '09:00' }]);
  assert.equal(response.statusCode, 400);
});

function setHours(client, token, doctorId, blocks) {
  return client.put(`/api/doctors/${doctorId}/hours`, { blocks }, token);
}

async function signIn(client, email, password) {
  const login = await client.post('/api/auth/login', { email, password });
  assert.equal(login.statusCode, 200);
  return login.json().token;
}
