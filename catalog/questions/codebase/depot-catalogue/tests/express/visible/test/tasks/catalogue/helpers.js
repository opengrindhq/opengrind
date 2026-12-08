// What the catalogue tests share: signing in, and sending a product as the catalogue endpoints take it.
const manager = (client) => client.login('owen.price@depot.test', 'manager-pass-1');
const customer = (client) => client.login('june.park@mail.test', 'customer-pass-1');

const SHIP_TO = { name: 'June Park', line1: '12 Alder Street', city: 'Millbrook', postalCode: 'MB1 2AA' };

function putProduct(client, token, productId, name, categoryId, priceCents, active) {
  return client.put(`/api/products/${productId}`, { name, categoryId, priceCents, active }, token);
}

/** A customer orders one line of a product. */
function order(client, token, productId, quantity) {
  return client.post('/api/orders', { lines: [{ productId, quantity }], shipTo: SHIP_TO }, token);
}

module.exports = { manager, customer, putProduct, order };
