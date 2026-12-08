// Every error the API returns is JSON, `{"error": "..."}`, with a fitting status.

/** An error the API reports on purpose. Its message is shown to the caller, so it never holds anything private. */
class ApiError extends Error {
  constructor(status, message) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
  }

  static badRequest(message) {
    return new ApiError(400, message);
  }

  static unauthorized(message) {
    return new ApiError(401, message);
  }

  static forbidden(message) {
    return new ApiError(403, message);
  }

  static notFound(what, id) {
    return new ApiError(404, `${what} ${id} not found`);
  }

  static conflict(message) {
    return new ApiError(409, message);
  }
}

/** The store refused a change: a unique value taken, a row that must exist missing. */
class ConstraintError extends Error {
  constructor(message) {
    super(message);
    this.name = 'ConstraintError';
  }
}

function sendError(res, status, message) {
  res.status(status).json({ error: message });
}

/** The last route: a path no router answered. */
function notFound(req, res) {
  sendError(res, 404, 'no such endpoint');
}

const BAD_BODY = 'the request body is missing or is not valid JSON';

/** Turns what a route throws into the JSON error body. */
function errorHandler(log) {
  // Express knows an error handler by its four parameters, so `next` stays although it is never called.
  // eslint-disable-next-line no-unused-vars
  return (err, req, res, next) => {
    if (err instanceof ApiError) return sendError(res, err.status, err.message);
    if (err instanceof ConstraintError) {
      log.warn(`constraint violated: ${err.message}`);
      return sendError(res, 409, 'the change conflicts with existing data');
    }
    // The JSON body parser's own errors.
    if (err.type === 'entity.parse.failed') return sendError(res, 400, BAD_BODY);
    if (err.type === 'entity.too.large') return sendError(res, 413, 'the request body is too large');
    if (err.type === 'charset.unsupported' || err.type === 'encoding.unsupported') {
      return sendError(res, 415, 'the request body\'s encoding is not supported');
    }
    log.error(`unexpected error on ${req.method} ${req.originalUrl}`, err);
    return sendError(res, 500, 'internal error');
  };
}

module.exports = { ApiError, ConstraintError, notFound, errorHandler, sendError, BAD_BODY };
