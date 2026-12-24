class RecentCounter {
    constructor() {
        this.times = [];  // strictly increasing, so it stays sorted
    }

    ping(t) {
        const start = t - 3000;  // the oldest time that still counts
        this.times.push(t);
        const old = this.firstAtLeast(start);  // how many times are before start
        const count = this.times.length - old;
        return count;
    }

    // The position of the first time that is at least start. The newest time always is.
    firstAtLeast(start) {
        let low = 0, high = this.times.length - 1;
        while (low < high) {
            const mid = Math.floor((low + high) / 2);
            if (this.times[mid] < start) low = mid + 1;
            else high = mid;
        }
        return low;
    }
}
