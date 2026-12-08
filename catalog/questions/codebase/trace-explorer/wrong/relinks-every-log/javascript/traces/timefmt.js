'use strict';
// Clock times as the logs write them, such as 09:30:01.250, and durations for people to read.
// Times are kept as whole milliseconds since midnight: all logs share one time zone and a request
// never runs across midnight, so there is no date to carry.

const MS_PER_SECOND = 1000;
const MS_PER_MINUTE = 60 * MS_PER_SECOND;
const MS_PER_HOUR = 60 * MS_PER_MINUTE;

function wholeNumber(text, whole) {
    if (!/^[0-9]+$/.test(text)) {
        throw new Error('not a time: ' + whole);
    }
    return Number(text);
}

/** "09:30:01.250" as milliseconds since midnight. The part after the point may be left out. */
function parseTime(text) {
    const point = text.indexOf('.');
    const clock = point < 0 ? text : text.slice(0, point);
    const fraction = point < 0 ? '' : text.slice(point + 1);
    const parts = clock.split(':');
    if (parts.length !== 3) {
        throw new Error('not a time: ' + text);
    }
    const [hours, minutes, seconds] = parts.map((part) => wholeNumber(part, text));
    if (hours >= 24 || minutes >= 60 || seconds >= 60) {
        throw new Error('not a time: ' + text);
    }
    const millis = fraction === '' ? 0 : wholeNumber((fraction + '00').slice(0, 3), text);
    return hours * MS_PER_HOUR + minutes * MS_PER_MINUTE + seconds * MS_PER_SECOND + millis;
}

const pad = (n, width) => String(n).padStart(width, '0');

/** Milliseconds since midnight as 09:30:01.250. */
function format(ms) {
    const h = Math.floor(ms / MS_PER_HOUR);
    const m = Math.floor((ms % MS_PER_HOUR) / MS_PER_MINUTE);
    const s = Math.floor((ms % MS_PER_MINUTE) / MS_PER_SECOND);
    return `${pad(h, 2)}:${pad(m, 2)}:${pad(s, 2)}.${pad(ms % MS_PER_SECOND, 3)}`;
}

/** 65 as "65ms", 1250 as "1.250s". */
function formatDuration(ms) {
    if (ms < MS_PER_SECOND) {
        return `${ms}ms`;
    }
    return `${Math.floor(ms / MS_PER_SECOND)}.${pad(ms % MS_PER_SECOND, 3)}s`;
}

module.exports = { parseTime, format, formatDuration };
