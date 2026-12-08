// Days and instants. A day is a Date at the start of that UTC day.

const MINUTE = 60 * 1000;
const DAY = 24 * 60 * MINUTE;

/** `2027-03-15` as the start of that UTC day, or null when it isn't a real date in that form. */
function parseDay(text) {
  const match = /^(\d{4})-(\d{2})-(\d{2})$/.exec(String(text));
  if (!match) return null;
  const [year, month, dayOfMonth] = match.slice(1).map(Number);
  const date = new Date(Date.UTC(year, month - 1, dayOfMonth));
  if (date.getUTCFullYear() !== year || date.getUTCMonth() !== month - 1 || date.getUTCDate() !== dayOfMonth) {
    return null;
  }
  return date;
}

function addMs(instant, ms) {
  return new Date(instant.getTime() + ms);
}

function addDays(instant, days) {
  return addMs(instant, days * DAY);
}

module.exports = { parseDay, addMs, addDays };
