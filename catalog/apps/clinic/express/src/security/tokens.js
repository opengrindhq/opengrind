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
    const expiresAt = new Date(Math.floor((this.clock.now().getTime() + this.ttlMs) / 1000) * 1000);
    const encoded = Buffer.from(`${userId}:${role}:${expiresAt.getTime() / 1000}`, 'utf8').toString('base64url');
    return { token: `${encoded}.${this.sign(encoded)}`, expiresAt };
  }

  /** The token's owner, `{userId, role}`, or null for a token that is malformed, forged or expired. */
  verify(token) {
    if (!token) return null;
    const dot = token.indexOf('.');
    if (dot <= 0 || dot === token.length - 1) return null;
    const encoded = token.slice(0, dot);
    const signature = token.slice(dot + 1);
    if (this.sign(encoded) !== signature) return null;
    const parts = Buffer.from(encoded, 'base64url').toString('utf8').split(':');
    if (parts.length !== 3 || !ROLES.has(parts[1]) || !/^\d+$/.test(parts[0]) || !/^\d+$/.test(parts[2])) return null;
    const expiresAt = Number(parts[2]) * 1000;
    if (this.clock.now().getTime() >= expiresAt) return null;
    return Object.freeze({ userId: Number(parts[0]), role: parts[1] });
  }

  sign(encodedPayload) {
    return crypto.createHmac('sha256', this.secret).update(encodedPayload, 'utf8').digest('base64url');
  }
}

module.exports = { TokenService };
