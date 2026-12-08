const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/clinic');

test('the insurance share is rounded half up', async () => {
  const client = testClient();
  const response = await invoice(client, await admin(client), { appointmentId: 3, lines: [
    { description: 'Consultation', quantity: 1, unitPrice: '27.33' }] });
  assert.equal(response.statusCode, 201);
  assert.equal(response.json().insuranceShare, '13.67');
  assert.equal(response.json().patientDue, '13.66');
});

test('a big discount comes off before the insurers share', async () => {
  const client = testClient();
  const response = await invoice(client, await admin(client), { appointmentId: 11, discountPercent: 20, lines: [
    { description: 'Allergy panel', quantity: 1, unitPrice: '90.00' },
    { description: 'Test strip', quantity: 3, unitPrice: '4.15' }] });
  assert.equal(response.statusCode, 201);
  const body = response.json();
  assert.equal(body.subtotal, '102.45');
  assert.equal(body.discount, '20.49');
  assert.equal(body.insuranceShare, '65.57');
  assert.equal(body.patientDue, '16.39');
});

test('a saved invoice reads back the same', async () => {
  const client = testClient();
  const token = await admin(client);
  const created = await invoice(client, token, { appointmentId: 2, discountPercent: 15, lines: [
    { description: 'Consultation', quantity: 1, unitPrice: '45.50' }] });
  assert.equal(created.statusCode, 201);
  const response = await client.get(`/api/invoices/${created.json().id}`, token);
  assert.equal(response.statusCode, 200);
  const body = response.json();
  assert.equal(body.lines[0].amount, '45.50');
  assert.equal(body.discount, '6.83');
  assert.equal(body.patientDue, '38.67');
});

test('a negative price is rejected', async () => {
  const client = testClient();
  const response = await invoice(client, await admin(client), { appointmentId: 2, lines: [
    { description: 'Consultation', quantity: 1, unitPrice: '80.00' },
    { description: 'Refund', quantity: 1, unitPrice: '-20.00' }] });
  assert.equal(response.statusCode, 400);
  assert.equal(response.json().error, 'lines[1].unitPrice: must be greater than or equal to 0.00');
});

test('a line without a description is rejected', async () => {
  const client = testClient();
  const response = await invoice(client, await admin(client), { appointmentId: 2, lines: [
    { description: ' ', quantity: 1, unitPrice: '80.00' }] });
  assert.equal(response.statusCode, 400);
});

test('a discount over fifty is rejected', async () => {
  const client = testClient();
  const response = await invoice(client, await admin(client), { appointmentId: 2, discountPercent: 60, lines: [
    { description: 'Consultation', quantity: 1, unitPrice: '80.00' }] });
  assert.equal(response.statusCode, 400);
});

test('an invoice needs a line', async () => {
  const client = testClient();
  const response = await invoice(client, await admin(client), { appointmentId: 2, lines: [] });
  assert.equal(response.statusCode, 400);
});

test('another patient cannot read the invoice', async () => {
  const client = testClient();
  let response = await client.get('/api/invoices/3', await login(client, 'ana.silva@clinic.test', 'patient-pass-1'));
  assert.equal(response.statusCode, 403);
  response = await client.get('/api/invoices/3', await login(client, 'farid.haddad@clinic.test', 'patient-pass-1'));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().insuranceShare, '37.13');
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
