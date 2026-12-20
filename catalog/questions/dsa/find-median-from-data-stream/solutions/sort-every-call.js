class MedianFinder {
    constructor() {
        this.nums = [];  // in the order they arrived
    }

    /**
     * @param {number} num
     * @return {void}
     */
    addNum(num) {
        this.nums.push(num);
    }

    /**
     * @return {number}
     */
    findMedian() {
        const ordered = [...this.nums].sort((a, b) => a - b);
        const mid = ordered.length >> 1;
        if (ordered.length % 2 === 1) return ordered[mid];
        return (ordered[mid - 1] + ordered[mid]) / 2;
    }
}
