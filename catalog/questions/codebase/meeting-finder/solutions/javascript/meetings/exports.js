'use strict';
// Reading the calendar exports people upload: one busy time to a line.
const { parseTime } = require('./clock.js');

const DATE = /^\d{4}-\d{2}-\d{2}$/;

/**
 * The busy times in an export, as [start, end] pairs of minutes, in the order of the lines.
 *
 * A line is a start, the word 'to', an end, and then an optional title:
 *
 *     2026-03-02 10:00 to 2026-03-02 11:00 Design review
 *     2026-03-02 14:00 to 15:30 Interviews
 *
 * An end written without a date is on the start's date. Blank lines, and lines whose first character other than
 * a space is '#', are skipped.
 */
function readExport(text) {
    const out = [];
    text.split(/\r\n|\r|\n/).forEach((raw, index) => {
        const line = raw.trim();
        if (line === '' || line.startsWith('#')) return;
        const number = index + 1;
        const parts = line.split(/\s+/);
        if (parts.length < 4 || parts[2] !== 'to') throw new Error(`line ${number} is not a busy time: ${line}`);
        const start = parseTime(`${parts[0]} ${parts[1]}`);
        let end;
        if (DATE.test(parts[3])) {
            if (parts.length < 5) throw new Error(`line ${number} has no end time: ${line}`);
            end = parseTime(`${parts[3]} ${parts[4]}`);
        } else {
            end = parseTime(`${parts[0]} ${parts[3]}`);
        }
        out.push([start, end]);
    });
    return out;
}

module.exports = { readExport };
