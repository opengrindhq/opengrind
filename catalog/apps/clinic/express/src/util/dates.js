// Dates and times without a zone. JavaScript has one Date type, so a local wall-clock time (an appointment's
// 2027-03-16T10:30) is kept as a Date whose UTC fields hold that wall-clock time, and a calendar day as the Date of its
// midnight. Only util/clinic-time.js turns them into real instants and back; everything else just compares and adds.

const MINUTE = 60 * 1000;
const DAY = 24 * 60 * MINUTE;

const DATE = /^(\d{4})-(\d{2})-(\d{2})$/;
const DATE_TIME = /^(\d{4})-(\d{2})-(\d{2})[T ](\d{2}):(\d{2})(?::(\d{2})(?:\.(\d{1,6}))?)?$/;

/** A wall-clock time from its fields, or null when they don't make a real date (30 February, 25:00). */
function localDateTime(year, month, day, hour = 0, minute = 0, second = 0, ms = 0) {
  const value = new Date(Date.UTC(year, month - 1, day, hour, minute, second, ms));
  if (year < 1 || value.getUTCFullYear() !== year || value.getUTCMonth() !== month - 1 || value.getUTCDate() !== day ||
      value.getUTCHours() !== hour || value.getUTCMinutes() !== minute || value.getUTCSeconds() !== second) {
    return null;
  }
  return value;
}

/** `2027-03-16T10:30:00` (seconds and a fraction optional), or null. A zone or an offset is refused. */
function parseLocalDateTime(text) {
  const found = typeof text === 'string' && DATE_TIME.exec(text);
  if (!found) return null;
  const [, y, mo, d, h, mi, s = '0', fraction = '0'] = found;
  return localDateTime(+y, +mo, +d, +h, +mi, +s, Math.floor(Number(`0.${fraction}`) * 1000));
}

/** `2027-03-16` as the Date of that day's midnight, or null. */
function parseDate(text) {
  const found = typeof text === 'string' && DATE.exec(text);
  return found ? localDateTime(+found[1], +found[2], +found[3]) : null;
}

/** `09:00` or `09:00:00` as minutes after midnight, or null. */
function parseClockTime(text) {
  const found = typeof text === 'string' && /^(\d{2}):(\d{2})(?::(\d{2}))?$/.exec(text);
  if (!found || +found[1] > 23 || +found[2] > 59 || +(found[3] ?? 0) > 59) return null;
  return +found[1] * 60 + +found[2];
}

function addMinutes(value, minutes) {
  return new Date(value.getTime() + minutes * MINUTE);
}

function addDays(value, days) {
  return new Date(value.getTime() + days * DAY);
}

function addMs(value, ms) {
  return new Date(value.getTime() + ms);
}

/** The day a wall-clock time falls on. */
function dayOf(value) {
  return new Date(Date.UTC(value.getUTCFullYear(), value.getUTCMonth(), value.getUTCDate()));
}

/** Whole days from `first` to `last`. */
function daysBetween(first, last) {
  return Math.round((last.getTime() - first.getTime()) / DAY);
}

/** 1 for Monday to 7 for Sunday. */
function isoWeekday(day) {
  return day.getUTCDay() === 0 ? 7 : day.getUTCDay();
}

function sameTime(a, b) {
  return a.getTime() === b.getTime();
}

module.exports = {
  localDateTime, parseLocalDateTime, parseDate, parseClockTime, addMinutes, addDays, addMs, dayOf, daysBetween,
  isoWeekday, sameTime,
};
