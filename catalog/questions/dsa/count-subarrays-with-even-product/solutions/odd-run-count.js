function countEvenProductSubarrays(nums) {
    let total = 0;
    let oddRun = 0;
    for (let i = 0; i < nums.length; i++) {
        if (nums[i] % 2 === 0) {
            oddRun = 0;
        } else {
            oddRun++;
        }
        total += (i + 1) - oddRun;
    }
    return total;
}
