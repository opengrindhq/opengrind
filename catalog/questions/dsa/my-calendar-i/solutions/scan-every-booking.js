class MyCalendar {
    constructor() {
        this.bookings = [];
    }

    book(startTime, endTime) {
        for (const [s, e] of this.bookings) {
            if (s < endTime && startTime < e) return false;
        }
        this.bookings.push([startTime, endTime]);
        return true;
    }
}
