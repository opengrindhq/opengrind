// Billing a visit, over HTTP, against the seed data in the README. Appointment 2 is Ben Carter's (no insurance) with
// Dr Okafor; 3 is Chloe Nguyen's (50% cover); 7 is Ana Silva's (80% cover). All three are completed and not yet
// billed.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/clinic');

test('a visit without discount or insurance', async () => {
  const client = testClient();
  const okafor = await login(client, 'maya.okafor@clinic.test', 'doctor-pass-1');
  const response = await invoice(client, okafor, { appointmentId: 2, lines: [
    { description: 'Consultation', quantity: 1, unitPrice: '80.00' },
    { description: 'Blood test kit', quantity: 2, unitPrice: '12.50' }] });
  assert.equal(response.statusCode, 201);
  const body = response.json();
  assert.equal(body.status, 'DRAFT');
  assert.equal(body.lines[1].amount, '25.00');
  assert.equal(body.subtotal, '105.00');
  assert.equal(body.discount, '0.00');
  assert.equal(body.insuranceShare, '0.00');
  assert.equal(body.patientDue, '105.00');
});

test('the discount is rounded to the nearest cent', async () => {
  const client = testClient();
  const response = await invoice(client, await admin(client), { appointmentId: 2, discountPercent: 15, lines: [
    { description: 'Consultation', quantity: 1, unitPrice: '45.50' }] });
  assert.equal(response.statusCode, 201);
  const body = response.json();
  assert.equal(body.subtotal, '45.50');
  assert.equal(body.discount, '6.83');
  assert.equal(body.patientDue, '38.67');
});

test('the insurer pays its share of what is left after the discount', async () => {
  const client = testClient();
  const response = await invoice(client, await admin(client), { appointmentId: 7, discountPercent: 10, lines: [
    { description: 'Mole removal', quantity: 1, unitPrice: '200.00' }] });
  assert.equal(response.statusCode, 201);
  const body = response.json();
  assert.equal(body.discount, '20.00');
  assert.equal(body.insuranceShare, '144.00');
  assert.equal(body.patientDue, '36.00');
});

test('a line with no quantity is rejected', async () => {
  const client = testClient();
  const response = await invoice(client, await admin(client), { appointmentId: 2, lines: [
    { description: 'Consultation', quantity: 0, unitPrice: '80.00' }] });
  assert.equal(response.statusCode, 400);
  assert.equal(response.json().error, 'lines[0].quantity: must be greater than or equal to 1');
});

test('a visit that has not happened cannot be billed', async () => {
  const client = testClient();
  const response = await invoice(client, await admin(client), { appointmentId: 19, lines: [
    { description: 'Consultation', quantity: 1, unitPrice: '80.00' }] });
  assert.equal(response.statusCode, 409);
  assert.equal(response.json().error, 'only a completed appointment can be invoiced');
});

test('a visit is billed once', async () => {
  const client = testClient();
  const response = await invoice(client, await admin(client), { appointmentId: 1, lines: [
    { description: 'Consultation', quantity: 1, unitPrice: '80.00' }] });
  assert.equal(response.statusCode, 409);
  assert.equal(response.json().error, 'this appointment already has an invoice');
});

function invoice(client, token, body) {
  return client.post('/api/invoices', body, token);
}

async function login(client, email, password) {
  const response = await client.post('/api/auth/login', { email, password });
  assert.equal(response.statusCode, 200);
  return response.json().token;
}

function admin(client) {
  return login(client, 'admin@clinic.test', 'admin-pass-1');
}
