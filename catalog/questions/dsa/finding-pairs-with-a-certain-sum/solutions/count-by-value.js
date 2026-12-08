class FindSumPairs {
    constructor(nums1, nums2) {
        this.count1 = new Map();  // how many positions of nums1 hold each value
        for (const x of nums1) this.count1.set(x, (this.count1.get(x) || 0) + 1);
        this.nums2 = nums2.slice();
        this.count2 = new Map();  // how many positions of nums2 hold each value
        for (const x of this.nums2) this.count2.set(x, (this.count2.get(x) || 0) + 1);
    }

    add(index, val) {
        const old = this.nums2[index];
        this.count2.set(old, this.count2.get(old) - 1);
        const next = old + val;
        this.nums2[index] = next;
        this.count2.set(next, (this.count2.get(next) || 0) + 1);
    }

    count(tot) {
        let total = 0;
        for (const [x, times] of this.count1) {
            total += times * (this.count2.get(tot - x) || 0);
        }
        return total;
    }
}
