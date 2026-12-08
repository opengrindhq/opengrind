// Issues and checks bearer tokens. A token is `<payload>.<signature>`: the payload is
// `userId:role:expiresAtEpochSecond` in URL-safe Base64, the signature an HMAC-SHA256 of the encoded payload with the
// server's secret.
const crypto = require('node:crypto');
const { Role } = require('../models');

const ROLES = new Set(Object.values(Role));

class TokenService {
  constructor(secret, ttlMs, clock) {
    if (!secret || secret.length < 16) throw new Error('the token secret must be at least 16 characters');
    this.secret = secret;
    this.ttlMs = ttlMs;
    this.clock = clock;
  }

  /** A token for this user and when it expires: `{token, expiresAt}`. */
  issue(userId, role) {
    const expiresAt = new Date(this.clock.now().getTime() + this.ttlMs);
    const payload = `${userId}:${role}:${Math.floor(expiresAt.getTime() / 1000)}`;
    const encoded = Buffer.from(payload, 'utf8').toString('base64url');
    return { token: `${encoded}.${this.sign(encoded)}`, expiresAt };
  }

  /** The token's owner, `{userId, role}`, or null for a token that is malformed, forged or expired. */
  verify(token) {
    if (!token) return null;
    const dot = token.indexOf('.');
    if (dot <= 0 || dot === token.length - 1) return null;
    const encoded = token.slice(0, dot);
    const expected = Buffer.from(this.sign(encoded), 'utf8');
    const given = Buffer.from(token.slice(dot + 1), 'utf8');
    if (expected.length !== given.length || !crypto.timingSafeEqual(expected, given)) return null;
    const parts = Buffer.from(encoded, 'base64url').toString('utf8').split(':');
    if (parts.length !== 3 || !ROLES.has(parts[1]) || !/^\d+$/.test(parts[0]) || !/^\d+$/.test(parts[2])) return null;
    if (this.clock.now().getTime() >= Number(parts[2]) * 1000) return null;
    return Object.freeze({ userId: Number(parts[0]), role: parts[1] });
  }

  sign(encodedPayload) {
    return crypto.createHmac('sha256', this.secret).update(encodedPayload, 'utf8').digest('base64url');
  }
}

module.exports = { TokenService };
