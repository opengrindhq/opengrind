'use strict';
// Times as the scheduler keeps them: whole minutes counted from 2000-01-01 00:00.
//
// Everything is in the company's one time zone, which has no clock changes, so a day is always 1440 minutes.

const MINUTES_PER_DAY = 24 * 60;
const MS_PER_DAY = MINUTES_PER_DAY * 60 * 1000;

const TIME = /^(\d{4})-(\d{2})-(\d{2}) (\d{2}):(\d{2})$/;
const HOUR = /^(\d{2}):(\d{2})$/;

/** Whole days from 1970-01-01 to a calendar date, or null when the date doesn't exist. */
function dayNumber(year, month, day) {
    const date = new Date(0);
    date.setUTCFullYear(year, month - 1, day);
    if (date.getUTCFullYear() !== year || date.getUTCMonth() !== month - 1 || date.getUTCDate() !== day) return null;
    return date.getTime() / MS_PER_DAY;
}

const EPOCH_DAY = dayNumber(2000, 1, 1);

const pad = (value, width) => String(value).padStart(width, '0');

/** '2026-03-02 09:30' as minutes since the epoch. */
function parseTime(text) {
    const match = TIME.exec(text.trim());
    if (match === null) throw new Error(`not a time: ${text}`);
    const [year, month, day, hour, minute] = match.slice(1).map(Number);
    const days = dayNumber(year, month, day);
    if (days === null || year < 1 || hour > 23 || minute > 59) throw new Error(`not a time: ${text}`);
    return (days - EPOCH_DAY) * MINUTES_PER_DAY + hour * 60 + minute;
}

/** Minutes since the epoch as '2026-03-02 09:30'. */
function formatTime(minutes) {
    const days = Math.floor(minutes / MINUTES_PER_DAY);
    const rest = minutes - days * MINUTES_PER_DAY;
    const date = new Date((EPOCH_DAY + days) * MS_PER_DAY);
    const day = `${pad(date.getUTCFullYear(), 4)}-${pad(date.getUTCMonth() + 1, 2)}-${pad(date.getUTCDate(), 2)}`;
    return `${day} ${pad(Math.floor(rest / 60), 2)}:${pad(rest % 60, 2)}`;
}

/** '17:30' as minutes after midnight. */
function parseHour(text) {
    const match = HOUR.exec(text.trim());
    if (match === null) throw new Error(`not a time of day: ${text}`);
    const [hour, minute] = match.slice(1).map(Number);
    if (hour > 23 || minute > 59) throw new Error(`not a time of day: ${text}`);
    return hour * 60 + minute;
}

/** A stretch of time as the API shows it: '2026-03-02 09:00 to 2026-03-02 10:30'. */
function formatSlot(start, end) {
    return `${formatTime(start)} to ${formatTime(end)}`;
}

module.exports = { MINUTES_PER_DAY, parseTime, formatTime, parseHour, formatSlot };
