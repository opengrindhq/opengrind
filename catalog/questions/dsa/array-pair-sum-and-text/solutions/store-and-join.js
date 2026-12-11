class ArrayWrapper {
    /**
     * @param {number[]} nums
     */
    constructor(nums) {
        this.nums = nums;
    }

    /**
     * @param {number[]} other
     * @return {number}
     */
    add(other) {
        let total = 0;
        for (const x of this.nums) total += x;
        for (const x of other) total += x;
        return total;
    }

    /**
     * @return {string}
     */
    toString() {
        return "[" + this.nums.join(",") + "]";
    }
}
