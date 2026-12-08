// What the stock tests share: signing in and sending a count correction.
const assert = require('node:assert/strict');

const manager = (client) => client.login('owen.price@depot.test', 'manager-pass-1');
const picker = (client) => client.login('lena.brandt@depot.test', 'picker-pass-1');

/** Sends a count correction: `delta` units of a product on a location, by their ids. */
function correct(client, token, productId, locationId, delta) {
  return client.post('/api/stock/adjustments', { productId, locationId, delta, reason: 'stock count' }, token);
}

/** Every shelf's stock, as the manager reads it. */
async function wholeList(client) {
  const response = await client.get('/api/stock', await manager(client));
  assert.equal(response.statusCode, 200);
  return response.json();
}

module.exports = { manager, picker, correct, wholeList };
