const { test } = require('node:test');
const assert = require('node:assert/strict');
const crypto = require('node:crypto');
const { testClient } = require('../../support/clinic');

const OKAFOR = 1;

test('booking the slot right before another succeeds', async () => {
  const client = testClient();
  assert.equal((await book(client, await newPatient(client), OKAFOR, '2027-03-16T10:30:00')).statusCode, 201);
  assert.equal((await book(client, await newPatient(client), OKAFOR, '2027-03-16T10:00:00')).statusCode, 201);
});

test('rescheduling next to another booking succeeds', async () => {
  const client = testClient();
  assert.equal((await book(client, await newPatient(client), OKAFOR, '2027-03-16T10:00:00')).statusCode, 201);
  const me = await newPatient(client);
  const appointmentId = createdId(await book(client, me, OKAFOR, '2027-03-16T11:30:00'));
  const response = await reschedule(client, me, appointmentId, '2027-03-16T10:30:00');
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().startsAt, '2027-03-16T10:30:00');
});

test('rescheduling to later today succeeds', async () => {
  const client = testClient();
  const me = await newPatient(client);
  const appointmentId = createdId(await book(client, me, OKAFOR, '2027-03-16T10:00:00'));
  const response = await reschedule(client, me, appointmentId, '2027-03-15T11:30:00');
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().startsAt, '2027-03-15T11:30:00');
});

test('cancelling exactly a day ahead is not late', async () => {
  const client = testClient();
  const me = await newPatient(client);
  const appointmentId = createdId(await book(client, me, OKAFOR, '2027-03-16T09:00:00'));
  const response = await client.post(`/api/appointments/${appointmentId}/cancel`, undefined, me);
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().status, 'CANCELLED');
  assert.equal(response.json().lateCancellation, false);
});

test('the second page holds the rest', async () => {
  const client = testClient();
  const me = await newPatient(client);
  assert.equal((await book(client, me, OKAFOR, '2027-03-18T09:00:00')).statusCode, 201);
  assert.equal((await book(client, me, OKAFOR, '2027-03-16T11:00:00')).statusCode, 201);
  assert.equal((await book(client, me, OKAFOR, '2027-03-17T10:00:00')).statusCode, 201);
  const response = await client.get('/api/appointments/mine?page=2&size=2', me);
  assert.equal(response.statusCode, 200);
  const body = response.json();
  assert.equal(body.page, 2);
  assert.equal(body.items.length, 1);
  assert.equal(body.items[0].startsAt, '2027-03-18T09:00:00');
});

test('a cancelled booking frees its slot', async () => {
  const client = testClient();
  const first = await newPatient(client);
  const appointmentId = createdId(await book(client, first, OKAFOR, '2027-03-16T10:00:00'));
  assert.equal((await client.post(`/api/appointments/${appointmentId}/cancel`, undefined, first)).statusCode, 200);
  assert.equal((await book(client, await newPatient(client), OKAFOR, '2027-03-16T10:00:00')).statusCode, 201);
});

test('a time between slots is rejected', async () => {
  const client = testClient();
  const response = await book(client, await newPatient(client), OKAFOR, '2027-03-16T10:10:00');
  assert.equal(response.statusCode, 400);
  assert.equal(response.json().error, 'startsAt: not one of the doctor\'s slots');
});

test('free slots leave out the booked one', async () => {
  const client = testClient();
  assert.equal((await book(client, await newPatient(client), OKAFOR, '2027-03-16T10:00:00')).statusCode, 201);
  const response = await client.get('/api/doctors/1/slots?date=2027-03-16');
  assert.equal(response.statusCode, 200);
  const { slots } = response.json();
  assert.equal(slots.length, 5);
  assert.equal(slots[1].startsAt, '2027-03-16T09:30:00');
  assert.equal(slots[2].startsAt, '2027-03-16T10:30:00');
});

test('a page of more than fifty is rejected', async () => {
  const client = testClient();
  const response = await client.get('/api/appointments/mine?page=1&size=51', await newPatient(client));
  assert.equal(response.statusCode, 400);
});

function book(client, token, doctorId, startsAt) {
  return client.post('/api/appointments', { doctorId, startsAt }, token);
}

function reschedule(client, token, appointmentId, startsAt) {
  return client.post(`/api/appointments/${appointmentId}/reschedule`, { startsAt }, token);
}

function createdId(response) {
  assert.equal(response.statusCode, 201);
  return response.json().id;
}

async function newPatient(client) {
  const email = `p-${crypto.randomUUID()}@example.test`;
  const account = { email, password: 'long-enough-1', fullName: 'Test Patient' };
  assert.equal((await client.post('/api/auth/register', account)).statusCode, 201);
  const login = await client.post('/api/auth/login', { email, password: 'long-enough-1' });
  assert.equal(login.statusCode, 200);
  return login.json().token;
}
