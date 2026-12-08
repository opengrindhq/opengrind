const { test } = require('node:test');
const assert = require('node:assert/strict');
const { fixedClock } = require('../src/config/clock');
const { TokenService } = require('../src/security/tokens');

const NOW = new Date('2027-03-15T13:00:00Z');
const HOUR = 60 * 60 * 1000;

function at(now) {
  return new TokenService('a-test-secret-of-some-length', 8 * HOUR, fixedClock(now));
}

test('a token it issued is valid', () => {
  const tokens = at(NOW);
  const { token } = tokens.issue(42, 'DOCTOR');
  assert.deepEqual(tokens.verify(token), { userId: 42, role: 'DOCTOR' });
});

test('an edited token is rejected', () => {
  const tokens = at(NOW);
  const { token } = tokens.issue(42, 'PATIENT');
  const forged = Buffer.from('42:ADMIN:9999999999').toString('base64url') + token.slice(token.indexOf('.'));
  assert.equal(tokens.verify(forged), null);
});

test('a token expires after its lifetime', () => {
  const { token } = at(NOW).issue(7, 'PATIENT');
  assert.notEqual(at(new Date(NOW.getTime() + 8 * HOUR - 1000)).verify(token), null);
  assert.equal(at(new Date(NOW.getTime() + 8 * HOUR)).verify(token), null);
});

test('garbage is rejected', () => {
  const tokens = at(NOW);
  assert.equal(tokens.verify(''), null);
  assert.equal(tokens.verify('no-dot-here'), null);
  assert.equal(tokens.verify('abc.'), null);
});
