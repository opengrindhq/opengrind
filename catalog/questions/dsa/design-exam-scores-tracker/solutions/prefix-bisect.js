class ExamTracker {
    constructor() {
        this.times = [];
        // prefix[k] is the total of the first k scores.
        this.prefix = [0];
    }

    record(time, score) {
        this.times.push(time);
        this.prefix.push(this.prefix[this.prefix.length - 1] + score);
    }

    totalScore(startTime, endTime) {
        const lo = this.firstAtLeast(startTime);
        // Times are integers, so the first one after endTime is the first at endTime + 1 or later.
        const hi = this.firstAtLeast(endTime + 1);
        return this.prefix[hi] - this.prefix[lo];
    }

    firstAtLeast(value) {
        // Records before left are too early. Records from right on are at value or later.
        let left = 0, right = this.times.length;
        while (left < right) {
            const mid = Math.floor((left + right) / 2);
            if (this.times[mid] < value) left = mid + 1;
            else right = mid;
        }
        return left;
    }
}
