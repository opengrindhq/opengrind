class RangeModule {
    constructor() {
        // Piece i runs from starts[i] to ends[i]. Pieces are sorted and never overlap or touch.
        this.starts = [];
        this.ends = [];
    }

    // First index whose value is at least target, in a sorted array.
    static lowerBound(arr, target) {
        let lo = 0, hi = arr.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (arr[mid] < target) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    // First index whose value is greater than target, in a sorted array.
    static upperBound(arr, target) {
        let lo = 0, hi = arr.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (arr[mid] <= target) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    /**
     * @param {number} left
     * @param {number} right
     * @return {void}
     */
    addRange(left, right) {
        // Pieces from the first one ending at or after left, up to the last one starting at or before right,
        // overlap or touch the new range. They are replaced by a single piece.
        const i = RangeModule.lowerBound(this.ends, left);
        const j = RangeModule.upperBound(this.starts, right);
        let newLeft = left, newRight = right;
        if (i < j) {
            newLeft = Math.min(left, this.starts[i]);
            newRight = Math.max(right, this.ends[j - 1]);
        }
        this.starts.splice(i, j - i, newLeft);
        this.ends.splice(i, j - i, newRight);
    }

    /**
     * @param {number} left
     * @param {number} right
     * @return {boolean}
     */
    queryRange(left, right) {
        const k = RangeModule.upperBound(this.starts, left) - 1;
        return k >= 0 && this.ends[k] >= right;
    }

    /**
     * @param {number} left
     * @param {number} right
     * @return {void}
     */
    removeRange(left, right) {
        const i = RangeModule.upperBound(this.ends, left);  // first piece that ends after left
        const j = RangeModule.lowerBound(this.starts, right);  // pieces before j start before right
        const newStarts = [], newEnds = [];
        if (i < j) {
            if (this.starts[i] < left) {
                newStarts.push(this.starts[i]);
                newEnds.push(left);
            }
            if (this.ends[j - 1] > right) {
                newStarts.push(right);
                newEnds.push(this.ends[j - 1]);
            }
        }
        this.starts.splice(i, j - i, ...newStarts);
        this.ends.splice(i, j - i, ...newEnds);
    }
}
