'use strict';
// Working hours: the same hours every day of the week, weekends included.
const { MINUTES_PER_DAY, parseHour } = require('./clock.js');

const DEFAULT_START = '09:00';
const DEFAULT_END = '17:00';

/**
 * When someone works each day. If the end is earlier than the start, the hours run past midnight:
 * 22:00 to 06:00 is a night shift that starts each evening and ends the next morning.
 */
class Hours {
    constructor(start = DEFAULT_START, end = DEFAULT_END) {
        this.start = parseHour(start);
        this.end = parseHour(end);
        if (this.start === this.end) throw new Error('working hours must start and end at different times');
    }

    /** How many minutes one day's hours last. */
    length() {
        return (((this.end - this.start) % MINUTES_PER_DAY) + MINUTES_PER_DAY) % MINUTES_PER_DAY;
    }

    /** The working windows that overlap [lo, hi), in time order, cut to fit inside it. */
    windows(lo, hi) {
        const out = [];
        const firstDay = Math.floor(lo / MINUTES_PER_DAY) - 1;
        const lastDay = Math.floor((hi - 1) / MINUTES_PER_DAY);
        for (let day = firstDay; day <= lastDay; day++) {
            const start = Math.max(day * MINUTES_PER_DAY + this.start, lo);
            const end = Math.min(day * MINUTES_PER_DAY + this.start + this.length(), hi);
            if (start < end) out.push([start, end]);
        }
        return out;
    }

    /** The working window that holds minute t, or else the next one to start, as a [start, end] pair. */
    windowAt(t) {
        for (let day = Math.floor(t / MINUTES_PER_DAY) - 1; ; day++) {
            const start = day * MINUTES_PER_DAY + this.start;
            const end = start + this.length();
            if (end > t) return [start, end];
        }
    }
}

module.exports = { Hours };
