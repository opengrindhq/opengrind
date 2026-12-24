class MyCalendarThree {
    constructor() {
        this.bookings = [];
    }

    /**
     * @param {number} startTime
     * @param {number} endTime
     * @return {number}
     */
    book(startTime, endTime) {
        this.bookings.push([startTime, endTime]);
        let best = 0;
        for (const [p] of this.bookings) {
            let covering = 0;
            for (const [s, e] of this.bookings) {
                if (s <= p && p < e) covering++;
            }
            best = Math.max(best, covering);
        }
        return best;
    }
}
