// Request bodies, checked by hand with the fields in forms/fields.js. A failed check is a 400 that names the first
// field that failed, such as `lines[0].quantity: must be greater than or equal to 1`.
const { ApiError, BAD_BODY } = require('../errors');
const { UnreadableBody } = require('./fields');

/** The form's values read from the body, or a 400: an unreadable body, or the first field that failed. */
function validate(form, body) {
  let values;
  try {
    values = form.read(body);
  } catch (error) {
    if (error instanceof UnreadableBody) throw ApiError.badRequest(BAD_BODY);
    throw error;
  }
  const found = form.check(values);
  if (found) throw ApiError.badRequest(`${found.path}: ${found.message}`);
  return values;
}

module.exports = { validate };
