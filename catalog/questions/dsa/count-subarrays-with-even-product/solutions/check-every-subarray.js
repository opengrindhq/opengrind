function countEvenProductSubarrays(nums) {
    let count = 0;
    const n = nums.length;
    for (let start = 0; start < n; start++) {
        let hasEven = false;
        let found = 0;
        let allOdd = 0;
        for (let end = start; end < n; end++) {
            if (nums[end] % 2 === 0) {
                hasEven = true;
            }
            if (hasEven) {
                found++;
            } else {
                allOdd++;
            }
        }
        count += found;
    }
    return count;
}
