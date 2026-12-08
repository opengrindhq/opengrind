/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maxSum(nums, k) {
    const MOD = 1000000007n;
    const counts = new Array(30).fill(0);
    for (const x of nums) {
        for (let b = 0; b < 30; b++) {
            if ((x >> b) & 1) counts[b]++;
        }
    }
    const leaving = new Array(nums.length + 2).fill(0n);
    let value = 0n;
    for (let b = 0; b < 30; b++) {
        if (counts[b] > 0) {
            value += 1n << BigInt(b);
            leaving[counts[b]] += 1n << BigInt(b);
        }
    }
    let total = 0n;
    for (let i = 1; i <= k; i++) {
        total = (total + value * value) % MOD;
        value -= leaving[i];
    }
    return Number(total);
}
