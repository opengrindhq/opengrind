function xorLengthSum(nums) {
    let total = 0;
    const n = nums.length;
    for (let left = 0; left < n; left++) {
        let running = 0;
        for (let right = left; right < n; right++) {
            running ^= nums[right];
            const length = right - left + 1;
            const added = running * length;
            total += added;
        }
    }
    return total;
}
