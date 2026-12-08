/**
 * @param {string} s
 * @param {number} t
 * @return {number}
 */
function lengthAfterTransformations(s, t) {
    const MOD = 1000000007;
    // ways[i]: length of the string made from one z after i steps.
    const ways = new Array(t + 1).fill(1);
    for (let i = 1; i <= t; i++) {
        ways[i] = i <= 25 ? 2 : (ways[i - 26] + ways[i - 25]) % MOD;
    }
    const counts = new Array(26).fill(0);
    for (const ch of s) counts[ch.charCodeAt(0) - 97]++;
    let total = 0;
    for (let c = 0; c < 26; c++) {
        const stepsToZ = 25 - c;
        const length = t >= stepsToZ ? ways[t - stepsToZ] : 1;
        total = (total + counts[c] * length) % MOD;
    }
    return total;
}
