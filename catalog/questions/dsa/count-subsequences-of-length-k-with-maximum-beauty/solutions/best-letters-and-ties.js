/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function countKSubsequencesWithMaxBeauty(s, k) {
    const MOD = 1000000007n;
    const freq = new Array(26).fill(0);
    for (const ch of s) freq[ch.charCodeAt(0) - 97]++;
    const counts = freq.filter((f) => f > 0).sort((a, b) => b - a);
    if (counts.length < k) return 0;
    const cutoff = counts[k - 1];
    let ways = 1n;
    let above = 0;
    let ties = 0;
    for (const c of counts) {
        if (c > cutoff) {
            ways = ways * BigInt(c) % MOD;
            above++;
        } else if (c === cutoff) {
            ties++;
        }
    }
    const need = k - above;
    // Choose which tied letters fill the remaining places: C(ties, need), done with Pascal's rule.
    const choose = [];
    for (let i = 0; i <= ties; i++) {
        choose.push(new Array(need + 1).fill(0n));
        choose[i][0] = 1n;
        for (let j = 1; j <= Math.min(i, need); j++) {
            const fromAbove = j <= i - 1 ? choose[i - 1][j] : 0n;
            choose[i][j] = (choose[i - 1][j - 1] + fromAbove) % MOD;
        }
    }
    let power = 1n;
    for (let t = 0; t < need; t++) power = power * BigInt(cutoff) % MOD;
    return Number(ways * choose[ties][need] % MOD * power % MOD);
}
