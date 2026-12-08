/**
 * @param {number[]} nums
 * @return {number}
 */
function sumSubseqWidths(nums) {
    const MOD = 1000000007;
    const sorted = [...nums].sort((a, b) => a - b);
    const n = sorted.length;
    const power = new Array(n).fill(1);
    for (let i = 1; i < n; i++) power[i] = (power[i - 1] * 2) % MOD;
    let total = 0;
    for (let i = 0; i < n; i++) {
        const ways = (power[i] - power[n - 1 - i] + MOD) % MOD;
        total = (total + sorted[i] * ways) % MOD;
    }
    return total;
}
