function numberOfPairs(nums1, nums2, diff) {
    const offset = 20001;
    const size = 40001;
    const tree = new Array(size + 1).fill(0);
    let count = 0;
    for (let p = 0; p < nums1.length; p++) {
        const gap = nums1[p] - nums2[p];
        const bound = Math.min(gap + diff, 20000);
        if (bound >= -20000) {
            for (let i = bound + offset; i > 0; i -= i & -i) count += tree[i];
        }
        for (let i = gap + offset; i <= size; i += i & -i) tree[i]++;
    }
    return count;
}
