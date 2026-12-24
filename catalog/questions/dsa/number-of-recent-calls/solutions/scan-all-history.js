class RecentCounter {
    constructor() {
        this.times = [];  // every request ever made
    }

    ping(t) {
        const start = t - 3000;  // the oldest time that still counts
        this.times.push(t);
        let count = 0;
        for (const x of this.times) {
            if (x >= start) count++;
        }
        return count;
    }
}
