function numberOfPairs(nums1, nums2, diff) {
    const offset = 20001;
    const size = 40001;
    const tree = new Array(size + 1).fill(0);
    let count = 0;
    for (let j = 0; j < nums1.length; j++) {
        const gap = nums1[j] - nums2[j];
        const bound = Math.min(gap + diff, 20000);
        if (bound >= -20000) {
            for (let block = bound + offset; block > 0; block -= block & -block) count += tree[block];
        }
        for (let block = gap + offset; block <= size; block += block & -block) tree[block]++;
    }
    return count;
}
