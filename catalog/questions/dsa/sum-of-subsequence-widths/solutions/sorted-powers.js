/**
 * @param {number[]} nums
 * @return {number}
 */
function sumSubseqWidths(nums) {
    const MOD = 1000000007;
    const sorted = [...nums].sort((a, b) => a - b);
    const n = sorted.length;
    const power = new Array(n).fill(1);
    for (let k = 1; k < n; k++) power[k] = (power[k - 1] * 2) % MOD;
    let total = 0;
    for (let i = 0; i < n; i++) {
        const largestIn = power[i]; // the i values before it are each in or out
        const smallestIn = power[n - 1 - i]; // so are the values after it
        // Adding MOD keeps the difference from going below zero.
        const added = sorted[i] * ((largestIn - smallestIn + MOD) % MOD);
        total = (total + added) % MOD;
    }
    return total;
}
