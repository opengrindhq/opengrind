// Request bodies, checked by hand with the fields in forms/fields.js. A failed check is a 400 that names the first
// field that failed, such as `lines[0].quantity: must be greater than or equal to 1`.
const { ApiError } = require('../errors');
const { FormError } = require('./fields');

/** The form's cleaned data, or a 400 for the first field that failed. */
function validate(form, data) {
  try {
    return form.clean(data);
  } catch (error) {
    if (error instanceof FormError) throw ApiError.badRequest(error.describe());
    throw error;
  }
}

module.exports = { validate };
