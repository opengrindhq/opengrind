// What every HTTP-level test runs with: the clinic's clock stands at Monday 15 March 2027, 09:00 clinic time
// (13:00 UTC), the reminder job is off and passwords hash fast. Each call of testClient() makes a new app with its
// own store, so each test starts from the demo data in the README. Requests go to the app in memory; nothing listens
// on a port.
const inject = require('light-my-request');
const { createApp } = require('../../src/app');

const TEST_SETTINGS = Object.freeze({
  clockFixedInstant: '2027-03-15T13:00:00Z',
  remindersEnabled: false,
  passwordCost: 1024,
  logLevel: 'warn',
});

/**
 * A client for a new app. Each method takes an optional token; `post` and `put` send `body` as JSON, and `post` with
 * no body (undefined) sends none.
 */
function testClient(overrides = {}) {
  const app = createApp({ ...TEST_SETTINGS, ...overrides });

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
  };
}

module.exports = { testClient, TEST_SETTINGS };
