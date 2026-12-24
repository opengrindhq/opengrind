class NumArray {
    constructor(nums) {
        this.nums = nums.slice();
        this.totals = [];
        this.rebuild();
    }

    rebuild() {
        this.totals = [];
        let running = 0;
        for (const x of this.nums) {
            running += x;
            this.totals.push(running);
        }
    }

    update(index, val) {
        this.nums[index] = val;
        this.rebuild();
    }

    sumRange(left, right) {
        const upToRight = this.totals[right];
        const before = left > 0 ? this.totals[left - 1] : 0;
        return upToRight - before;
    }
}
