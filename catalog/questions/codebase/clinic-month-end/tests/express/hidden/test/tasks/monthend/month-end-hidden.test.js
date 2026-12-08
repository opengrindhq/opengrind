const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/clinic');

test('a patient cannot void their own invoice', async () => {
  const { client, bensInvoice } = await setUp();
  const response = await client.post(`/api/invoices/${bensInvoice}/void`, undefined,
    await login(client, 'ben.carter@clinic.test', 'patient-pass-1'));
  assert.equal(response.statusCode, 403);
});

test('a draft cannot be paid', async () => {
  const { client } = await setUp();
  const billed = await client.post('/api/invoices',
    { appointmentId: 7, lines: [{ description: 'Skin check', quantity: 1, unitPrice: '120.00' }] },
    await login(client, 'tomas.lindqvist@clinic.test', 'doctor-pass-1'));
  assert.equal(billed.statusCode, 201);
  const response = await client.post(`/api/invoices/${billed.json().id}/pay`, undefined,
    await login(client, 'ana.silva@clinic.test', 'patient-pass-1'));
  assert.equal(response.statusCode, 409);
});

test('another patient cannot pay the invoice', async () => {
  const { client, bensInvoice } = await setUp();
  const response = await client.post(`/api/invoices/${bensInvoice}/pay`, undefined,
    await login(client, 'ana.silva@clinic.test', 'patient-pass-1'));
  assert.equal(response.statusCode, 403);
});

test('a one day revenue report', async () => {
  const { client } = await setUp();
  const response = await client.get('/api/reports/revenue?from=2027-03-02&to=2027-03-02',
    await login(client, 'admin@clinic.test', 'admin-pass-1'));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().invoices, 1);
});

test('todays revenue adds the new invoice', async () => {
  const { client } = await setUp();
  const response = await client.get('/api/reports/revenue?from=2027-03-15&to=2027-03-16',
    await login(client, 'admin@clinic.test', 'admin-pass-1'));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().patientDue, '80.00');
});

test('paying twice is a conflict', async () => {
  const { client, bensInvoice } = await setUp();
  const ben = await login(client, 'ben.carter@clinic.test', 'patient-pass-1');
  assert.equal((await client.post(`/api/invoices/${bensInvoice}/pay`, undefined, ben)).statusCode, 200);
  assert.equal((await client.post(`/api/invoices/${bensInvoice}/pay`, undefined, ben)).statusCode, 409);
});

test('a doctor cannot list patient invoices', async () => {
  const { client } = await setUp();
  const response = await client.get('/api/invoices/mine', await login(client, 'maya.okafor@clinic.test', 'doctor-pass-1'));
  assert.equal(response.statusCode, 403);
});

test('the list holds only the patients own invoices', async () => {
  const { client } = await setUp();
  const response = await client.get('/api/invoices/mine', await login(client, 'david.mensah@clinic.test', 'patient-pass-1'));
  assert.equal(response.statusCode, 200);
  const list = response.json();
  assert.equal(list.length, 1);
  assert.equal(list[0].id, 2);
  assert.equal(list[0].patientId, 4);
});

test('the invoice list needs a token', async () => {
  const { client } = await setUp();
  const response = await client.get('/api/invoices/mine');
  assert.equal(response.statusCode, 401);
});

async function setUp() {
  const client = testClient();
  const billed = await client.post('/api/invoices',
    { appointmentId: 2, lines: [{ description: 'Consultation', quantity: 1, unitPrice: '80.00' }] },
    await login(client, 'maya.okafor@clinic.test', 'doctor-pass-1'));
  assert.equal(billed.statusCode, 201);
  const bensInvoice = billed.json().id;
  const issued = await client.post(`/api/invoices/${bensInvoice}/issue`, undefined,
    await login(client, 'admin@clinic.test', 'admin-pass-1'));
  assert.equal(issued.statusCode, 200);
  return { client, bensInvoice };
}

async function login(client, email, password) {
  const response = await client.post('/api/auth/login', { email, password });
  assert.equal(response.statusCode, 200);
  return response.json().token;
}
