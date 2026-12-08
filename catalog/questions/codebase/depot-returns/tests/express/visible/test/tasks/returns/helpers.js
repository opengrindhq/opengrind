// What the returns tests share: signing in as each kind of user and asking for a return.
const assert = require('node:assert/strict');

const manager = (client) => client.login('owen.price@depot.test', 'manager-pass-1');
const picker = (client) => client.login('lena.brandt@depot.test', 'picker-pass-1');
const customer = (client, email) => client.login(email, 'customer-pass-1');

/** A customer asks to return these lines, each [order line id, quantity], of an order. */
function requestReturn(client, token, orderId, ...lines) {
  return client.post('/api/returns', {
    orderId, reason: 'Not what I wanted', lines: lines.map(([lineId, quantity]) => ({ lineId, quantity })),
  }, token);
}

function idOf(response) {
  assert.equal(response.statusCode, 201);
  return response.json().id;
}

module.exports = { manager, picker, customer, requestReturn, idOf };
