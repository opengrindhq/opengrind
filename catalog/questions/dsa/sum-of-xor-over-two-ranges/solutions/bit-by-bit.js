/**
 * @param {number} a
 * @param {number} b
 * @param {number} c
 * @param {number} d
 * @return {number}
 */
function xorSum(a, b, c, d) {
    const MOD = 1000000007;
    const ones = (n, bit) => {
        const period = 2 ** (bit + 1);
        const half = 2 ** bit;
        const full = Math.floor((n + 1) / period);
        const rem = (n + 1) % period;
        return full * half + Math.max(0, rem - half);
    };
    const lenA = b - a + 1;
    const lenC = d - c + 1;
    let total = 0;
    for (let bit = 0; bit < 13; bit++) {
        const aOnes = ones(b, bit) - ones(a - 1, bit);
        const cOnes = ones(d, bit) - ones(c - 1, bit);
        const differ = aOnes * (lenC - cOnes) + (lenA - aOnes) * cOnes;
        total += differ * 2 ** bit;
    }
    return total % MOD;
}
