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
        // Count the ranges that start at or before value; the last of them is the range below.
        let lo = 0, hi = starts.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (starts[mid] <= value) lo = mid + 1; else hi = mid;
        }
        const below = lo - 1;
        if (below >= 0 && ends[below] >= value) return;  // already covered
        const above = below + 1;
        const joinsBelow = below >= 0 && ends[below] + 1 === value;
        const joinsAbove = above < starts.length && starts[above] === value + 1;
        if (joinsBelow && joinsAbove) {
            ends[below] = ends[above];
            starts.splice(above, 1);
            ends.splice(above, 1);
        } else if (joinsBelow) {
            ends[below] = value;
        } else if (joinsAbove) {
            starts[above] = value;
        } else {
            starts.splice(above, 0, value);
            ends.splice(above, 0, value);
        }
    }

    /**
     * @return {number[][]}
     */
    getIntervals() {
        return this.starts.map((start, i) => [start, this.ends[i]]);
    }
}
