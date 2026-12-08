// What every router shares: reading the body, the query and the path's ids, and the 405 answer.
const express = require('express');
const { ApiError, BAD_BODY, sendError } = require('../errors');
const { parseDate } = require('../util/dates');

/**
 * Parses a JSON body into `req.body`. Bodies are parsed only on the routes that take one, so each such route names
 * it; a route without it never reads a body.
 */
const jsonBody = express.json({ limit: '100kb' });

/** Whether the request came with a body at all, parsed or not. */
function hasBody(req) {
  return req.get('transfer-encoding') !== undefined || Number(req.get('content-length') ?? 0) > 0;
}

/** The JSON object in the request body. With `optional`, a request without a JSON body reads as `{}`. */
function readBody(req, { optional = false } = {}) {
  if (req.body === undefined) {
    if (optional) return {};
    if (hasBody(req)) {
      throw new ApiError(415, `content type '${req.get('content-type') ?? ''}' is not supported; send application/json`);
    }
    throw ApiError.badRequest(BAD_BODY);
  }
  if (req.body === null || typeof req.body !== 'object' || Array.isArray(req.body)) {
    throw ApiError.badRequest(BAD_BODY);
  }
  return req.body;
}

function queryInt(req, name, { fallback, min = null, max = null }) {
  const raw = req.query[name];
  if (raw === undefined || raw === '') return fallback;
  if (typeof raw !== 'string' || !/^\s*[+-]?\d+\s*$/.test(raw)) throw ApiError.badRequest(`${name}: cannot read '${raw}'`);
  const value = Number(raw);
  if (min !== null && value < min) throw ApiError.badRequest(`${name}: must be greater than or equal to ${min}`);
  if (max !== null && value > max) throw ApiError.badRequest(`${name}: must be less than or equal to ${max}`);
  return value;
}

/** A required date in the query, `2027-03-16`. */
function queryDate(req, name) {
  const raw = req.query[name];
  if (raw === undefined) throw ApiError.badRequest(`${name}: is required`);
  const day = parseDate(raw);
  if (!day) throw ApiError.badRequest(`${name}: cannot read '${raw}'`);
  return day;
}

/** For `router.param`: an id in the path is digits, or the path names no endpoint. */
function wholeNumberParam(req, res, next, value) {
  if (!/^\d+$/.test(value)) return next(new ApiError(404, 'no such endpoint'));
  return next();
}

/** The last handler of a route: any method it doesn't answer gets a 405 in the API's error shape. */
function methodNotAllowed(...methods) {
  return (req, res) => {
    res.set('Allow', methods.join(', '));
    sendError(res, 405, `method ${req.method} is not allowed here`);
  };
}

module.exports = { jsonBody, readBody, queryInt, queryDate, wholeNumberParam, methodNotAllowed };
