'use strict';
// Event times and days as the shop's pages send them: 2027-3-9 19:30 for a time, 2027-3-9 for a day.
// Both are turned into minutes counted from 1 January 1970, so they can be compared with each other.

const MINUTES_PER_DAY = 24 * 60;

/** A time or a day that can't be read. */
class DateError extends Error {
    constructor(text) {
        super(`can't read ${text}`);
        this.name = 'DateError';
    }
}

function number(digits, text) {
    if (!/^[0-9]{1,9}$/.test(digits)) throw new DateError(text);
    return Number(digits);
}

/** The first minute of the day that text such as 2027-3-31 names. */
function parseDay(text) {
    const parts = text.trim().split('-');
    if (parts.length !== 3) throw new DateError(text);
    const [year, month, day] = parts.map((part) => number(part, text));
    if (year < 1 || year > 9999) throw new DateError(text);
    // Let Date check the calendar: an impossible day rolls over into another month.
    const date = new Date(Date.UTC(2000, month - 1, day));
    date.setUTCFullYear(year);
    if (month < 1 || month > 12 || day < 1 || date.getUTCMonth() !== month - 1 || date.getUTCDate() !== day) {
        throw new DateError(text);
    }
    return (date.getTime() / 60000);
}

/** The minute that text such as 2027-3-9 19:30 names, on the same count as parseDay. */
function parseTime(text) {
    const pieces = text.trim().split(/\s+/);
    if (pieces.length !== 2) throw new DateError(text);
    const clock = pieces[1];
    const colon = clock.indexOf(':');
    if (colon < 1 || colon > 2 || clock.length - colon - 1 !== 2) throw new DateError(text);
    const hours = number(clock.slice(0, colon), text);
    const minutes = number(clock.slice(colon + 1), text);
    if (hours > 23 || minutes > 59) throw new DateError(text);
    return parseDay(pieces[0]) + hours * 60 + minutes;
}

module.exports = { MINUTES_PER_DAY, DateError, parseDay, parseTime };
