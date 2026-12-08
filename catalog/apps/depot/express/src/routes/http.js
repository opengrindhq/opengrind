// What every router shares: reading the body, the query and the path's id, and the 405 answer.
const express = require('express');
const { ApiError, BAD_BODY, sendError } = require('../errors');
const { parseDay } = require('../util/dates');

const INT_MAX = 2 ** 31 - 1;

/**
 * Parses a JSON body into `req.body`. Bodies are parsed only on the routes that take one, so each such route names
 * it; a route without it never reads a body.
 */
const jsonBody = express.json({ limit: '100kb', strict: false, type: ['application/json', 'application/*+json'] });

/** Whether the request came with a body at all, parsed or not. */
function hasBody(req) {
  return req.get('transfer-encoding') !== undefined || Number(req.get('content-length') ?? 0) > 0;
}

/**
 * The JSON object in the request body. Without a body (or with `null`), a 400; with `optional`, null instead. A body
 * sent as anything but JSON is a 415.
 */
function readBody(req, { optional = false } = {}) {
  if (req.body === undefined && hasBody(req)) {
    const type = (req.get('content-type') ?? '').split(';')[0].trim();
    throw new ApiError(415, `content type '${type}' is not supported; send application/json`);
  }
  if (req.body === undefined || req.body === null) {
    if (optional) return null;
    throw ApiError.badRequest(BAD_BODY);
  }
  if (typeof req.body !== 'object' || Array.isArray(req.body)) throw ApiError.badRequest(BAD_BODY);
  return req.body;
}

/** The query parameter as sent; the first one when it is repeated. */
function rawQuery(req, name) {
  const value = req.query[name];
  return Array.isArray(value) ? value[0] : value;
}

function cannotRead(name, raw) {
  return ApiError.badRequest(`${name}: cannot read '${raw}'`);
}

function wholeNumberOf(name, raw, limit) {
  const trimmed = raw.trim();
  if (!/^[+-]?\d+$/.test(trimmed)) throw cannotRead(name, raw);
  const value = Number(trimmed);
  if (value > limit || value < -limit - 1) throw cannotRead(name, raw);
  return value;
}

/** A whole number in the query; `fallback` when it is missing or empty. */
function queryInt(req, name, fallback) {
  const raw = rawQuery(req, name);
  if (raw === undefined || raw === '') return fallback;
  return wholeNumberOf(name, raw, INT_MAX);
}

/** An optional id in the query; null when it is missing or empty. */
function queryId(req, name) {
  const raw = rawQuery(req, name);
  if (raw === undefined || raw === '') return null;
  return wholeNumberOf(name, raw, Number.MAX_SAFE_INTEGER);
}

/** Optional text in the query; null when it is missing. */
function queryText(req, name) {
  return rawQuery(req, name) ?? null;
}

/** One of a fixed list of names, such as a status, written exactly; null when it is missing or empty. */
function queryChoice(req, name, names) {
  const raw = rawQuery(req, name);
  if (raw === undefined || raw.trim() === '') return null;
  if (!names.includes(raw.trim())) throw cannotRead(name, raw);
  return raw.trim();
}

/** A required day in the query, `2027-03-15`, as the start of that UTC day. */
function queryDay(req, name) {
  const raw = rawQuery(req, name);
  if (raw === undefined || raw === '') throw ApiError.badRequest(`${name}: is required`);
  const day = parseDay(raw);
  if (!day) throw cannotRead(name, raw);
  return day;
}

/** The record id in the path. */
function pathId(req) {
  return wholeNumberOf('id', req.params.id, Number.MAX_SAFE_INTEGER);
}

/** The last handler of a route: any method it doesn't answer gets a 405 in the API's error shape. */
function methodNotAllowed(...methods) {
  return (req, res) => {
    res.set('Allow', methods.join(', '));
    sendError(res, 405, `method ${req.method} is not allowed here`);
  };
}

/** A router that, like the app, tells `/orders` from `/orders/` and `/Orders`. */
function newRouter() {
  return express.Router({ strict: true, caseSensitive: true });
}

module.exports = {
  jsonBody, readBody, queryInt, queryId, queryText, queryChoice, queryDay, pathId, methodNotAllowed, newRouter,
};
