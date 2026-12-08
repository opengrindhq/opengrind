// What the checkout tests share: placing an order and reading a product's shelves.
const assert = require('node:assert/strict');

const SHIP_TO = { name: 'A Customer', line1: '1 Test Row', city: 'Millbrook', postalCode: 'MB1 1AA' };

function customer(client, email) {
  return client.login(email, 'customer-pass-1');
}

/** Places an order with these lines, each [product id, quantity], to a test address. */
function checkout(client, token, ...lines) {
  return client.post('/api/orders', { lines: lines.map(([productId, quantity]) => ({ productId, quantity })), shipTo: SHIP_TO },
    token);
}

/** The product's shelves, in location-code order, as the manager sees them. */
async function stock(client, productId) {
  const response = await client.get(`/api/stock?productId=${productId}`,
    await client.login('owen.price@depot.test', 'manager-pass-1'));
  assert.equal(response.statusCode, 200);
  return response.json();
}

module.exports = { customer, checkout, stock };
