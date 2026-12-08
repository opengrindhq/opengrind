class SummaryRanges {
    constructor() {
        this.starts = [];  // sorted: the first number of each range
        this.ends = [];    // the last number of each range, in the same order
    }

    /**
     * @param {number} value
     * @return {void}
     */
    addNum(value) {
        const starts = this.starts, ends = this.ends;
        // Count the ranges that start at or before value; the last of them is at lo - 1.
        let lo = 0, hi = starts.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (starts[mid] <= value) lo = mid + 1; else hi = mid;
        }
        const i = lo - 1;
        if (i >= 0 && ends[i] >= value) return;  // already covered
        const joinsLeft = i >= 0 && ends[i] + 1 === value;
        const joinsRight = i + 1 < starts.length && starts[i + 1] === value + 1;
        if (joinsLeft && joinsRight) {
            ends[i] = ends[i + 1];
            starts.splice(i + 1, 1);
            ends.splice(i + 1, 1);
        } else if (joinsLeft) {
            ends[i] = value;
        } else if (joinsRight) {
            starts[i + 1] = value;
        } else {
            starts.splice(i + 1, 0, value);
            ends.splice(i + 1, 0, value);
        }
    }

    /**
     * @return {number[][]}
     */
    getIntervals() {
        return this.starts.map((s, i) => [s, this.ends[i]]);
    }
}
