'use strict';
// One span: one timed step of one request, in one service.
//
// A request that passes through several services leaves one span per step, all sharing the request's
// trace id. Each span names the span that called it, its parent; the first step of a request has no
// parent and is the root of the trace.

const { format, formatDuration } = require('./timefmt.js');

/** What a log writes in the parent field of a root span. */
const NO_PARENT = '-';

class Span {
    constructor(trace, id, parent, service, start, end, ok) {
        this.trace = trace;
        this.id = id;
        this.parent = parent;
        this.service = service;
        this.start = start; // milliseconds since midnight
        this.end = end;     // milliseconds since midnight
        this.ok = ok;
    }

    /** How long the step took, in milliseconds. */
    duration() {
        return this.end - this.start;
    }

    isRoot() {
        return this.parent === NO_PARENT;
    }

    /** Span ids are only unique inside one trace, so a span is found by both. */
    key() {
        return Span.keyOf(this.trace, this.id);
    }

    parentKey() {
        return Span.keyOf(this.trace, this.parent);
    }

    static keyOf(trace, id) {
        // No field holds a space: the reader splits lines on spaces.
        return trace + ' ' + id;
    }

    toString() {
        return `${this.service} [${this.id}] ${format(this.start)} +${formatDuration(this.duration())}` +
            (this.ok ? ' ok' : ' error');
    }
}

module.exports = { Span, NO_PARENT };
