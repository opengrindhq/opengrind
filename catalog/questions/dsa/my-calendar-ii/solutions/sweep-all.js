class MyCalendarTwo {
    constructor() {
        this.bookings = [];  // every accepted event, as [start, end]
    }

    /**
     * @param {number} startTime
     * @param {number} endTime
     * @return {boolean}
     */
    book(startTime, endTime) {
        // Sweep the start and end moments of every event, the new one included. At the same moment an end
        // sorts before a start, so an event that starts where another ends isn't counted as overlapping it.
        const steps = [[startTime, 1], [endTime, -1]];
        for (const [s, e] of this.bookings) {
            steps.push([s, 1], [e, -1]);
        }
        steps.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
        let openEvents = 0;
        for (const [moment, change] of steps) {
            openEvents += change;
            if (openEvents >= 3) return false;
        }
        this.bookings.push([startTime, endTime]);
        return true;
    }
}
