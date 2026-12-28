class FindSumPairs {
    constructor(nums1, nums2) {
        this.nums1 = nums1.slice();
        this.nums2 = nums2.slice();
    }

    add(index, val) {
        this.nums2[index] += val;
    }

    count(tot) {
        let total = 0;
        for (const a of this.nums1) {
            const sums = this.nums2.map((b) => a + b);  // this value with every position of nums2
            const found = sums.filter((sum) => sum === tot).length;
            total += found;
        }
        return total;
    }
}
