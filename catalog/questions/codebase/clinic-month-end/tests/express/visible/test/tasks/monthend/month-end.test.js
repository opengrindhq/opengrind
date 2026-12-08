// Closing the month, over HTTP, against the seed data in the README. Before each test Dr Okafor bills Ben Carter's
// completed visit of 1 March (appointment 2) and the desk issues the invoice. The clock is fixed at Monday 15 March
// 2027, 09:00 clinic time.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { testClient } = require('../../support/clinic');

test('a doctor cannot void an invoice', async () => {
  const { client, bensInvoice } = await setUp();
  const response = await client.post(`/api/invoices/${bensInvoice}/void`, undefined,
    await login(client, 'maya.okafor@clinic.test', 'doctor-pass-1'));
  assert.equal(response.statusCode, 403);
});

test('a patient pays their issued invoice', async () => {
  const { client, bensInvoice } = await setUp();
  const response = await client.post(`/api/invoices/${bensInvoice}/pay`, undefined,
    await login(client, 'ben.carter@clinic.test', 'patient-pass-1'));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().status, 'PAID');
  assert.notEqual(response.json().paidAt, null);
});

test('the revenue report includes its last day', async () => {
  const { client } = await setUp();
  const response = await client.get('/api/reports/revenue?from=2027-03-01&to=2027-03-04',
    await login(client, 'admin@clinic.test', 'admin-pass-1'));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().invoices, 3);
});

test('the revenue report splits insurer and patient', async () => {
  const { client } = await setUp();
  const response = await client.get('/api/reports/revenue?from=2027-03-01&to=2027-03-31',
    await login(client, 'admin@clinic.test', 'admin-pass-1'));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().insurance, '101.13');
  assert.equal(response.json().patientDue, '173.12');
});

test('the desk voids an issued invoice', async () => {
  const { client, bensInvoice } = await setUp();
  const response = await client.post(`/api/invoices/${bensInvoice}/void`, undefined,
    await login(client, 'admin@clinic.test', 'admin-pass-1'));
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().status, 'VOID');
});

test('a voided invoice leaves the revenue report', async () => {
  const { client } = await setUp();
  const desk = await login(client, 'admin@clinic.test', 'admin-pass-1');
  assert.equal((await client.post('/api/invoices/2/void', undefined, desk)).statusCode, 200);
  const response = await client.get('/api/reports/revenue?from=2027-03-01&to=2027-03-31', desk);
  assert.equal(response.statusCode, 200);
  assert.equal(response.json().invoices, 3);
});

test('a patient lists their invoices newest first', async () => {
  const { client } = await setUp();
  const billed = await client.post('/api/invoices',
    { appointmentId: 7, lines: [{ description: 'Skin check', quantity: 1, unitPrice: '120.00' }] },
    await login(client, 'tomas.lindqvist@clinic.test', 'doctor-pass-1'));
  assert.equal(billed.statusCode, 201);
  const response = await client.get('/api/invoices/mine', await login(client, 'ana.silva@clinic.test', 'patient-pass-1'));
  assert.equal(response.statusCode, 200);
  const list = response.json();
  assert.equal(list.length, 2);
  assert.equal(list[0].appointmentId, 7);
  assert.equal(list[0].status, 'DRAFT');
  assert.equal(list[1].number, 'INV-2027-00001');
});

test('a patient with no invoices gets an empty list', async () => {
  const { client } = await setUp();
  const response = await client.get('/api/invoices/mine', await login(client, 'elena.rossi@clinic.test', 'patient-pass-1'));
  assert.equal(response.statusCode, 200);
  assert.deepEqual(response.json(), []);
});

/** A new app where Dr Okafor has billed appointment 2 (Ben Carter, no insurance) for a consultation and the desk has issued it. */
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
