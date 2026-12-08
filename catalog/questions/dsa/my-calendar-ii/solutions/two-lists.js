class MyCalendarTwo {
    constructor() {
        this.bookings = [];  // every accepted event, as [start, end]
        this.doubles = [];   // the stretches of the calendar already covered twice
    }

    /**
     * @param {number} startTime
     * @param {number} endTime
     * @return {boolean}
     */
    book(startTime, endTime) {
        for (const [s, e] of this.doubles) {
            if (s < endTime && startTime < e) return false;
        }
        for (const [s, e] of this.bookings) {
            const lo = Math.max(s, startTime), hi = Math.min(e, endTime);
            if (lo < hi) this.doubles.push([lo, hi]);
        }
        this.bookings.push([startTime, endTime]);
        return true;
    }
}
