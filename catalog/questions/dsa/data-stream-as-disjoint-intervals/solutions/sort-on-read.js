class SummaryRanges {
    constructor() {
        this.values = [];  // every number, in the order it arrived
    }

    /**
     * @param {number} value
     * @return {void}
     */
    addNum(value) {
        this.values.push(value);
    }

    /**
     * @return {number[][]}
     */
    getIntervals() {
        const numbers = [...new Set(this.values)].sort((a, b) => a - b);
        const ranges = [];
        for (const value of numbers) {
            const last = ranges[ranges.length - 1];
            if (last && last[1] + 1 === value) {
                last[1] = value;
            } else {
                ranges.push([value, value]);
            }
        }
        return ranges;
    }
}
