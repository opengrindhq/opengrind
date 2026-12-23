class KthLargest {
    /**
     * @param {number} k
     * @param {number[]} nums
     */
    constructor(k, nums) {
        this.k = k;
        this.values = [...nums].sort((a, b) => a - b);  // smallest first
    }

    /**
     * @param {number} val
     * @return {number}
     */
    add(val) {
        // Binary search for the first position whose value is bigger than val.
        let at = 0, end = this.values.length;
        while (at < end) {
            const mid = (at + end) >> 1;
            if (this.values[mid] <= val) at = mid + 1;
            else end = mid;
        }
        this.values.splice(at, 0, val);
        return this.values[this.values.length - this.k];
    }
}
