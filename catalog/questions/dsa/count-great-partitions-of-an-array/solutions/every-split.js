/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function countPartitions(nums, k) {
    const MOD = 1000000007;
    const n = nums.length;
    let great = 0;
    for (let mask = 0; mask < 2 ** n; mask++) {
        // Bit i of mask says whether nums[i] is in group one.
        const first = nums.filter((_, i) => Math.floor(mask / 2 ** i) % 2 === 1);
        const second = nums.filter((_, i) => Math.floor(mask / 2 ** i) % 2 === 0);
        const firstSum = first.reduce((a, b) => a + b, 0);
        const secondSum = second.reduce((a, b) => a + b, 0);
        const smaller = Math.min(firstSum, secondSum);
        if (smaller >= k) great++;  // both groups reach k
    }
    return great % MOD;
}
