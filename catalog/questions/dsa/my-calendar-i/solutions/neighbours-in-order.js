class MyCalendar {
    constructor() {
        this.bookings = [];  // [start, end] pairs in order of start; they never overlap
    }

    book(startTime, endTime) {
        const bookings = this.bookings;
        let i = 0, hi = bookings.length;  // i ends on the first booking starting at or after the new start
        while (i < hi) {
            const mid = (i + hi) >> 1;
            if (bookings[mid][0] < startTime) i = mid + 1;
            else hi = mid;
        }
        if (i > 0) {
            const beforeEnd = bookings[i - 1][1];
            if (beforeEnd > startTime) return false;
        }
        if (i < bookings.length) {
            const afterStart = bookings[i][0];
            if (afterStart < endTime) return false;
        }
        bookings.splice(i, 0, [startTime, endTime]);
        return true;
    }
}
