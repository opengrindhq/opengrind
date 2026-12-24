// Each change is [time, change]: a start is +1 and an end is -1, so an end sorts first at a tie.
class MyCalendarThree {
    constructor() {
        this.changes = [];
    }

    /**
     * @param {number} startTime
     * @param {number} endTime
     * @return {number}
     */
    book(startTime, endTime) {
        this.changes.push([startTime, 1], [endTime, -1]);
        this.changes.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
        let running = 0, best = 0;
        for (const [time, change] of this.changes) {
            running += change;
            best = Math.max(best, running);
        }
        return best;
    }
}
