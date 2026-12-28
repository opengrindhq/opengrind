function countCompleteSubarrays(nums) {
    const n = nums.length;
    const need = new Set(nums).size;
    let total = 0;
    for (let start = 0; start < n; start++) {
        const seen = new Set();  // the different values in nums[start..end]
        let found = 0;
        for (let end = start; end < n; end++) {
            seen.add(nums[end]);
            if (seen.size === need) found++;
        }
        total += found;
    }
    return total;
}
