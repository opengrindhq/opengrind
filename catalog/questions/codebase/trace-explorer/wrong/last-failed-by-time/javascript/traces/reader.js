'use strict';
// Turns the text of one log file into spans.
//
// Each line is one span, its fields split by spaces:
//     trace span parent service start end status
// for example
//     r1 s2 s1 payments 09:30:00.030 09:30:00.075 ok
// The parent of a root span is written as "-". The status is "ok" or "error". Blank lines are
// skipped, and a line may end in \r\n when the log was written on another system.

const { Span } = require('./span.js');
const { parseTime } = require('./timefmt.js');

const FIELDS = 7;

class LogFormatError extends Error {
    constructor(number, line, problem) {
        super(`line ${number}: ${problem}: "${line}"`);
        this.name = 'LogFormatError';
        this.number = number;
    }
}

/** The spans of one log file, in the order they were written. */
function readSpans(text) {
    const spans = [];
    let number = 0;
    let pos = 0;
    while (true) {
        let cut = text.indexOf('\n', pos);
        if (cut < 0) {
            if (pos >= text.length) {
                break;
            }
            cut = text.length;
        }
        number++;
        const line = text.slice(pos, cut).trim();
        pos = cut + 1;
        if (line !== '') {
            spans.push(parseLine(line, number));
        }
    }
    return spans;
}

function parseLine(line, number) {
    const fields = line.split(/\s+/);
    if (fields.length !== FIELDS) {
        throw new LogFormatError(number, line, `expected ${FIELDS} fields, found ${fields.length}`);
    }
    const status = fields[6];
    if (status !== 'ok' && status !== 'error') {
        throw new LogFormatError(number, line, `unknown status "${status}"`);
    }
    let started;
    let ended;
    try {
        started = parseTime(fields[4]);
        ended = parseTime(fields[5]);
    } catch (e) {
        throw new LogFormatError(number, line, e.message);
    }
    return new Span(fields[0], fields[1], fields[2], fields[3], started, ended, status === 'ok');
}

module.exports = { readSpans, parseLine, LogFormatError, FIELDS };
