/**
 * @param {number} a
 * @param {number} b
 * @param {number} c
 * @param {number} d
 * @return {number}
 */
function xorSum(a, b, c, d) {
    const MOD = 1000000007;
    // How many numbers in 0..n have a 1 in this place. The digit repeats in groups: place zeros, then place ones.
    // Each whole group holds place ones. In the numbers left over, the first place of them are zeros.
    const ones = (n, place) => {
        return Math.floor((n + 1) / (2 * place)) * place + Math.max(0, ((n + 1) % (2 * place)) - place);
    };
    const lenA = b - a + 1;
    const lenC = d - c + 1;
    let total = 0;
    // 5000 < 8192 = 2^13, so bits 0 to 12 are enough.
    for (let bit = 0; bit < 13; bit++) {
        const place = 1 << bit;
        const aOnes = ones(b, place) - ones(a - 1, place);
        const aZeros = lenA - aOnes;
        const cOnes = ones(d, place) - ones(c - 1, place);
        const cZeros = lenC - cOnes;
        // A pair differs here when one number has a 1 and the other has a 0.
        const differ = aOnes * cZeros + aZeros * cOnes;
        const added = differ * place;
        total += added;
    }
    return total % MOD;
}
