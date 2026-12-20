class MedianFinder {
    constructor() {
        this.nums = [];  // kept in ascending order
    }

    /**
     * @param {number} num
     * @return {void}
     */
    addNum(num) {
        // Binary search finds the place; every number after it shifts one right.
        let lo = 0, hi = this.nums.length;
        while (lo < hi) {
            const m = (lo + hi) >> 1;
            if (this.nums[m] <= num) lo = m + 1;
            else hi = m;
        }
        const at = lo;
        this.nums.splice(at, 0, num);
    }

    /**
     * @return {number}
     */
    findMedian() {
        const mid = this.nums.length >> 1;
        if (this.nums.length % 2 === 1) return this.nums[mid];
        return (this.nums[mid - 1] + this.nums[mid]) / 2;
    }
}
