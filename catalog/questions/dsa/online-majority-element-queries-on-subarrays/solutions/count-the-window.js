class MajorityChecker {
    /**
     * @param {number[]} arr
     */
    constructor(arr) {
        this.arr = arr;
    }

    /**
     * @param {number} left
     * @param {number} right
     * @param {number} threshold
     * @return {number}
     */
    query(left, right, threshold) {
        // Count every value in the window, then return the one that reaches the threshold.
        const counts = new Map();
        for (let i = left; i <= right; i++) {
            const x = this.arr[i];
            counts.set(x, (counts.get(x) || 0) + 1);
        }
        for (const [value, copies] of counts) {
            if (copies >= threshold) return value;
        }
        return -1;
    }
}
