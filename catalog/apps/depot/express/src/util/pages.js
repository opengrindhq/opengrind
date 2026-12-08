// Pages of a list. The API counts pages from 1 and answers `{"page": 1, "size": 20, "total": 16, "items": [...]}`.
const { ApiError } = require('../errors');

const MAX_SIZE = 50;

/** A checked page request: `{page, size, offset}`. */
function pageRequest(page, size) {
  if (page < 1) throw ApiError.badRequest('page: must be greater than or equal to 1');
  if (size < 1 || size > MAX_SIZE) throw ApiError.badRequest(`size: must be between 1 and ${MAX_SIZE}`);
  return Object.freeze({ page, size, offset: (page - 1) * size });
}

function pageResponse(request, total, items) {
  return { page: request.page, size: request.size, total, items };
}

module.exports = { pageRequest, pageResponse, MAX_SIZE };
