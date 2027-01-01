function hasTrailingZeros(nums) {
    const n = nums.length;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            const first = nums[i];
            const second = nums[j];
            const both = first | second;
            if (both % 2 === 0) return true;
        }
    }
    return false;
}
