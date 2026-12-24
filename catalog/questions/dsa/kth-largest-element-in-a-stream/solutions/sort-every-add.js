class KthLargest {
    /**
     * @param {number} k
     * @param {number[]} nums
     */
    constructor(k, nums) {
        this.k = k;
        this.values = [...nums];
    }

    /**
     * @param {number} val
     * @return {number}
     */
    add(val) {
        this.values.push(val);
        this.values.sort((a, b) => b - a);
        return this.values[this.k - 1];
    }
}
