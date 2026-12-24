class NumArray {
    constructor(nums) {
        this.nums = nums.slice();
    }

    update(index, val) {
        this.nums[index] = val;
    }

    sumRange(left, right) {
        let total = 0;
        for (let i = left; i <= right; i++) {
            total += this.nums[i];
        }
        return total;
    }
}
