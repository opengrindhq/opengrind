const { form, text, wholeNumber } = require('./fields');

/** Sets or clears a patient's insurance: a missing or empty insurer means none. */
const insuranceForm = form({
  insurer: text({ maxLength: 80 }),
  coverPercent: wholeNumber({ fallback: 0, min: 0, max: 100 }),
});

module.exports = { insuranceForm };
