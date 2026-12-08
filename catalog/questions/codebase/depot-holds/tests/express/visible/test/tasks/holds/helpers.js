// What the holds tests share: signing in, placing and paying for an order, reading the day's sales and a shelf.
const assert = require('node:assert/strict');

const SHIP_TO = { name: 'A Customer', line1: '1 Test Row', city: 'Millbrook', postalCode: 'MB1 1AA' };

const admin = (client) => client.login('admin@depot.test', 'admin-pass-1');
const manager = (client) => client.login('owen.price@depot.test', 'manager-pass-1');
const customer = (client, email) => client.login(email, 'customer-pass-1');

/** Places an order with these lines, each [product id, quantity], and returns its id. */
async function placeOrder(client, token, ...lines) {
  const response = await client.post('/api/orders',
    { lines: lines.map(([productId, quantity]) => ({ productId, quantity })), shipTo: SHIP_TO }, token);
  assert.equal(response.statusCode, 201);
  return response.json().id;
}

function pay(client, token, orderId) {
  return client.post(`/api/orders/${orderId}/pay`, { paymentReference: 'PAY-0001' }, token);
}

function cancel(client, token, orderId) {
  return client.post(`/api/orders/${orderId}/cancel`, undefined, token);
}

/** The status of an order, as the manager reads it. */
async function statusOf(client, orderId) {
  const response = await client.get(`/api/orders/${orderId}`, await manager(client));
  assert.equal(response.statusCode, 200);
  return response.json().status;
}

/** The sales report for Monday 15 March 2027. */
async function todaysSales(client) {
  const response = await client.get('/api/reports/sales?from=2027-03-15&to=2027-03-15', await manager(client));
  assert.equal(response.statusCode, 200);
  return response.json();
}

/** A product's shelves, in location-code order. */
async function shelves(client, productId) {
  const response = await client.get(`/api/stock?productId=${productId}`, await manager(client));
  assert.equal(response.statusCode, 200);
  return response.json();
}

module.exports = { admin, manager, customer, placeOrder, pay, cancel, statusOf, todaysSales, shelves };
