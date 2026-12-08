// What every HTTP-level test runs with: the clock stands at Monday 15 March 2027, 09:00 UTC, the release job's timer
// is off and passwords hash fast. Each call of testClient() makes a new app with its own store, so each test starts
// from the demo data in the README. Requests go to the app in memory; nothing listens on a port.
const inject = require('light-my-request');
const { createApp } = require('../../src/app');

const TEST_SETTINGS = Object.freeze({
  clockFixedInstant: '2027-03-15T09:00:00Z',
  releaseEnabled: false,
  passwordCost: 1024,
  logLevel: 'warn',
});

const PASSWORDS = Object.freeze({
  CUSTOMER: 'customer-pass-1',
  PICKER: 'picker-pass-1',
  MANAGER: 'manager-pass-1',
  ADMIN: 'admin-pass-1',
});

/**
 * A client for a new app. Each method takes an optional token; `post` and `put` send `body` as JSON, and `post` with
 * no body (undefined) sends none.
 *
 * queries() is how many times the store was read or written since the app was made or since resetQueries(); one
 * access stands for one database query, so a test can tell how many queries a request took.
 */
function testClient(overrides = {}) {
  const app = createApp({ ...TEST_SETTINGS, ...overrides });
  const { store } = app.locals.depot.repositories;

  function call(method, url, body, token) {
    const headers = {};
    if (token) headers.authorization = `Bearer ${token}`;
    if (body !== undefined) headers['content-type'] = 'application/json';
    return inject(app, { method, url, headers, payload: body === undefined ? undefined : JSON.stringify(body) });
  }

  return {
    app,
    get: (url, token) => call('GET', url, undefined, token),
    post: (url, body, token) => call('POST', url, body, token),
    put: (url, body, token) => call('PUT', url, body, token),
    request: call,
    /** Signs in and returns the token. */
    async login(email, password) {
      const response = await call('POST', '/api/auth/login', { email, password });
      if (response.statusCode !== 200) throw new Error(`login of ${email} failed: ${response.body}`);
      return response.json().token;
    },
    queries: () => store.queryCount,
    resetQueries: () => store.resetQueryCount(),
  };
}

module.exports = { testClient, TEST_SETTINGS, PASSWORDS };
