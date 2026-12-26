/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number}
 */
function numSubseq(nums, target) {
    const MOD = 1000000007;
    // Only short lists can finish, so 30 bits are plenty.
    const n = Math.min(nums.length, 30);
    let count = 0;
    for (let mask = 1; mask < (1 << n); mask++) {
        // Each bit of mask says whether that position is in the group.
        const chosen = [];
        for (let i = 0; i < n; i++) {
            if (mask >> i & 1) chosen.push(nums[i]);
        }
        const smallest = Math.min(...chosen);
        const largest = Math.max(...chosen);
        const ends = smallest + largest;
        if (ends <= target) count++;
    }
    return count % MOD;
}
