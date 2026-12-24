class NumArray {
    constructor(nums) {
        this.n = nums.length;
        this.nums = nums.slice();
        this.tree = new Array(this.n + 1).fill(0);
        for (let i = 0; i < this.n; i++) this.add(i + 1, nums[i]);
    }

    add(i, delta) {
        for (; i <= this.n; i += i & -i) this.tree[i] += delta;
    }

    prefix(i) {
        let total = 0;
        for (; i > 0; i -= i & -i) total += this.tree[i];
        return total;
    }

    update(index, val) {
        const change = val - this.nums[index];
        this.add(index + 1, change);
        this.nums[index] = val;
    }

    sumRange(left, right) {
        const upToRight = this.prefix(right + 1);
        const before = this.prefix(left);
        return upToRight - before;
    }
}
