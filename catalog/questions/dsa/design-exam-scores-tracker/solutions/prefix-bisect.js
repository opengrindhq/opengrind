class ExamTracker {
    constructor() {
        this.times = [];
        this.prefix = [0];
    }

    record(time, score) {
        this.times.push(time);
        this.prefix.push(this.prefix[this.prefix.length - 1] + score);
    }

    totalScore(startTime, endTime) {
        const lo = firstAtLeast(this.times, startTime);
        const hi = firstAtLeast(this.times, endTime + 1);
        return this.prefix[hi] - this.prefix[lo];
    }
}

function firstAtLeast(sorted, value) {
    let lo = 0, hi = sorted.length;
    while (lo < hi) {
        const mid = (lo + hi) >>> 1;
        if (sorted[mid] < value) lo = mid + 1;
        else hi = mid;
    }
    return lo;
}
