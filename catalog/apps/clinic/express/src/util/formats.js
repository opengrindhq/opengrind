// How the API writes dates and times. Appointment times are local and have no zone (`2027-03-16T10:30:00`);
// timestamps of events are UTC instants (`2027-03-01T15:00:00Z`).

function localDateTime(value) {
  return value == null ? null : value.toISOString().slice(0, 19);
}

function instant(value) {
  if (value == null) return null;
  const text = value.toISOString();
  return value.getUTCMilliseconds() ? text : `${text.slice(0, 19)}Z`;
}

function day(value) {
  return value == null ? null : value.toISOString().slice(0, 10);
}

/** Minutes after midnight as `09:00`. */
function clockTime(minutes) {
  return `${String(Math.floor(minutes / 60)).padStart(2, '0')}:${String(minutes % 60).padStart(2, '0')}`;
}

module.exports = { localDateTime, instant, day, clockTime };
