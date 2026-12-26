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
        let own = 0, theirs = 0;
        for (const x of this.nums) own += x;
        for (const x of other) theirs += x;
        return own + theirs;
    }

    /**
     * @return {string}
     */
    toString() {
        return "[" + this.nums.join(",") + "]";
    }
}
