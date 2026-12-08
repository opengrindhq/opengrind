// What the sign-in tests share: signing up and in, staff accounts, and a token made with the app's own secret.
const crypto = require('node:crypto');

const admin = (client) => client.login('admin@depot.test', 'admin-pass-1');

/** A body for POST /api/auth/register, or with a role for POST /api/admin/users. */
function account(email, password, fullName, role) {
  return role === undefined ? { email, password, fullName } : { email, password, fullName, role };
}

const loginAs = (client, email, password) => client.post('/api/auth/login', { email, password });
const register = (client, body) => client.post('/api/auth/register', body);

/** A token signed with the app's own secret, in the format src/security/tokens.js describes. */
function tokenFor(client, userId, role, expiresAt) {
  const epoch = Math.floor(Date.parse(expiresAt) / 1000);
  const encoded = Buffer.from(`${userId}:${role}:${epoch}`, 'utf8').toString('base64url');
  const secret = client.app.locals.depot.settings.tokenSecret;
  return `${encoded}.${crypto.createHmac('sha256', secret).update(encoded, 'utf8').digest('base64url')}`;
}

module.exports = { admin, account, loginAs, register, tokenFor };
