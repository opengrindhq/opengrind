const MOD = 1000000007;

function powerOfTwo(exponent) {
    // Squaring a number near MOD passes what a plain number holds exactly, so this part uses BigInt.
    const mod = BigInt(MOD);
    let result = 1n;
    let base = 2n;
    while (exponent > 0) {
        if (exponent % 2 === 1) result = (result * base) % mod;
        base = (base * base) % mod;
        exponent = Math.floor(exponent / 2);
    }
    return Number(result);
}

/**
 * @param {number[]} nums
 * @return {number}
 */
function sumSubseqWidths(nums) {
    const sorted = [...nums].sort((a, b) => a - b);
    const n = sorted.length;
    let total = 0;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            const low = sorted[i];
            const high = sorted[j];
            const width = high - low;
            const between = j - i - 1;
            const ways = powerOfTwo(between); // each value between them is in or out
            const added = width * ways;
            total = (total + added) % MOD;
        }
    }
    return total;
}
