class NumArray {
    /**
     * @param {number[]} nums
     */
    constructor(nums) {
        // totals[k] is the sum of the first k numbers, so totals[0] is zero.
        this.totals = [0];
        for (const x of nums) this.totals.push(this.totals[this.totals.length - 1] + x);
    }

    /**
     * @param {number} left
     * @param {number} right
     * @return {number}
     */
    sumRange(left, right) {
        const upToRight = this.totals[right + 1];
        const before = this.totals[left];
        return upToRight - before;
    }
}
