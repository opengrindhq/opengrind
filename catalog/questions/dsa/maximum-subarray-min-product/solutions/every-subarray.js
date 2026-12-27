/**
 * @param {number[]} nums
 * @return {number}
 */
function maxSumMinProduct(nums) {
    const MOD = 1000000007n;
    const n = nums.length;
    // Products can pass 2^53, so multiply and compare them as BigInt.
    let best = 0n;
    for (let start = 0; start < n; start++) {
        let smallest = nums[start];
        let total = 0;
        for (let end = start; end < n; end++) {
            smallest = Math.min(smallest, nums[end]);
            total += nums[end];
            const product = BigInt(smallest) * BigInt(total);
            if (product > best) best = product;
        }
    }
    return Number(best % MOD);
}
