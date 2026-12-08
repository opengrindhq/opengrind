// Password hashes: scrypt with a random salt, written `scrypt$<cost>$<salt>$<hash>` so that a hash made at one cost
// still checks after the cost changes.
const crypto = require('node:crypto');
const { promisify } = require('node:util');

const scrypt = promisify(crypto.scrypt);
const KEY_LENGTH = 32;

function written(cost, salt, hash) {
  return ['scrypt', cost, salt, hash.toString('base64url')].join('$');
}

async function hashPassword(password, cost) {
  const salt = crypto.randomBytes(16).toString('base64url');
  return written(cost, salt, await scrypt(password, salt, KEY_LENGTH, { N: cost }));
}

/** The same, at once; for loading the demo data before the server answers. */
function hashPasswordSync(password, cost) {
  const salt = crypto.randomBytes(16).toString('base64url');
  return written(cost, salt, crypto.scryptSync(password, salt, KEY_LENGTH, { N: cost }));
}

async function checkPassword(password, stored) {
  const [scheme, cost, salt, hash] = String(stored).split('$');
  if (scheme !== 'scrypt' || !salt || !hash) return false;
  const expected = Buffer.from(hash, 'base64url');
  const actual = await scrypt(password, salt, expected.length, { N: Number(cost) });
  return crypto.timingSafeEqual(actual, expected);
}

module.exports = { hashPassword, hashPasswordSync, checkPassword };
