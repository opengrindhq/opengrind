// Who may call what. These are the coarse rules, by method and path, checked before any route runs; the services
// check ownership (a customer's own order or return).
//
// The first rule that matches a request decides. In a path pattern, `*` stands for one segment and `**` for any
// number of them, none included.
const { MANAGERS, Role, STAFF } = require('../models');
const { sendError } = require('../errors');

const ANY_METHOD = [];
const ANYONE = 'anyone';
const SIGNED_IN = 'signed in';

function rule(methods, paths, allow) {
  return Object.freeze({ methods, paths, allow });
}

const RULES = [
  rule(['POST'], ['/api/auth/register', '/api/auth/login'], ANYONE),
  rule(['GET'], ['/api/categories', '/api/products', '/api/products/*'], ANYONE),
  rule(ANY_METHOD, ['/api/admin/**'], [Role.ADMIN]),
  rule(ANY_METHOD, ['/api/reports/**'], MANAGERS),
  rule(['POST'], ['/api/products'], MANAGERS),
  rule(['PUT'], ['/api/products/*'], MANAGERS),
  rule(['POST'], ['/api/stock/**'], MANAGERS),
  rule(ANY_METHOD, ['/api/stock/**', '/api/locations', '/api/picking/**'], STAFF),
  rule(['GET'], ['/api/orders'], STAFF),
  rule(['POST'], ['/api/orders'], [Role.CUSTOMER]),
  rule(['POST'], ['/api/orders/*/pick', '/api/orders/*/ship'], STAFF),
  rule(['POST'], ['/api/returns'], [Role.CUSTOMER]),
  rule(['GET'], ['/api/returns'], MANAGERS),
  rule(['POST'], ['/api/returns/**'], MANAGERS),
  rule(ANY_METHOD, ['/**'], SIGNED_IN),
];

function matches(r, method, path) {
  if (r.methods.length && !r.methods.includes(method)) return false;
  return r.paths.some((pattern) => pathMatches(pattern, path));
}

function ruleFor(method, path, rules = RULES) {
  return rules.find((r) => matches(r, method, path)) ?? null;
}

function pathMatches(pattern, path) {
  return segmentsMatch(pattern.replace(/^\/+|\/+$/g, '').split('/'), path.split('/').filter(Boolean));
}

function segmentsMatch(pattern, segments) {
  if (pattern.length === 0) return segments.length === 0;
  const [head, ...rest] = pattern;
  if (head === '**') {
    for (let i = 0; i <= segments.length; i += 1) {
      if (segmentsMatch(rest, segments.slice(i))) return true;
    }
    return false;
  }
  if (segments.length === 0) return false;
  if (head !== '*' && head !== segments[0]) return false;
  return segmentsMatch(rest, segments.slice(1));
}

/** Applies RULES: 401 without a good token where one is needed, 403 for the wrong role. */
function accessRules(rules = RULES) {
  return (req, res, next) => {
    const found = ruleFor(req.method, req.path, rules);
    const allow = found === null ? SIGNED_IN : found.allow;
    if (allow !== ANYONE) {
      if (req.principal == null) return sendError(res, 401, 'authentication required');
      if (allow !== SIGNED_IN && !allow.includes(req.principal.role)) return sendError(res, 403, 'forbidden');
    }
    return next();
  };
}

module.exports = { RULES, ANYONE, SIGNED_IN, ruleFor, pathMatches, accessRules };
