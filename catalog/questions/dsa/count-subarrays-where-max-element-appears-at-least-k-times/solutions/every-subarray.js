function countSubarrays(nums, k) {
    const top = nums.reduce((a, b) => Math.max(a, b));
    const n = nums.length;
    let total = 0;
    for (let start = 0; start < n; start++) {
        let copies = 0;
        let found = 0;
        for (let end = start; end < n; end++) {
            if (nums[end] === top) copies++;
            if (copies >= k) found++;
        }
        total += found;
    }
    return total;
}
