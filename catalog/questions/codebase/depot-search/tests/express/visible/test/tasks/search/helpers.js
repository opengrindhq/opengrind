// What the search tests share: reading a page of the product list and counting the queries a request takes.
const assert = require('node:assert/strict');

/** The page the product list answers with. Anyone may read it, so no token is sent. */
async function read(client, path) {
  const response = await client.get(path);
  assert.equal(response.statusCode, 200);
  return response.json();
}

const names = (page) => page.items.map((item) => item.name);

/** How many queries the request takes. */
async function queriesFor(client, path) {
  client.resetQueries();
  await read(client, path);
  return client.queries();
}

module.exports = { read, names, queriesFor };
