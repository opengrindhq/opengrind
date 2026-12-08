const PREFIX = 'Bearer ';

/**
 * Reads `Authorization: Bearer <token>` and, when the token is good, sets `req.principal` to `{userId, role}`. A
 * missing or bad token leaves the request anonymous (null); the access rules decide whether that is allowed.
 */
function authenticate(tokens) {
  return (req, res, next) => {
    const header = req.get('authorization') ?? '';
    req.principal = header.startsWith(PREFIX) ? tokens.verify(header.slice(PREFIX.length).trim()) : null;
    next();
  };
}

module.exports = { authenticate };
