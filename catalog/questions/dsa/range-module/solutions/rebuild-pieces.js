class RangeModule {
    constructor() {
        this.pieces = [];  // sorted [start, end] pairs, each one a stretch that is fully tracked
    }

    /**
     * @param {number} left
     * @param {number} right
     * @return {void}
     */
    addRange(left, right) {
        // Keep the stretches that are clearly apart; merge every stretch that overlaps or touches the new range.
        let low = left, high = right;  // the new range, which grows as stretches join it
        const kept = [];
        for (const [start, end] of this.pieces) {
            if (end < low || start > high) {
                kept.push([start, end]);
            } else {
                low = Math.min(low, start);
                high = Math.max(high, end);
            }
        }
        kept.push([low, high]);
        kept.sort((a, b) => a[0] - b[0]);
        this.pieces = kept;
    }

    /**
     * @param {number} left
     * @param {number} right
     * @return {boolean}
     */
    queryRange(left, right) {
        return this.pieces.some(([start, end]) => start <= left && right <= end);
    }

    /**
     * @param {number} left
     * @param {number} right
     * @return {void}
     */
    removeRange(left, right) {
        const kept = [];
        for (const [start, end] of this.pieces) {
            if (end <= left || start >= right) {
                kept.push([start, end]);
                continue;
            }
            if (start < left) kept.push([start, left]);
            if (end > right) kept.push([right, end]);
        }
        this.pieces = kept;
    }
}
