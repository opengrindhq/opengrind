const { flag, form, localDateTime, text, wholeNumber } = require('./fields');

/** `patientId` is for the front desk booking on a patient's behalf; a patient books for themselves and leaves it out. */
const bookingForm = form({
  doctorId: wholeNumber(),
  startsAt: localDateTime(),
  reason: text({ maxLength: 200 }),
  patientId: wholeNumber({ optional: true }),
});

const rescheduleForm = form({
  startsAt: localDateTime(),
});

/** The optional body of the complete call. */
const completeForm = form({
  note: text({ maxLength: 500 }),
});

/** The optional body of the no-show call; without one, nothing is noted and no fee is charged. */
const noShowForm = form({
  note: text({ maxLength: 500 }),
  chargeFee: flag(),
});

module.exports = { bookingForm, rescheduleForm, completeForm, noShowForm };
