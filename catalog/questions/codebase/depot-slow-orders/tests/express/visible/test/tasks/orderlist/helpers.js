// What the orders-list tests share: reading a list and counting the store accesses a request takes. One access
// stands for one database query.
const assert = require('node:assert/strict');

function manager(client) {
  return client.login('owen.price@depot.test', 'manager-pass-1');
}

async function read(client, token, path) {
  const response = await client.get(path, token);
  assert.equal(response.statusCode, 200);
  return response.json();
}

/** How many queries the request takes. */
async function queriesFor(client, token, path) {
  client.resetQueries();
  const response = await client.get(path, token);
  assert.equal(response.statusCode, 200);
  return client.queries();
}

module.exports = { manager, read, queriesFor };
