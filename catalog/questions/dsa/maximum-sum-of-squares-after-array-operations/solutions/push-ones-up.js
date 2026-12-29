/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maxSum(nums, k) {
    const MOD = 1000000007n;
    const values = nums.slice();
    // Make values[i] as large as any moves can, then leave it alone and go on to the next.
    for (let i = 0; i < k; i++) {
        for (let j = i + 1; j < nums.length; j++) {
            const upper = values[i], lower = values[j];
            // One move: values[i] takes every 1 of the pair, values[j] keeps the 1s that both had.
            values[i] = upper | lower;
            values[j] = upper & lower;
        }
    }
    let total = 0n;
    for (let i = 0; i < k; i++) {
        // A square can pass 2^53, where plain numbers stop being exact, so it is worked out as a BigInt.
        const square = BigInt(values[i]) * BigInt(values[i]);
        total = (total + square) % MOD;
    }
    return Number(total);
}
