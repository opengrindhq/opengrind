class MyCalendar {
    constructor() {
        this.bookings = [];  // [start, end] pairs in order of start; they never overlap
    }

    book(startTime, endTime) {
        const b = this.bookings;
        let lo = 0, hi = b.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (b[mid][0] < startTime) lo = mid + 1;
            else hi = mid;
        }
        if (lo < b.length && b[lo][0] < endTime) return false;
        if (lo > 0 && b[lo - 1][1] > startTime) return false;
        b.splice(lo, 0, [startTime, endTime]);
        return true;
    }
}
