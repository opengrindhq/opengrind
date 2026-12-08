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
        const firstDay = Math.floor(lo / MINUTES_PER_DAY);
        const lastDay = Math.floor((hi - 1) / MINUTES_PER_DAY);
        for (let day = firstDay; day <= lastDay; day++) {
            const base = day * MINUTES_PER_DAY;
            // A night shift is cut at midnight into the morning end of it and the evening start of it.
            const parts = this.end < this.start
                ? [[base, base + this.end], [base + this.start, base + MINUTES_PER_DAY]]
                : [[base + this.start, base + this.end]];
            for (const [from, to] of parts) {
                const start = Math.max(from, lo);
                const end = Math.min(to, hi);
                if (start < end) out.push([start, end]);
            }
        }
        return out;
    }
}

module.exports = { Hours };
