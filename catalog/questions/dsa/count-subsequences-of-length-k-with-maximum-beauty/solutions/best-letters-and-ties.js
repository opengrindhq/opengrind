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
    const cutoff = counts[k - 1]; // the count of the k-th best letter
    let ways = 1n;
    let above = 0;
    let ties = 0;
    for (const count of freq) {
        if (count > cutoff) { // every best choice uses this letter
            ways = ways * BigInt(count) % MOD;
            above++;
        } else if (count === cutoff) { // this letter may fill one of the remaining places
            ties++;
        }
    }
    const need = k - above;
    // choose[i][j]: the ways to take j of the first i tied letters.
    const choose = [];
    for (let i = 0; i <= ties; i++) {
        choose.push(new Array(need + 1).fill(0n));
        choose[i][0] = 1n;
    }
    for (let i = 1; i <= ties; i++) {
        for (let j = 1; j <= Math.min(i, need); j++) {
            const leave = choose[i - 1][j];
            const take = choose[i - 1][j - 1];
            choose[i][j] = (leave + take) % MOD;
        }
    }
    const sets = choose[ties][need];
    let power = 1n; // each tied letter taken can sit at any of its positions
    for (let t = 0; t < need; t++) power = power * BigInt(cutoff) % MOD;
    return Number(ways * sets % MOD * power % MOD);
}
