// What the picking tests share: signing in, placing and paying for an order, picking and shipping, reading shelves.
const assert = require('node:assert/strict');

const SHIP_TO = { name: 'A Customer', line1: '1 Test Row', city: 'Millbrook', postalCode: 'MB1 1AA' };

const picker = (client) => client.login('lena.brandt@depot.test', 'picker-pass-1');
const manager = (client) => client.login('owen.price@depot.test', 'manager-pass-1');
const customer = (client, email) => client.login(email, 'customer-pass-1');

/** A customer places an order with these lines, each [product id, quantity], and pays for it; returns its id. */
async function placeAndPay(client, token, ...lines) {
  const placed = await client.post('/api/orders',
    { lines: lines.map(([productId, quantity]) => ({ productId, quantity })), shipTo: SHIP_TO }, token);
  assert.equal(placed.statusCode, 201);
  const id = placed.json().id;
  assert.equal((await pay(client, token, id)).statusCode, 200);
  return id;
}

function pay(client, token, orderId) {
  return client.post(`/api/orders/${orderId}/pay`, { paymentReference: 'PAY-0001' }, token);
}

function pick(client, token, orderId) {
  return client.post(`/api/orders/${orderId}/pick`, undefined, token);
}

function ship(client, token, orderId, carrier, trackingCode) {
  return client.post(`/api/orders/${orderId}/ship`, { carrier, trackingCode }, token);
}

/** A product's shelves, in location-code order, as the manager reads them. */
async function shelves(client, productId) {
  const response = await client.get(`/api/stock?productId=${productId}`, await manager(client));
  assert.equal(response.statusCode, 200);
  return response.json();
}

/** The status of an order, as the manager reads it. */
async function statusOf(client, orderId) {
  const response = await client.get(`/api/orders/${orderId}`, await manager(client));
  assert.equal(response.statusCode, 200);
  return response.json().status;
}

module.exports = { picker, manager, customer, placeAndPay, pay, pick, ship, shelves, statusOf };
