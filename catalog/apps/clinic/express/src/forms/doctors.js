const { DayOfWeek } = require('../models');
const { choice, clockTime, form, list } = require('./fields');

const hoursBlockForm = form({
  dayOfWeek: choice(DayOfWeek),
  start: clockTime(),
  end: clockTime(),
});

/** Replaces the doctor's whole weekly timetable. */
const workingHoursForm = form({
  blocks: list({ maxItems: 21, item: hoursBlockForm }),
});

module.exports = { workingHoursForm };
